namespace MyApp.Dto.MenuItem
{
    public class MenuItemReadDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool Available { get; set; }
}

public class MenuItemCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
}

public class MenuItemUpdateAvailabilityDto
{
    public bool Available { get; set; }
}

}