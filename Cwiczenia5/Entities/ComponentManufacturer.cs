using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cwiczenia5.Entities;

[Table("ComponentManufacturers")]
public class ComponentManufacturer
{
    [Key] public int Id { get; set; }
    [MaxLength(30)] public string Abbreviation { get; set; } = null!;
    [MaxLength(300)] public string FullName { get; set; } = null!;
    public DateOnly FoundationDate { get; set; }

    public ICollection<Component> Components { get; set; } = null!;
}