using System.Globalization;
using System.Text;
using Semoctom.Data;
using Semoctom.Import;
using Semoctom.Requetes;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var cheminCsv = Path.Combine(AppContext.BaseDirectory, "Data", "semoctom_donnees.csv");
var quitter = false;

while (!quitter)
{
    Console.WriteLine();
    Console.WriteLine("===== GESTOCTOM =====");
    Console.WriteLine("1. Importer le fichier CSV");
    Console.WriteLine("2. Vérifier les effectifs");
    Console.WriteLine("3. Habitants par communauté de communes");
    Console.WriteLine("4. Quantité enlevée par déchetterie");
    Console.WriteLine("5. Fiche de parcours d'une journée");
    Console.WriteLine("6. Poids net moyen par type de PAV");
    Console.WriteLine("7. Communes sans PAV de verre");
    Console.WriteLine("0. Quitter");
    Console.Write("Choix : ");

    var choix = Console.ReadLine()?.Trim();
    Console.WriteLine();

    try
    {
        using var db = new SemoctomContext();
        var verification = new Verification(db);

        switch (choix)
        {
            case "1":
                if (!File.Exists(cheminCsv))
                {
                    Console.WriteLine($"Fichier introuvable : {cheminCsv}");
                    break;
                }
                new ImportCsv(db).Executer(cheminCsv);
                break;
            case "2":
                verification.Effectifs();
                break;
            case "3":
                verification.HabitantsParCommunaute();
                break;
            case "4":
                verification.QuantiteParDechetterie();
                break;
            case "5":
                Console.Write("Date (jj/mm/aaaa, Entrée = 17/09/2014) : ");
                var saisie = Console.ReadLine()?.Trim();
                var date = new DateOnly(2014, 9, 17);
                if (!string.IsNullOrEmpty(saisie)
                    && !DateOnly.TryParseExact(saisie, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                {
                    Console.WriteLine("Date invalide.");
                    break;
                }
                verification.FicheDeParcours(date);
                break;
            case "6":
                verification.PoidsMoyenParTypePav();
                break;
            case "7":
                verification.CommunesSansVerre();
                break;
            case "0":
                quitter = true;
                break;
            default:
                Console.WriteLine("Choix invalide.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erreur : {ex.Message}");
    }
}
