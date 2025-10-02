namespace ActividadEnClase.Api.DTOs.Branches;

public class BranchDto
{
    public int Id { get; set; }
    public string NumberComercial { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int CityId { get; set; }
    public int CompanyId { get; set; }
    public string CityName { get; set; } = string.Empty;
    public string RegionName { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
}
