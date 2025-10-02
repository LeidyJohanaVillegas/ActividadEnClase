namespace ActividadEnClase.Domain.Entities;

public class Company
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Niu { get; set; } = string.Empty; // UK - Unique identifier
    public string Address { get; set; } = string.Empty;
    public int CityId { get; set; }
    public string Email { get; set; } = string.Empty;
    
    // Navigation properties
    public City City { get; set; } = null!;
    public ICollection<Branch> Branches { get; set; } = new List<Branch>();
}
