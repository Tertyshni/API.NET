using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SignalRExample.Hubs;

namespace SignalRExample.Controllers;

public record SendMessageRequest(string Message, string? RoomName = null);

[ApiController]
[Route("api/messages")]
public class MessagesController : ControllerBase
{
    private static readonly HashSet<string> AllowedRooms = new(StringComparer.OrdinalIgnoreCase)
    {
        "Room1",
        "Room2"
    };

    private readonly IHubContext<NotificationHub, INotificationClient> _hubContext;

    public MessagesController(IHubContext<NotificationHub, INotificationClient> hubContext)
    {
        _hubContext = hubContext;
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage([FromBody] SendMessageRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new { Error = "Message is required." });

        if (string.IsNullOrWhiteSpace(request.RoomName))
        {
            await _hubContext.Clients.All.ReceiveChatMessage(request.Message, null, true);
            return Ok(new { Status = "Message sent globally", request.Message });
        }

        if (!AllowedRooms.Contains(request.RoomName))
            return BadRequest(new { Error = "Unknown room. Available rooms: Room1, Room2." });

        var roomName = request.RoomName.Equals("Room1", StringComparison.OrdinalIgnoreCase)
            ? "Room1"
            : "Room2";

        await _hubContext.Clients.Group(roomName)
            .ReceiveChatMessage(request.Message, roomName, false);

        return Ok(new { Status = $"Message sent to {roomName}", request.Message, RoomName = roomName });
    }
}
