using System.ComponentModel.DataAnnotations;

namespace Semoctom.Models;

public class TypeDechet
{
    [Key]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Libelle { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? CodeTypePav { get; set; }

    public TypePav? TypePav { get; set; }

    public List<LeveeDechetterie> LeveesDechetterie { get; } = [];
}
