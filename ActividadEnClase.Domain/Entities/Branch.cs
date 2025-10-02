namespace ActividadEnClase.Domain.Entities;

public class Branch
{
    public int Id { get; set; }
    public string NumberComercial { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int CityId { get; set; }
    public int CompanyId { get; set; }
    
    // Navigation properties
    public City City { get; set; } = null!;
    public Company Company { get; set; } = null!;
}
