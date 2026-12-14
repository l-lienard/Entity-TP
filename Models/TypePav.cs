using System.ComponentModel.DataAnnotations;

namespace Semoctom.Models;

public class TypePav
{
    [Key]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Libelle { get; set; } = string.Empty;

    [MaxLength(30)]
    public string Couleur { get; set; } = string.Empty;

    public List<TypeDechet> TypesDechet { get; } = [];

    public List<Emplacement> Emplacements { get; } = [];
}
