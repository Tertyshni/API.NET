using Microsoft.AspNetCore.Mvc;
using System.Net.WebSockets;
using System.Text;
using WebSocketExample.Services;

namespace WebSocketExample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly ChatConnectionService _socketService;

        public ChatController(ChatConnectionService socketService)
        {
            _socketService = socketService;
        }

        [HttpGet]
        [Route("ws")]
        public async Task Connect([FromQuery] string username = "user")
        {
            if (!HttpContext.WebSockets.IsWebSocketRequest)
            {
                HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                return;
            }

            using WebSocket webSocket = await HttpContext.WebSockets.AcceptWebSocketAsync();

            string connectionId = _socketService.AddSocket(webSocket);

            // Спочатку надсилаємо новому користувачу збережену історію.
            await _socketService.SendHistoryAsync(webSocket);

            await _socketService.BroadcastManager($"{username} joined too cool chat");

            await ReceiveMessageAsync(webSocket, connectionId, username);
        }

        private async Task ReceiveMessageAsync(WebSocket socket, string connectionId, string username)
        {
            var buffer = new byte[4 * 1024];

            try
            {
                while (socket.State == WebSocketState.Open)
                {
                    using var messageStream = new MemoryStream();
                    WebSocketReceiveResult result;

                    do
                    {
                        result = await socket.ReceiveAsync(
                            new ArraySegment<byte>(buffer),
                            CancellationToken.None);

                        if (result.MessageType == WebSocketMessageType.Close)
                            return;

                        if (result.MessageType == WebSocketMessageType.Text)
                            messageStream.Write(buffer, 0, result.Count);
                    }
                    while (!result.EndOfMessage);

                    if (result.MessageType == WebSocketMessageType.Text)
                    {
                        string receivedMessage = Encoding.UTF8.GetString(messageStream.ToArray());

                        if (!string.IsNullOrWhiteSpace(receivedMessage))
                        {
                            await _socketService.BroadcastManager(
                                $"[{DateTime.Now}] {username}: {receivedMessage}");
                        }
                    }
                }
            }
            catch (WebSocketException)
            {
                // Користувач міг несподівано відключитися.
            }
            finally
            {
                await _socketService.RemoveWebSokcet(connectionId);
                await _socketService.BroadcastManager($"{username} left from chat");
            }
        }
    }
}
