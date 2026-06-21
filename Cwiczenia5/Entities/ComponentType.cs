using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cwiczenia5.Entities;

[Table("ComponentTypes")]
public class ComponentType
{
    [Key] public int Id { get; set; }
    [MaxLength(30)] public string Abbreviation { get; set; } = null!;
    [MaxLength(150)] public string Name { get; set; } = null!;

    public ICollection<Component> Components { get; set; } = null!;
}