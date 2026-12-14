using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Semoctom.Models;

public class LeveeDechetterie
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Id { get; set; }

    public DateOnly DateLevee { get; set; }

    public decimal Quantite { get; set; }

    [Required]
    [MaxLength(20)]
    public string CodeDechetterie { get; set; } = string.Empty;

    public Dechetterie Dechetterie { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string CodeTypeDechet { get; set; } = string.Empty;

    public TypeDechet TypeDechet { get; set; } = null!;
}
