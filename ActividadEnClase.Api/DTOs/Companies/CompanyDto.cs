namespace ActividadEnClase.Api.DTOs.Companies;

public class CompanyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Niu { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int CityId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public string RegionName { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
}
