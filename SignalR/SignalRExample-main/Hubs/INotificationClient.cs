namespace SignalRExample.Hubs;

public interface INotificationClient
{
    Task OrderCreated(string orderId, decimal amount);
    Task RecieveSystemMessage(string message);
    Task ReceiveChatMessage(string message, string? roomName, bool isGlobal);
}
