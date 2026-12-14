using System.ComponentModel.DataAnnotations;

namespace Semoctom.Models;

public class Socle
{
    [Key]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Localisation { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string CodeCommune { get; set; } = string.Empty;

    public Commune Commune { get; set; } = null!;

    public List<Emplacement> Emplacements { get; } = [];
}
