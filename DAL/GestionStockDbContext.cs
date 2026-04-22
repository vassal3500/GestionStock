using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class GestionStockDbContext : DbContext
    {
        public GestionStockDbContext(DbContextOptions<GestionStockDbContext> options) 
            : base(options)
        {
        }

        // DbSets
        public DbSet<Article> Articles { get; set; }
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Fournisseur> Fournisseurs { get; set; }
        public DbSet<MouvementStock> MouvementsStock { get; set; }
        public DbSet<StockAlerte> StockAlertes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration Article
            modelBuilder.Entity<Article>(entity =>
            {
                entity.HasIndex(e => e.Code).IsUnique();
                entity.HasIndex(e => e.Nom);
                entity.HasIndex(e => e.CategorieId);
                entity.HasIndex(e => e.FournisseurId);
                
                entity.Property(e => e.PrixAchat).HasPrecision(18, 2);
                entity.Property(e => e.PrixVente).HasPrecision(18, 2);
                
                entity.HasOne(e => e.Categorie)
                      .WithMany(c => c.Articles)
                      .HasForeignKey(e => e.CategorieId)
                      .OnDelete(DeleteBehavior.SetNull);
                      
                entity.HasOne(e => e.Fournisseur)
                      .WithMany(f => f.Articles)
                      .HasForeignKey(e => e.FournisseurId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Configuration Categorie
            modelBuilder.Entity<Categorie>(entity =>
            {
                entity.HasIndex(e => e.Nom).IsUnique();
            });

            // Configuration MouvementStock
            modelBuilder.Entity<MouvementStock>(entity =>
            {
                entity.HasIndex(e => e.ArticleId);
                entity.HasIndex(e => e.DateMouvement);
                entity.HasIndex(e => e.TypeMouvement);
                
                entity.HasOne(e => e.Article)
                      .WithMany(a => a.MouvementsStock)
                      .HasForeignKey(e => e.ArticleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuration StockAlerte
            modelBuilder.Entity<StockAlerte>(entity =>
            {
                entity.HasIndex(e => e.ArticleId);
                entity.HasIndex(e => e.EstLue);
                
                entity.HasOne(e => e.Article)
                      .WithMany(a => a.Alertes)
                      .HasForeignKey(e => e.ArticleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuration Fournisseur
            modelBuilder.Entity<Fournisseur>(entity =>
            {
                entity.HasIndex(e => e.Nom);
            });
        }
    }
}
