using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SignalRExample.Hubs;

namespace SignalRExample.Controllers
{
    public record CreateOrderDto(string ProductName, decimal Amount);
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IHubContext<NotificationHub, INotificationClient> _hubContext;

        public OrdersController(IHubContext<NotificationHub, INotificationClient> hubContext)
        {
            _hubContext = hubContext;
        }

        /*
        task:
        Зробити невеликий чат, має бути дві кімнати
        Створити окремий ендпоінт який має надсилати повідомлення в одну з груп,
        якщо в румнейм нічого не передається повідомлення надсилається глобально
        ГЛОБАЛЬНІ повідомлення фарбувати у фіолетовий колір
        у кожної кімнати свій будьякий колір
        / api/messages :POST 
        {
            message: <your_message>
            roomName?: "Room1"
        }
        */
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto request)
        {
            var newOrderId = Guid.NewGuid().ToString();
            // надіслати повідомлення конкретній групі
            await _hubContext.Clients.Group("Logistics").OrderCreated(newOrderId, request.Amount);
            // await _hubContext.Clients.All.OrderCreated(newOrderId, request.Amount);
            return Ok(new { Status = 201, OrderId = newOrderId, Amount = request.Amount });
        }
    }
}
