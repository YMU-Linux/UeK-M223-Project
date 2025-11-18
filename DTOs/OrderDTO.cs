using MyApp.Dto.OrderItem;

namespace MyApp.Dto.Order
{


public class OrderReadDto
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long? TableId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public List<OrderItemReadDto> Items { get; set; } = new();
}
    public class OrderCreateDto
{
    public long UserId { get; set; }
    public long? TableId { get; set; }
    public List<OrderItemCreateDto> Items { get; set; } = new();
}
public class OrderUpdateStatusDto
{
    public string Status { get; set; } = string.Empty;
}

}