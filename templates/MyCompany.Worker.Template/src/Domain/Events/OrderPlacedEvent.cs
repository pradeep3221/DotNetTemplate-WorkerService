namespace WorkerService.Domain.Events;

public class OrderPlacedEvent : IntegrationEvent
{
    public int OrderId { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }

    public OrderPlacedEvent() { }

    public OrderPlacedEvent(int orderId, string customerName, decimal totalAmount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(orderId);
        ArgumentException.ThrowIfNullOrWhiteSpace(customerName);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(totalAmount);

        OrderId = orderId;
        CustomerName = customerName;
        TotalAmount = totalAmount;
    }
}
