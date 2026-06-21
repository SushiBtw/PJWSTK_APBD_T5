using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Cwiczenia5.Entities;

[Table("PCComponents")]
[PrimaryKey(nameof(PcId), nameof(ComponentCode))]
public class PcComponent
{
    [ForeignKey(nameof(Pc))] public int PcId { get; set; }

    [MaxLength(10)]
    [Column(TypeName = "char(10)")]
    [ForeignKey(nameof(Component))]
    public string ComponentCode { get; set; } = null!;

    public int Amount { get; set; }

    public Pc Pc { get; set; } = null!;
    public Component Component { get; set; } = null!;
}