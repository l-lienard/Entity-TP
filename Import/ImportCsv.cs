using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Semoctom.Data;
using Semoctom.Models;

namespace Semoctom.Import;

public class ImportCsv
{
    private static readonly string[] Ordre =
    [
        "COMMUNAUTE", "COMMUNE", "TYPE_PAV", "TYPE_DECHET", "DECHETTERIE",
        "SOCLE", "EMPLACEMENT", "LEVEE_DECHETTERIE", "LEVEE_PAV"
    ];

    private static readonly string[] FormatsDate = ["dd/MM/yyyy", "d/M/yyyy"];

    private readonly SemoctomContext _db;
    private readonly Dictionary<string, Compteur> _compteurs = new();
    private readonly List<string> _rejets = [];

    public ImportCsv(SemoctomContext db)
    {
        _db = db;
        foreach (var entite in Ordre)
            _compteurs[entite] = new Compteur();
    }

    public void Executer(string chemin)
    {
        var lignes = Lire(chemin);

        foreach (var entite in Ordre)
            foreach (var ligne in lignes.Where(l => l.Entite == entite))
                Traiter(ligne);

        foreach (var ligne in lignes.Where(l => !Ordre.Contains(l.Entite)))
            Rejeter(ligne, $"type de ligne inconnu \"{ligne.Entite}\"");

        AfficherCompteRendu(lignes.Count);
    }

    private List<LigneCsv> Lire(string chemin)
    {
        var lignes = new List<LigneCsv>();
        var numero = 0;

        foreach (var texte in File.ReadLines(chemin, Encoding.UTF8))
        {
            numero++;
            if (numero == 1 || string.IsNullOrWhiteSpace(texte))
                continue;

            var colonnes = texte.Split(';');
            var champs = new string[5];
            for (var i = 0; i < 5; i++)
                champs[i] = i + 1 < colonnes.Length ? colonnes[i + 1].Trim() : string.Empty;

            var ligne = new LigneCsv(numero, colonnes[0].Trim().ToUpperInvariant(), champs);
            lignes.Add(ligne);
            CompteurDe(ligne.Entite).Lues++;
        }

        return lignes;
    }

    private void Traiter(LigneCsv ligne)
    {
        try
        {
            var ajoutee = ligne.Entite switch
            {
                "COMMUNAUTE" => ImporterCommunaute(ligne.Champs),
                "COMMUNE" => ImporterCommune(ligne.Champs),
                "TYPE_PAV" => ImporterTypePav(ligne.Champs),
                "TYPE_DECHET" => ImporterTypeDechet(ligne.Champs),
                "DECHETTERIE" => ImporterDechetterie(ligne.Champs),
                "SOCLE" => ImporterSocle(ligne.Champs),
                "EMPLACEMENT" => ImporterEmplacement(ligne.Champs),
                "LEVEE_DECHETTERIE" => ImporterLeveeDechetterie(ligne.Champs),
                "LEVEE_PAV" => ImporterLeveePav(ligne.Champs),
                _ => throw new LigneInvalideException("type de ligne inconnu")
            };

            if (ajoutee)
            {
                _db.SaveChanges();
                CompteurDe(ligne.Entite).Importees++;
            }
            else
            {
                CompteurDe(ligne.Entite).DejaPresentes++;
            }
        }
        catch (LigneInvalideException ex)
        {
            Rejeter(ligne, ex.Message);
        }
        catch (DbUpdateException ex)
        {
            _db.ChangeTracker.Clear();
            Rejeter(ligne, ex.InnerException?.Message ?? ex.Message);
        }
    }

    private bool ImporterCommunaute(string[] c)
    {
        var code = Texte(c, 0, "code");
        var nom = Texte(c, 1, "nom");

        if (_db.Communautes.Find(code) != null)
            return false;

        _db.Communautes.Add(new CommunauteCommunes { Code = code, Nom = nom });
        return true;
    }

    private bool ImporterCommune(string[] c)
    {
        var code = Texte(c, 0, "code");
        var nom = Texte(c, 1, "nom");
        var population = Entier(c, 2, "population");
        var foyers = Entier(c, 3, "nombre de foyers");
        var codeCommunaute = Texte(c, 4, "code communauté");

        if (_db.Communes.Find(code) != null)
            return false;

        if (_db.Communautes.Find(codeCommunaute) == null)
            throw new LigneInvalideException($"communauté de communes inconnue \"{codeCommunaute}\"");

        _db.Communes.Add(new Commune
        {
            Code = code,
            Nom = nom,
            Population = population,
            NbFoyers = foyers,
            CodeCommunaute = codeCommunaute
        });
        return true;
    }

    private bool ImporterTypePav(string[] c)
    {
        var code = Texte(c, 0, "code");
        var libelle = Texte(c, 1, "libellé");
        var couleur = c[2];

        if (_db.TypesPav.Find(code) != null)
            return false;

        _db.TypesPav.Add(new TypePav { Code = code, Libelle = libelle, Couleur = couleur });
        return true;
    }

    private bool ImporterTypeDechet(string[] c)
    {
        var code = Texte(c, 0, "code");
        var libelle = Texte(c, 1, "libellé");
        string? codeTypePav = string.IsNullOrEmpty(c[2]) ? null : c[2];

        if (_db.TypesDechet.Find(code) != null)
            return false;

        if (codeTypePav != null && _db.TypesPav.Find(codeTypePav) == null)
            throw new LigneInvalideException($"type de PAV inconnu \"{codeTypePav}\"");

        _db.TypesDechet.Add(new TypeDechet { Code = code, Libelle = libelle, CodeTypePav = codeTypePav });
        return true;
    }

    private bool ImporterDechetterie(string[] c)
    {
        var code = Texte(c, 0, "code");
        var adresse = Texte(c, 1, "adresse");

        if (_db.Dechetteries.Find(code) != null)
            return false;

        _db.Dechetteries.Add(new Dechetterie
        {
            Code = code,
            Adresse = adresse,
            Telephone = c[2],
            Horaires = c[3],
            Responsable = c[4]
        });
        return true;
    }

    private bool ImporterSocle(string[] c)
    {
        var code = Texte(c, 0, "code");
        var localisation = Texte(c, 1, "localisation");
        var codeCommune = Texte(c, 2, "code commune");

        if (_db.Socles.Find(code) != null)
            return false;

        if (_db.Communes.Find(codeCommune) == null)
            throw new LigneInvalideException($"commune inconnue \"{codeCommune}\"");

        _db.Socles.Add(new Socle { Code = code, Localisation = localisation, CodeCommune = codeCommune });
        return true;
    }

    private bool ImporterEmplacement(string[] c)
    {
        var codeSocle = Texte(c, 0, "code socle");
        var numero = Entier(c, 1, "numéro d'emplacement");
        var codeTypePav = Texte(c, 2, "code type de PAV");
        var frequence = Entier(c, 3, "fréquence");
        var prochaine = string.IsNullOrEmpty(c[4]) ? (DateOnly?)null : Date(c, 4, "date de prochaine levée");

        if (frequence <= 0)
            throw new LigneInvalideException($"fréquence invalide \"{c[3]}\"");

        if (_db.Emplacements.Find(codeSocle, numero) != null)
            return false;

        if (_db.Socles.Find(codeSocle) == null)
            throw new LigneInvalideException($"socle inconnu \"{codeSocle}\"");

        if (_db.TypesPav.Find(codeTypePav) == null)
            throw new LigneInvalideException($"type de PAV inconnu \"{codeTypePav}\"");

        _db.Emplacements.Add(new Emplacement
        {
            CodeSocle = codeSocle,
            Numero = numero,
            CodeTypePav = codeTypePav,
            Frequence = frequence,
            DateProchaineLevee = prochaine
        });
        return true;
    }

    private bool ImporterLeveeDechetterie(string[] c)
    {
        var id = Entier(c, 0, "identifiant");
        var codeDechetterie = Texte(c, 1, "code déchetterie");
        var codeTypeDechet = Texte(c, 2, "code type de déchet");
        var date = Date(c, 3, "date de levée");
        var quantite = Nombre(c, 4, "quantité");

        if (_db.LeveesDechetterie.Find(id) != null)
            return false;

        if (_db.Dechetteries.Find(codeDechetterie) == null)
            throw new LigneInvalideException($"déchetterie inconnue \"{codeDechetterie}\"");

        if (_db.TypesDechet.Find(codeTypeDechet) == null)
            throw new LigneInvalideException($"type de déchet inconnu \"{codeTypeDechet}\"");

        _db.LeveesDechetterie.Add(new LeveeDechetterie
        {
            Id = id,
            CodeDechetterie = codeDechetterie,
            CodeTypeDechet = codeTypeDechet,
            DateLevee = date,
            Quantite = quantite
        });
        return true;
    }

    private bool ImporterLeveePav(string[] c)
    {
        var id = Entier(c, 0, "identifiant");
        var codeSocle = Texte(c, 1, "code socle");
        var numero = Entier(c, 2, "numéro d'emplacement");
        var date = Date(c, 3, "date de levée");
        var poids = Nombre(c, 4, "poids net");

        if (_db.LeveesPav.Find(id) != null)
            return false;

        if (_db.Emplacements.Find(codeSocle, numero) == null)
            throw new LigneInvalideException($"emplacement inconnu \"{codeSocle} n°{numero}\"");

        _db.LeveesPav.Add(new LeveePav
        {
            Id = id,
            CodeSocle = codeSocle,
            NumeroEmplacement = numero,
            DateLevee = date,
            PoidsNet = poids
        });
        return true;
    }

    private static string Texte(string[] c, int i, string nom)
    {
        if (string.IsNullOrEmpty(c[i]))
            throw new LigneInvalideException($"{nom} manquant");
        return c[i];
    }

    private static int Entier(string[] c, int i, string nom)
    {
        var valeur = c[i].Replace(" ", "");
        if (!int.TryParse(valeur, NumberStyles.Integer, CultureInfo.InvariantCulture, out var resultat) || resultat < 0)
            throw new LigneInvalideException($"{nom} invalide \"{c[i]}\"");
        return resultat;
    }

    private static decimal Nombre(string[] c, int i, string nom)
    {
        var valeur = c[i].Replace(" ", "").Replace(',', '.');
        if (!decimal.TryParse(valeur, NumberStyles.Number, CultureInfo.InvariantCulture, out var resultat) || resultat < 0)
            throw new LigneInvalideException($"{nom} invalide \"{c[i]}\"");
        return resultat;
    }

    private static DateOnly Date(string[] c, int i, string nom)
    {
        if (!DateOnly.TryParseExact(c[i], FormatsDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out var resultat))
            throw new LigneInvalideException($"{nom} invalide \"{c[i]}\"");
        return resultat;
    }

    private Compteur CompteurDe(string entite)
    {
        if (!_compteurs.TryGetValue(entite, out var compteur))
        {
            compteur = new Compteur();
            _compteurs[entite] = compteur;
        }
        return compteur;
    }

    private void Rejeter(LigneCsv ligne, string raison)
    {
        CompteurDe(ligne.Entite).Rejetees++;
        var message = $"Ligne {ligne.Numero} ({ligne.Entite}) rejetée : {raison}";
        _rejets.Add(message);
        Console.WriteLine(message);
    }

    private void AfficherCompteRendu(int total)
    {
        Console.WriteLine();
        Console.WriteLine("===== COMPTE RENDU D'IMPORT =====");
        Console.WriteLine($"{"Type",-20}{"Lues",8}{"Importées",12}{"Déjà en base",15}{"Rejetées",10}");

        foreach (var (entite, cpt) in _compteurs)
            Console.WriteLine($"{entite,-20}{cpt.Lues,8}{cpt.Importees,12}{cpt.DejaPresentes,15}{cpt.Rejetees,10}");

        Console.WriteLine(new string('-', 65));
        Console.WriteLine($"{"TOTAL",-20}{total,8}{_compteurs.Values.Sum(x => x.Importees),12}{_compteurs.Values.Sum(x => x.DejaPresentes),15}{_compteurs.Values.Sum(x => x.Rejetees),10}");

        if (_rejets.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Lignes rejetées :");
            foreach (var rejet in _rejets)
                Console.WriteLine($"  {rejet}");
        }
    }
}

public record LigneCsv(int Numero, string Entite, string[] Champs);

public class Compteur
{
    public int Lues { get; set; }
    public int Importees { get; set; }
    public int DejaPresentes { get; set; }
    public int Rejetees { get; set; }
}

public class LigneInvalideException(string message) : Exception(message);
