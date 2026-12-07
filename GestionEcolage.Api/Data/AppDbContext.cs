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
    public DbSet<AnneeScolaire> AnneesScolaires => Set<AnneeScolaire>();
    public DbSet<Classe> Classes => Set<Classe>();
    public DbSet<Eleve> Eleves => Set<Eleve>();
    public DbSet<Parent> Parents => Set<Parent>();
    public DbSet<EleveParent> EleveParents => Set<EleveParent>();
    public DbSet<Inscription> Inscriptions => Set<Inscription>();
    public DbSet<HistoriqueChangementClasse> HistoriqueChangementsClasse => Set<HistoriqueChangementClasse>();

    // ---------- LES RÈGLES DE MAPPING ET DE RELATIONS ----------
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ===== ANNÉES SCOLAIRES =====
        modelBuilder.Entity<AnneeScolaire>(entity =>
        {
            entity.ToTable("AnneesScolaires");
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Libelle).HasMaxLength(20).IsRequired();
            entity.HasIndex(a => a.Libelle).IsUnique();

            entity.Property(a => a.DateDebut).HasColumnType("date").IsRequired();
            entity.Property(a => a.DateFin).HasColumnType("date").IsRequired();
            entity.Property(a => a.EstCourante).IsRequired();

            // Une seule année courante à la fois
            entity.HasIndex(a => a.EstCourante)
                .IsUnique()
                .HasFilter("[EstCourante] = 1");
        });

        // ===== CLASSES =====
        modelBuilder.Entity<Classe>(entity =>
        {
            entity.ToTable("Classes");
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Niveau).HasConversion<int>().IsRequired();
            entity.Property(c => c.Section).HasConversion<string>().HasMaxLength(1).IsRequired();
            entity.Ignore(c => c.Nom);

            entity.HasIndex(c => new { c.AnneeScolaireId, c.Niveau, c.Section }).IsUnique();

            entity.HasOne(c => c.AnneeScolaire)
                .WithMany(a => a.Classes)
                .HasForeignKey(c => c.AnneeScolaireId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ===== ÉLÈVES =====
        modelBuilder.Entity<Eleve>(entity =>
        {
            entity.ToTable("Eleves");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Matricule).HasMaxLength(30).IsRequired();
            entity.HasIndex(e => e.Matricule).IsUnique();

            entity.Property(e => e.Nom).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Prenom).HasMaxLength(100).IsRequired();
            entity.Property(e => e.DateNaissance).HasColumnType("date").IsRequired();
            entity.Property(e => e.Sexe).HasConversion<string>().HasMaxLength(10).IsRequired();
            entity.Property(e => e.EstActif).IsRequired();
        });

        // ===== PARENTS =====
        modelBuilder.Entity<Parent>(entity =>
        {
            entity.ToTable("Parents");
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Nom).HasMaxLength(100).IsRequired();
            entity.Property(p => p.Prenom).HasMaxLength(100).IsRequired();
            entity.Property(p => p.Adresse).HasMaxLength(250).IsRequired();
            entity.Property(p => p.Telephone).HasMaxLength(30).IsRequired();
            entity.Property(p => p.Telephone2).HasMaxLength(30);
            entity.Property(p => p.Email).HasMaxLength(150);
        });

        // ===== LIAISON ÉLÈVE - PARENT =====
        modelBuilder.Entity<EleveParent>(entity =>
        {
            entity.ToTable("EleveParents");
            // Clé primaire composée : un parent ne peut pas être rattaché deux fois au même élève
            entity.HasKey(ep => new { ep.EleveId, ep.ParentId });

            entity.Property(ep => ep.Lien).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(ep => ep.EstContactPrincipal).IsRequired();

            // Index unique filtré : garantit un seul contact principal par élève
            entity.HasIndex(ep => ep.EleveId)
                .IsUnique()
                .HasFilter("[EstContactPrincipal] = 1");

            entity.HasOne(ep => ep.Eleve)
                .WithMany(e => e.Parents)
                .HasForeignKey(ep => ep.EleveId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(ep => ep.Parent)
                .WithMany(p => p.Enfants)
                .HasForeignKey(ep => ep.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ===== INSCRIPTIONS =====
        modelBuilder.Entity<Inscription>(entity =>
        {
            entity.ToTable("Inscriptions");
            entity.HasKey(i => i.Id);

            entity.Property(i => i.DateInscription).HasColumnType("date").IsRequired();

            // Un élève ne peut avoir qu'une seule inscription par année scolaire
            entity.HasIndex(i => new { i.EleveId, i.AnneeScolaireId }).IsUnique();

            entity.HasOne(i => i.Eleve)
                .WithMany(e => e.Inscriptions)
                .HasForeignKey(i => i.EleveId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(i => i.Classe)
                .WithMany(c => c.Inscriptions)
                .HasForeignKey(i => i.ClasseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(i => i.AnneeScolaire)
                .WithMany(a => a.Inscriptions)
                .HasForeignKey(i => i.AnneeScolaireId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ===== HISTORIQUE DES CHANGEMENTS DE CLASSE =====
        modelBuilder.Entity<HistoriqueChangementClasse>(entity =>
        {
            entity.ToTable("HistoriqueChangementsClasse");
            entity.HasKey(h => h.Id);

            entity.Property(h => h.DateChangement).IsRequired();
            entity.Property(h => h.Motif).HasMaxLength(250);

            entity.HasOne(h => h.Inscription)
                .WithMany(i => i.ChangementsClasse)
                .HasForeignKey(h => h.InscriptionId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(h => h.AncienneClasse)
                .WithMany()
                .HasForeignKey(h => h.AncienneClasseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(h => h.NouvelleClasse)
                .WithMany()
                .HasForeignKey(h => h.NouvelleClasseId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
