using Microsoft.EntityFrameworkCore;
using Semoctom.Data;
using Semoctom.Models;

namespace Semoctom.Requetes;

public class Verification(SemoctomContext db)
{
    public void Effectifs()
    {
        var lignes = new List<(string Donnees, int Attendues, int Obtenues)>
        {
            ("Communautés de communes", 4, db.Communautes.Count()),
            ("Communes", 13, db.Communes.Count()),
            ("Types de PAV", 4, db.TypesPav.Count()),
            ("Types de déchets", 11, db.TypesDechet.Count()),
            ("Déchetteries", 2, db.Dechetteries.Count()),
            ("Levées de déchetterie", 10, db.LeveesDechetterie.Count()),
            ("Socles", 15, db.Socles.Count()),
            ("Emplacements", 20, db.Emplacements.Count()),
            ("Levées de PAV", 21, db.LeveesPav.Count())
        };

        Console.WriteLine($"{"Données",-28}{"Attendues",11}{"En base",10}  Résultat");
        foreach (var (donnees, attendues, obtenues) in lignes)
            Console.WriteLine($"{donnees,-28}{attendues,11}{obtenues,10}  {(attendues == obtenues ? "OK" : "ÉCART")}");

        Console.WriteLine(new string('-', 60));
        Console.WriteLine($"{"Total",-28}{lignes.Sum(l => l.Attendues),11}{lignes.Sum(l => l.Obtenues),10}");
    }

    public void HabitantsParCommunaute()
    {
        var resultats = db.Communautes
            .Select(c => new
            {
                c.Code,
                c.Nom,
                NbCommunes = c.Communes.Count,
                Habitants = c.Communes.Sum(m => m.Population)
            })
            .OrderBy(c => c.Nom)
            .ToList();

        foreach (var r in resultats)
            Console.WriteLine($"{r.Code} - {r.Nom} : {r.Habitants} habitants ({r.NbCommunes} communes)");
    }

    public void QuantiteParDechetterie()
    {
        var resultats = db.Dechetteries
            .Select(d => new
            {
                d.Code,
                d.Adresse,
                Total = d.Levees.Sum(l => l.Quantite)
            })
            .OrderBy(d => d.Code)
            .ToList();

        foreach (var r in resultats)
            Console.WriteLine($"{r.Code} - {r.Adresse} : {r.Total} kg");
    }

    public void FicheDeParcours(DateOnly date)
    {
        var emplacements = db.Emplacements
            .AsNoTracking()
            .Include(e => e.Socle).ThenInclude(s => s.Commune)
            .Include(e => e.TypePav)
            .Include(e => e.Levees)
            .ToList();

        var fiche = emplacements
            .Where(e => ProchaineLevee(e) == date)
            .OrderBy(e => e.Socle.Commune.Nom)
            .ThenBy(e => e.CodeSocle)
            .ThenBy(e => e.Numero)
            .GroupBy(e => e.Socle.Commune.Nom)
            .ToList();

        Console.WriteLine($"FICHE DE PARCOURS DU {date:dd/MM/yyyy}");

        if (fiche.Count == 0)
        {
            Console.WriteLine("Aucun emplacement à lever ce jour.");
            return;
        }

        foreach (var commune in fiche)
        {
            Console.WriteLine();
            Console.WriteLine(commune.Key);
            foreach (var e in commune)
                Console.WriteLine($"  Socle {e.CodeSocle,-8} {e.Socle.Localisation,-35} empl. {e.Numero,-3} {e.TypePav.Code} ({e.TypePav.Libelle})");
        }
    }

    public void PoidsMoyenParTypePav()
    {
        var resultats = db.LeveesPav
            .GroupBy(l => new { l.Emplacement.TypePav.Code, l.Emplacement.TypePav.Libelle })
            .Select(g => new
            {
                g.Key.Code,
                g.Key.Libelle,
                NbLevees = g.Count(),
                Moyenne = g.Average(l => l.PoidsNet)
            })
            .OrderBy(r => r.Code)
            .ToList();

        foreach (var r in resultats)
            Console.WriteLine($"{r.Code} - {r.Libelle} : {r.Moyenne:F2} kg en moyenne ({r.NbLevees} levées)");
    }

    public void CommunesSansVerre()
    {
        var communes = db.Communes
            .Where(c => !c.Socles.Any(s => s.Emplacements.Any(e => e.TypePav.Libelle.ToLower().Contains("verre"))))
            .OrderBy(c => c.Nom)
            .Select(c => new { c.Code, c.Nom })
            .ToList();

        if (communes.Count == 0)
            Console.WriteLine("Toutes les communes possèdent au moins un PAV de verre.");

        foreach (var c in communes)
            Console.WriteLine($"{c.Code} - {c.Nom}");
    }

    private static DateOnly? ProchaineLevee(Emplacement e)
    {
        if (e.DateProchaineLevee != null)
            return e.DateProchaineLevee;

        var derniere = e.Levees.OrderByDescending(l => l.DateLevee).FirstOrDefault();
        return derniere?.DateLevee.AddDays(e.Frequence);
    }
}
