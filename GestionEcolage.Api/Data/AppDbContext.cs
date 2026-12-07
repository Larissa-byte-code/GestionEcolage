// GestionEcolage.Api/Data/AppDbContext.cs
using GestionEcolage.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionEcolage.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // ---------- LES TABLES ----------
    // Chaque DbSet correspond à une table dans SQL Server.
    public DbSet<AnneeScolaire> AnneesScolaires => Set<AnneeScolaire>();
    public DbSet<Classe> Classes => Set<Classe>();

    // ---------- LES RÈGLES DE MAPPING ET DE RELATIONS ----------
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ===== ANNÉES SCOLAIRES =====
        modelBuilder.Entity<AnneeScolaire>(entity =>
        {
            entity.ToTable("AnneesScolaires");
            entity.HasKey(a => a.Id);

            // Libellé obligatoire (ex: "2026-2027") et unique : on refuse deux années avec le même nom
            entity.Property(a => a.Libelle)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasIndex(a => a.Libelle)
                .IsUnique();

            // Dates stockées en type SQL 'date' (sans heure)
            entity.Property(a => a.DateDebut)
                .HasColumnType("date")
                .IsRequired();

            entity.Property(a => a.DateFin)
                .HasColumnType("date")
                .IsRequired();

            entity.Property(a => a.EstCourante)
                .IsRequired();

            // Index unique filtré : SQL Server garantit qu'une seule ligne peut avoir EstCourante = 1
            entity.HasIndex(a => a.EstCourante)
                .IsUnique()
                .HasFilter("[EstCourante] = 1");
        });

        // ===== CLASSES =====
        modelBuilder.Entity<Classe>(entity =>
        {
            entity.ToTable("Classes");
            entity.HasKey(c => c.Id);

            // Niveau enregistré en entier (1 = TPS, 2 = PS...) pour que le tri suive l'ordre scolaire
            entity.Property(c => c.Niveau)
                .HasConversion<int>()
                .IsRequired();

            // Section enregistrée sous forme de chaîne d'un seul caractère ("A", "B"...)
            entity.Property(c => c.Section)
                .HasConversion<string>()
                .HasMaxLength(1)
                .IsRequired();

            // Propriété calculée en C# uniquement : aucune colonne 'Nom' n'est créée dans SQL Server
            entity.Ignore(c => c.Nom);

            // Unicité : pour une même année scolaire, on ne peut pas créer deux fois "CPA"
            entity.HasIndex(c => new { c.AnneeScolaireId, c.Niveau, c.Section })
                .IsUnique();

            // Relation : une classe appartient à UNE année scolaire ; une année a PLUSIEURS classes.
            // Restrict : on refuse de supprimer une année scolaire tant qu'elle contient des classes.
            entity.HasOne(c => c.AnneeScolaire)
                .WithMany(a => a.Classes)
                .HasForeignKey(c => c.AnneeScolaireId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
