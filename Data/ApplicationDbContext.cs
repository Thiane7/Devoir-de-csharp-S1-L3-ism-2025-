using Microsoft.EntityFrameworkCore;
using Devoir_Csharp.Models.Entities;

namespace Devoir_Csharp.Data
{
    public class ApplicationDbContext : DbContext
    {
        // 1. Constructeur requis pour l'application ASP.NET Core
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        // 2. Constructeur requis pour les outils EF Core (Design-time)
        // L'outil EF Core utilisera ce constructeur et y injectera les options.
        public ApplicationDbContext()
        {
        }

        public DbSet<Approvisionnement> Approvisionnements { get; set; }
        public DbSet<ApprovisionnementArticle> LignesApprovisionnement { get; set; }
        public DbSet<Fournisseur> Fournisseurs { get; set; }
        public DbSet<Article> Articles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApprovisionnementArticle>()
                .HasOne(aa => aa.Approvisionnement)
                .WithMany(a => a.Lignes)
                .HasForeignKey(aa => aa.ApprovisionnementId)
                .OnDelete(DeleteBehavior.Cascade);
        }
        
        // 3. Configuration requise pour le constructeur sans arguments
        // Si vous utilisez le constructeur sans argument (pour les outils EF Core),
        // vous devez configurer la base de données manuellement ici.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=DevoirCsharpDB;Trusted_Connection=True;MultipleActiveResultSets=true");
            }
        }
    }
}