using Microsoft.AspNetCore.SignalR;

namespace SignalRExample.Hubs;

public class NotificationHub : Hub<INotificationClient>
{
    private static readonly HashSet<string> AllowedRooms = new(StringComparer.OrdinalIgnoreCase)
    {
        "Room1",
        "Room2"
    };

    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.RecieveSystemMessage($"You're connected! ID: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    public async Task JoinRoom(string roomName)
    {
        if (string.IsNullOrWhiteSpace(roomName) || !AllowedRooms.Contains(roomName))
        {
            await Clients.Caller.RecieveSystemMessage("Unknown room. Available rooms: Room1, Room2.");
            return;
        }

        // Користувач може бути учасником лише однієї кімнати одночасно.
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, "Room1");
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, "Room2");

        var normalizedRoomName = roomName.Equals("Room1", StringComparison.OrdinalIgnoreCase)
            ? "Room1"
            : "Room2";

        await Groups.AddToGroupAsync(Context.ConnectionId, normalizedRoomName);
        await Clients.Caller.RecieveSystemMessage($"You joined {normalizedRoomName}");
    }

    // Залишено для сумісності з попереднім прикладом.
    public Task JoinDepartmentGroup(string department) => JoinRoom(department);
}
