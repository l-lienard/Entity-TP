using System.ComponentModel.DataAnnotations;

namespace Semoctom.Models;

public class Emplacement
{
    [MaxLength(20)]
    public string CodeSocle { get; set; } = string.Empty;

    public int Numero { get; set; }

    public int Frequence { get; set; }

    public DateOnly? DateProchaineLevee { get; set; }

    public Socle Socle { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string CodeTypePav { get; set; } = string.Empty;

    public TypePav TypePav { get; set; } = null!;

    public List<LeveePav> Levees { get; } = [];
}
