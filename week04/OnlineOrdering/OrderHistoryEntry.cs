namespace OnlineOrdering;

public class OrderHistoryEntry
{
    private readonly DateTimeOffset _placedAt;
    private readonly string _orderDetails;

    public OrderHistoryEntry(DateTimeOffset placedAt, string orderDetails)
    {
        _placedAt = placedAt;
        _orderDetails = orderDetails;
    }

    public DateTimeOffset GetPlacedAt()
    {
        return _placedAt;
    }

    public string GetOrderDetails()
    {
        return _orderDetails;
    }
}
