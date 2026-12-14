using System.ComponentModel.DataAnnotations;

namespace Semoctom.Models;

public class CommunauteCommunes
{
    [Key]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    public List<Commune> Communes { get; } = [];
}
