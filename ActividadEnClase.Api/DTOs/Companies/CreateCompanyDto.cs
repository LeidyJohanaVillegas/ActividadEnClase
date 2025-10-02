namespace ActividadEnClase.Api.DTOs.Companies;

public class CreateCompanyDto
{
    public string Name { get; set; } = string.Empty;
    public string Niu { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int CityId { get; set; }
    public string Email { get; set; } = string.Empty;
}
