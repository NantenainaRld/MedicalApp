using Microsoft.EntityFrameworkCore;
using MedicalApp.API.Models;

namespace MedicalApp.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Medecin> Medecins { get; set; }
        public DbSet<DossierMedical> DossiersMedicaux { get; set; }
        public DbSet<RendezVous> RendezVous { get; set; }
        public DbSet<Hospitalisation> Hospitalisations { get; set; }
        public DbSet<Ordonnance> Ordonnances { get; set; }
        public DbSet<User> Users { get; set; } // Nouveau

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Patient>()
                .HasIndex(p => new { p.Nom, p.Prenom })
                .HasDatabaseName("IX_Patients_NomPrenom");

            modelBuilder.Entity<Medecin>()
                .HasIndex(m => new { m.Nom, m.Prenom })
                .HasDatabaseName("IX_Medecins_NomPrenom");

            modelBuilder.Entity<RendezVous>()
                .HasIndex(r => new { r.PatientId, r.DateHeure })
                .HasDatabaseName("IX_RendezVous_PatientDate");

            modelBuilder.Entity<RendezVous>()
                .HasIndex(r => new { r.MedecinId, r.DateHeure })
                .HasDatabaseName("IX_RendezVous_MedecinDate");

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique()
                .HasDatabaseName("IX_Users_Email");

            modelBuilder.Entity<RendezVous>()
                .ToTable(t => t.HasCheckConstraint("CK_RendezVous_Date", "DateHeure > CURRENT_TIMESTAMP"));

            modelBuilder.Entity<RendezVous>()
                .ToTable(t => t.HasCheckConstraint("CK_RendezVous_Statut", 
                    "Statut IN ('Planifié', 'Confirmé', 'Annulé', 'Terminé')"));

            modelBuilder.Entity<Ordonnance>()
                .ToTable(t => t.HasCheckConstraint("CK_Ordonnance_Expiration", 
                    "DateExpiration > DateCreation"));
        }
    }
}
