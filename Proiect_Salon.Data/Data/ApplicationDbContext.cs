using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data.Models;

namespace Proiect_Salon.Data.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Angajat> Angajati => Set<Angajat>();
        public DbSet<Client> Clienti => Set<Client>();
        public DbSet<Programare> Programari => Set<Programare>();
        public DbSet<Review> Reviewuri => Set<Review>();
        public DbSet<Serviciu> Servicii => Set<Serviciu>();
        public DbSet<Categorie> Categorii => Set<Categorie>();
        public DbSet<ServiciuCategorie> ServiciuCategorii => Set<ServiciuCategorie>();
        public DbSet<DisponibilitateAngajat> DisponibilitatiAngajati => Set<DisponibilitateAngajat>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ServiciuCategorie>()
                .HasKey(sc => new { sc.ServiciuId, sc.CategorieId });

            modelBuilder.Entity<ServiciuCategorie>()
                .HasOne(sc => sc.Serviciu)
                .WithMany(s => s.ServiciuCategorii)
                .HasForeignKey(sc => sc.ServiciuId);

            modelBuilder.Entity<ServiciuCategorie>()
                .HasOne(sc => sc.Categorie)
                .WithMany(c => c.ServiciuCategorii)
                .HasForeignKey(sc => sc.CategorieId);

            modelBuilder.Entity<Programare>()
                .HasOne(p => p.Review)
                .WithOne(r => r.Programare)
                .HasForeignKey<Review>(r => r.ProgramareId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DisponibilitateAngajat>()
                .HasOne(d => d.Angajat)
                .WithMany(a => a.Disponibilitati)
                .HasForeignKey(d => d.AngajatId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Programare>()
                .HasOne(p => p.DisponibilitateAngajat)
                .WithMany()
                .HasForeignKey(p => p.DisponibilitateAngajatId)
                   .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Serviciu>()
                .Property(s => s.Pret)
                .HasColumnType("decimal(18,2)");


            
            modelBuilder.Entity<Programare>()
                .HasOne(p => p.Angajat)
                .WithMany()
                .HasForeignKey(p => p.AngajatId)
                .OnDelete(DeleteBehavior.NoAction);

            
            modelBuilder.Entity<Programare>()
                .HasOne(p => p.Client)
                .WithMany()
                .HasForeignKey(p => p.ClientId)
                .OnDelete(DeleteBehavior.NoAction);

           
            modelBuilder.Entity<Programare>()
                .HasOne(p => p.Serviciu)
                .WithMany()
                .HasForeignKey(p => p.ServiciuId)
                .OnDelete(DeleteBehavior.NoAction);

            


        }
    }
}
