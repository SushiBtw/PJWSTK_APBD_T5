using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cwiczenia5.Entities;

[Table("Components")]
public class Component
{
    [Key]
    [MaxLength(10)]
    [Column(TypeName = "char(10)")]
    public string Code { get; set; } = null!;

    [MaxLength(300)] public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;

    [ForeignKey(nameof(ComponentManufacturer))]
    public int ComponentManufacturersId { get; set; }

    [ForeignKey(nameof(ComponentType))] public int ComponentTypesId { get; set; }

    public ComponentManufacturer ComponentManufacturer { get; set; } = null!;
    public ComponentType ComponentType { get; set; } = null!;

    public ICollection<PcComponent> PcComponents { get; set; } = null!;
}