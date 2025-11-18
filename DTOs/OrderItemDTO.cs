namespace MyApp.Dto.OrderItem
{
public class OrderItemReadDto
{
    public long Id { get; set; }
    public long MenuItemId { get; set; }
    public int Quantity { get; set; }
    public string? SpecialInstructions { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class OrderItemCreateDto
{
    public long MenuItemId { get; set; }
    public int Quantity { get; set; }
    public string? SpecialInstructions { get; set; }
}


public class OrderItemUpdateStatusDto
{
    public string Status { get; set; } = string.Empty;
}

}