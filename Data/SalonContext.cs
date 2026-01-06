using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Models;

namespace Proiect_Salon.Data
{
    public class SalonContext : DbContext
    {
        public SalonContext(DbContextOptions<SalonContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clienti => Set<Client>();
        public DbSet<Angajat> Angajati => Set<Angajat>();
        public DbSet<Serviciu> Servicii => Set<Serviciu>();
        public DbSet<Categorie> Categorii => Set<Categorie>();
        public DbSet<ServiciuCategorie> ServiciuCategorii => Set<ServiciuCategorie>();
        public DbSet<Programare> Programari => Set<Programare>();
        public DbSet<Review> Reviewuri => Set<Review>();
        public DbSet<DisponibilitateAngajat> DisponibilitatiAngajati => Set<DisponibilitateAngajat>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // AUTO-ID (IDENTITY) - explicit
            // =========================
            modelBuilder.Entity<Client>()
                .Property(e => e.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Angajat>()
                .Property(e => e.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Serviciu>()
                .Property(e => e.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Categorie>()
                .Property(e => e.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Programare>()
                .Property(e => e.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Review>()
                .Property(e => e.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<DisponibilitateAngajat>()
                .Property(e => e.Id)
                .ValueGeneratedOnAdd();

            // =========================
            // ServiciuCategorie (many-to-many) - cheie compusă
            // =========================
            modelBuilder.Entity<ServiciuCategorie>()
                .HasKey(sc => new { sc.ServiciuId, sc.CategorieId });

            modelBuilder.Entity<ServiciuCategorie>()
                .HasOne(sc => sc.Serviciu)
                .WithMany(s => s.ServiciuCategorii)
                .HasForeignKey(sc => sc.ServiciuId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ServiciuCategorie>()
                .HasOne(sc => sc.Categorie)
                .WithMany(c => c.ServiciuCategorii)
                .HasForeignKey(sc => sc.CategorieId)
                .OnDelete(DeleteBehavior.Cascade);

            // =========================
            // Programare <-> Review (one-to-one)
            // =========================
            modelBuilder.Entity<Programare>()
                .HasOne(p => p.Review)
                .WithOne(r => r.Programare)
                .HasForeignKey<Review>(r => r.ProgramareId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
    .HasIndex(r => r.ProgramareId)
    .IsUnique();

            // =========================
            // Precizie Pret
            // =========================
            modelBuilder.Entity<Serviciu>()
                .Property(s => s.Pret)
                .HasPrecision(10, 2);

            // =========================
            // Programare -> DisponibilitateAngajat
            // =========================
            modelBuilder.Entity<Programare>()
                .HasOne(p => p.DisponibilitateAngajat)
                .WithMany()
                .HasForeignKey(p => p.DisponibilitateAngajatId)
                .OnDelete(DeleteBehavior.NoAction);

            // =========================
            // Serviciu -> Angajat (OBLIGATORIU - varianta A)
            // =========================
            modelBuilder.Entity<Serviciu>()
                .HasOne(s => s.Angajat)
                .WithMany()
                .HasForeignKey(s => s.AngajatId)
                .IsRequired() // <-- IMPORTANT: nu mai e optional
                .OnDelete(DeleteBehavior.Restrict);


            //telefon unic client
            modelBuilder.Entity<Client>()
    .HasIndex(c => c.Telefon)
    .IsUnique();

        }
    }
}
