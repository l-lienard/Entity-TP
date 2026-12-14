using Microsoft.EntityFrameworkCore;
using Semoctom.Models;

namespace Semoctom.Data;

public class SemoctomContext : DbContext
{
    public DbSet<CommunauteCommunes> Communautes => Set<CommunauteCommunes>();
    public DbSet<Commune> Communes => Set<Commune>();
    public DbSet<TypePav> TypesPav => Set<TypePav>();
    public DbSet<TypeDechet> TypesDechet => Set<TypeDechet>();
    public DbSet<Dechetterie> Dechetteries => Set<Dechetterie>();
    public DbSet<LeveeDechetterie> LeveesDechetterie => Set<LeveeDechetterie>();
    public DbSet<Socle> Socles => Set<Socle>();
    public DbSet<Emplacement> Emplacements => Set<Emplacement>();
    public DbSet<LeveePav> LeveesPav => Set<LeveePav>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connexion = "Server=localhost;Port=3306;Database=semoctom;User=root;Password=;";
        optionsBuilder.UseMySql(connexion, ServerVersion.AutoDetect(connexion));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CommunauteCommunes>().ToTable("CommunauteCommunes");

        modelBuilder.Entity<Commune>(e =>
        {
            e.ToTable("Commune");
            e.HasOne(c => c.Communaute)
                .WithMany(cc => cc.Communes)
                .HasForeignKey(c => c.CodeCommunaute)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TypePav>().ToTable("TypePAV");

        modelBuilder.Entity<TypeDechet>(e =>
        {
            e.ToTable("TypeDechet");
            e.HasOne(t => t.TypePav)
                .WithMany(tp => tp.TypesDechet)
                .HasForeignKey(t => t.CodeTypePav)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Dechetterie>().ToTable("Dechetterie");

        modelBuilder.Entity<LeveeDechetterie>(e =>
        {
            e.ToTable("LeveeDechetterie");
            e.Property(l => l.Quantite).HasPrecision(10, 2);
            e.HasOne(l => l.Dechetterie)
                .WithMany(d => d.Levees)
                .HasForeignKey(l => l.CodeDechetterie)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(l => l.TypeDechet)
                .WithMany(t => t.LeveesDechetterie)
                .HasForeignKey(l => l.CodeTypeDechet)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Socle>(e =>
        {
            e.ToTable("Socle");
            e.HasOne(s => s.Commune)
                .WithMany(c => c.Socles)
                .HasForeignKey(s => s.CodeCommune)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Emplacement>(e =>
        {
            e.ToTable("Emplacement");
            e.HasKey(em => new { em.CodeSocle, em.Numero });
            e.Property(em => em.Numero).ValueGeneratedNever();
            e.HasOne(em => em.Socle)
                .WithMany(s => s.Emplacements)
                .HasForeignKey(em => em.CodeSocle)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(em => em.TypePav)
                .WithMany(tp => tp.Emplacements)
                .HasForeignKey(em => em.CodeTypePav)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LeveePav>(e =>
        {
            e.ToTable("LeveePAV");
            e.Property(l => l.PoidsNet).HasPrecision(10, 2);
            e.HasOne(l => l.Emplacement)
                .WithMany(em => em.Levees)
                .HasForeignKey(l => new { l.CodeSocle, l.NumeroEmplacement })
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
