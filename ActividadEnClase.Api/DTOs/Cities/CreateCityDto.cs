namespace ActividadEnClase.Api.DTOs.Cities;

public class CreateCityDto
{
    public string Name { get; set; } = string.Empty;
    public int RegionId { get; set; }
}
