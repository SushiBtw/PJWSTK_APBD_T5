using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cwiczenia5.Entities;

[Table("PCs")]
public class Pc
{
    [Key] public int Id { get; set; }
    [MaxLength(50)] public string Name { get; set; } = null!;
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }

    public ICollection<PcComponent> PcComponents { get; set; } = null!;
}