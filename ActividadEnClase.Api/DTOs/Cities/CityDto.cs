namespace ActividadEnClase.Api.DTOs.Cities;

public class CityDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RegionId { get; set; }
    public string RegionName { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
}
