namespace ActividadEnClase.Api.DTOs.Regions;

public class RegionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int CountryId { get; set; }
    public string CountryName { get; set; } = string.Empty;
    public int CitiesCount { get; set; }
}
