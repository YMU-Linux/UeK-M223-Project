namespace MyApp.Dto.Constellation
{
    public class ConstellationReadDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ConstellationCreateDto
{
    public string Name { get; set; } = string.Empty;
}

}

