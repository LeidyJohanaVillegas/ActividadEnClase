namespace ActividadEnClase.Api.DTOs.Regions;

public class CreateRegionDto
{
    public string Name { get; set; } = string.Empty;
    public int CountryId { get; set; }
}
