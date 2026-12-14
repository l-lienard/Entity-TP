# TP SEMOCTOM – Missions 2, 3 et 4

## Structure du projet

```
Semoctom/
├── Semoctom.csproj
├── Program.cs                 menu console
├── Data/
│   ├── SemoctomContext.cs     DbContext + OnModelCreating
│   └── semoctom_donnees.csv   à copier ici (fichier fourni par le prof)
├── Models/                    une classe par table (9)
├── Import/ImportCsv.cs        mission 3
└── Requetes/Verification.cs   mission 4
```

## Mission 2 : mise en place

1. Visual Studio > Application console C# > nom **Semoctom** > **.NET 10**.
2. Paquets NuGet (tous en 10.0.x) :
   - Microsoft.EntityFrameworkCore
   - Microsoft.EntityFrameworkCore.Design
   - Microsoft.EntityFrameworkCore.Tools
   - Microting.EntityFrameworkCore.MySql
   (en .NET 8 : tout en 8.0.x et Pomelo.EntityFrameworkCore.MySql à la place de Microting)
3. Copier les dossiers `Models`, `Data`, `Import`, `Requetes` et `Program.cs`.
4. Mettre `semoctom_donnees.csv` dans `Data` > Propriétés > *Copier dans le répertoire de sortie* = **Copier si plus récent** (déjà fait si tu reprends le `.csproj`).
5. Adapter `User` / `Password` dans `SemoctomContext.cs`.
6. MySQL démarré, puis dans la Console du Gestionnaire de package :

```
Add-Migration Initial
Update-Database
```

7. Vérifier dans phpMyAdmin / Workbench : base `semoctom`, 9 tables + `__EFMigrationsHistory`.
   Capture à faire : la structure + le concepteur (schéma relationnel) de phpMyAdmin.

## Schéma relationnel obtenu

- CommunauteCommunes (**Code**, Nom)
- Commune (**Code**, Nom, Population, NbFoyers, #CodeCommunaute)
- TypePAV (**Code**, Libelle, Couleur)
- TypeDechet (**Code**, Libelle, #CodeTypePav *nullable*)
- Dechetterie (**Code**, Adresse, Telephone, Horaires, Responsable)
- LeveeDechetterie (**Id**, DateLevee, Quantite, #CodeDechetterie, #CodeTypeDechet)
- Socle (**Code**, Localisation, #CodeCommune)
- Emplacement (**#CodeSocle, Numero**, Frequence, DateProchaineLevee, #CodeTypePav)
- LeveePAV (**Id**, DateLevee, PoidsNet, #(CodeSocle, NumeroEmplacement))

Choix à mentionner : Emplacement est identifié relativement au socle (clé composée), TypeDechet.CodeTypePav est nullable car certains déchets n'existent qu'en déchetterie, les identifiants du CSV sont conservés (pas d'auto-incrément), suppressions en Restrict.

## Mission 3 : import

Menu **1**. L'appli :
- lit tout le fichier ligne par ligne et range chaque ligne selon sa colonne `entite` ;
- traite les types dans l'ordre des dépendances (COMMUNAUTE → COMMUNE → TYPE_PAV → TYPE_DECHET → DECHETTERIE → SOCLE → EMPLACEMENT → LEVEE_DECHETTERIE → LEVEE_PAV), quel que soit l'ordre du fichier ;
- vérifie la clé avant d'insérer : relancée, elle compte les lignes en « Déjà en base » au lieu de créer des doublons ;
- rejette sans s'arrêter les lignes invalides (référence inconnue, nombre/date invalide, champ manquant, type inconnu, erreur MySQL) et affiche la raison ;
- affiche le compte rendu : lues / importées / déjà en base / rejetées par type + total.

Capture à faire : le compte rendu du premier import (100 lues, 100 importées) et éventuellement celui d'une relance (100 déjà en base).

## Mission 4 : vérification

Menu **2** : comparaison des effectifs avec le tableau du sujet (OK / ÉCART).
Menus **3 à 7** : les 5 questions. Les mêmes en SQL pour phpMyAdmin :

```sql
-- 1. Habitants par communauté
SELECT cc.Code, cc.Nom, SUM(c.Population) AS Habitants
FROM CommunauteCommunes cc
JOIN Commune c ON c.CodeCommunaute = cc.Code
GROUP BY cc.Code, cc.Nom;

-- 2. Quantité totale par déchetterie
SELECT d.Code, d.Adresse, SUM(l.Quantite) AS TotalKg
FROM Dechetterie d
LEFT JOIN LeveeDechetterie l ON l.CodeDechetterie = d.Code
GROUP BY d.Code, d.Adresse;

-- 3. Fiche de parcours du 17/09/2014
SELECT co.Nom AS Commune, s.Code AS Socle, s.Localisation, e.Numero, t.Code AS TypePAV
FROM Emplacement e
JOIN Socle s ON s.Code = e.CodeSocle
JOIN Commune co ON co.Code = s.CodeCommune
JOIN TypePAV t ON t.Code = e.CodeTypePav
WHERE e.DateProchaineLevee = '2014-09-17'
ORDER BY co.Nom, s.Code, e.Numero;

-- 4. Poids net moyen par type de PAV
SELECT t.Code, t.Libelle, ROUND(AVG(l.PoidsNet), 2) AS PoidsMoyen
FROM LeveePAV l
JOIN Emplacement e ON e.CodeSocle = l.CodeSocle AND e.Numero = l.NumeroEmplacement
JOIN TypePAV t ON t.Code = e.CodeTypePav
GROUP BY t.Code, t.Libelle;

-- 5. Communes sans PAV de verre
SELECT c.Code, c.Nom
FROM Commune c
WHERE c.Code NOT IN (
    SELECT s.CodeCommune
    FROM Socle s
    JOIN Emplacement e ON e.CodeSocle = s.Code
    JOIN TypePAV t ON t.Code = e.CodeTypePav
    WHERE t.Libelle LIKE '%verre%'
)
ORDER BY c.Nom;
```

## Dépannage rapide

| Problème | Solution |
|---|---|
| `Fichier introuvable` au menu 1 | CSV pas dans `Data` ou pas copié dans la sortie |
| `Unable to connect` | MySQL éteint ou mauvais port |
| Erreur de version au démarrage | tous les paquets EF en 10.0.x |
| Beaucoup de rejets « invalide » | ouvrir le CSV : vérifier séparateur `;` et format des dates |
| Table already exists | supprimer la base `semoctom` puis `Update-Database` |
