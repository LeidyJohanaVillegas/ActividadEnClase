namespace ActividadEnClase.Domain.Entities;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RegionId { get; set; }
    
    // Navigation properties
    public Region Region { get; set; } = null!;
    public ICollection<Company> Companies { get; set; } = new List<Company>();
    public ICollection<Branch> Branches { get; set; } = new List<Branch>();
}
