using System.ComponentModel.DataAnnotations;

namespace Semoctom.Models;

public class Commune
{
    [Key]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    public int Population { get; set; }

    public int NbFoyers { get; set; }

    [Required]
    [MaxLength(20)]
    public string CodeCommunaute { get; set; } = string.Empty;

    public CommunauteCommunes Communaute { get; set; } = null!;

    public List<Socle> Socles { get; } = [];
}
