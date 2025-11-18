namespace MyApp.Dto.Table
{
    public class TableReadDto
{
    public long Id { get; set; }
    public int Capacity { get; set; }
    public string Status { get; set; } = string.Empty;
    public long? ConstellationId { get; set; }
}

public class TableCreateDto
{
    public int Capacity { get; set; }
    public string Status { get; set; } = "available";
    public long? ConstellationId { get; set; }
}

public class TableUpdateStatusDto
{
    public string Status { get; set; } = string.Empty;
}

}