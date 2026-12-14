using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Semoctom.Models;

public class LeveePav
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    public DateOnly DateLevee { get; set; }

    public decimal PoidsNet { get; set; }

    [Required]
    [MaxLength(20)]
    public string CodeSocle { get; set; } = string.Empty;

    public int NumeroEmplacement { get; set; }

    public Emplacement Emplacement { get; set; } = null!;
}
