using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace WebSocketExample.Services;

public class ChatConnectionService
{
    private sealed class ClientConnection(WebSocket socket)
    {
        public WebSocket Socket { get; } = socket;
        public SemaphoreSlim SendLock { get; } = new(1, 1);
    }

    private readonly ConcurrentDictionary<string, ClientConnection> _sockets = new();
    private readonly SemaphoreSlim _historyLock = new(1, 1);
    private readonly string _historyFilePath;
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };
    private List<string>? _history;

    public ChatConnectionService(IWebHostEnvironment environment)
    {
        var dataDirectory = Path.Combine(environment.ContentRootPath, "data");
        Directory.CreateDirectory(dataDirectory);
        _historyFilePath = Path.Combine(dataDirectory, "chat-history.json");
    }

    public string AddSocket(WebSocket socket)
    {
        var connectionId = Guid.NewGuid().ToString();
        _sockets.TryAdd(connectionId, new ClientConnection(socket));
        return connectionId;
    }

    public async Task SendHistoryAsync(WebSocket socket)
    {
        List<string> messages;

        await _historyLock.WaitAsync();
        try
        {
            await EnsureHistoryLoadedAsync();
            messages = _history!.ToList();
        }
        finally
        {
            _historyLock.Release();
        }

        var client = _sockets.Values.FirstOrDefault(
            connection => ReferenceEquals(connection.Socket, socket));

        if (client is null)
            return;

        foreach (var message in messages)
        {
            await SendAsync(client, message);
        }
    }

    public async Task BroadcastManager(string message)
    {
        await _historyLock.WaitAsync();
        try
        {
            await EnsureHistoryLoadedAsync();
            _history!.Add(message);

            var json = JsonSerializer.Serialize(_history, _jsonOptions);
            var temporaryFile = _historyFilePath + ".tmp";
            await File.WriteAllTextAsync(temporaryFile, json);
            File.Move(temporaryFile, _historyFilePath, overwrite: true);
        }
        finally
        {
            _historyLock.Release();
        }

        var sendTasks = _sockets.Values
            .Where(client => client.Socket.State == WebSocketState.Open)
            .Select(client => SendAsync(client, message));

        await Task.WhenAll(sendTasks);
    }

    public async Task RemoveWebSokcet(string connectionId)
    {
        if (_sockets.TryRemove(connectionId, out var client))
        {
            try
            {
                if (client.Socket.State == WebSocketState.Open ||
                    client.Socket.State == WebSocketState.CloseReceived)
                {
                    await client.Socket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Connection closed by server",
                        CancellationToken.None);
                }
            }
            catch (WebSocketException)
            {
                // The connection may already be closed.
            }
            finally
            {
                client.Socket.Dispose();
            }
        }
    }

    private async Task EnsureHistoryLoadedAsync()
    {
        if (_history is not null)
            return;

        if (!File.Exists(_historyFilePath))
        {
            _history = new List<string>();
            return;
        }

        var json = await File.ReadAllTextAsync(_historyFilePath);
        _history = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
    }

    private static async Task SendAsync(ClientConnection client, string message)
    {
        if (client.Socket.State != WebSocketState.Open)
            return;

        var bytes = Encoding.UTF8.GetBytes(message);
        await client.SendLock.WaitAsync();
        try
        {
            if (client.Socket.State == WebSocketState.Open)
            {
                await client.Socket.SendAsync(
                    new ArraySegment<byte>(bytes),
                    WebSocketMessageType.Text,
                    endOfMessage: true,
                    CancellationToken.None);
            }
        }
        catch (WebSocketException)
        {
            // A disconnected client is removed by its receive loop.
        }
        finally
        {
            client.SendLock.Release();
        }
    }
}
