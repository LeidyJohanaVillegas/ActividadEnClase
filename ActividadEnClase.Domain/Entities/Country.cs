namespace ActividadEnClase.Domain.Entities;

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    // Navigation properties
    public ICollection<Region> Regions { get; set; } = new List<Region>();
}
