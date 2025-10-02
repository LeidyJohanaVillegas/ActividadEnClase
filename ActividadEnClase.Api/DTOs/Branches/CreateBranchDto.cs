namespace ActividadEnClase.Api.DTOs.Branches;

public class CreateBranchDto
{
    public string NumberComercial { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int CityId { get; set; }
    public int CompanyId { get; set; }
}
