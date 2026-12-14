using System.ComponentModel.DataAnnotations;

namespace Semoctom.Models;

public class Dechetterie
{
    [Key]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Adresse { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Telephone { get; set; } = string.Empty;

    [MaxLength(150)]
    public string Horaires { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Responsable { get; set; } = string.Empty;

    public List<LeveeDechetterie> Levees { get; } = [];
}
