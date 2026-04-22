using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    [Table("articles", Schema = "stock")]
    public class Article
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("code")]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [Column("nom")]
        [MaxLength(200)]
        public string Nom { get; set; } = string.Empty;

        [Column("description")]
        public string? Description { get; set; }

        [Column("prix_achat")]
        [Range(0, double.MaxValue)]
        public decimal PrixAchat { get; set; } = 0;

        [Column("prix_vente")]
        [Range(0, double.MaxValue)]
        public decimal PrixVente { get; set; } = 0;

        [Column("quantite_stock")]
        [Range(0, int.MaxValue)]
        public int QuantiteStock { get; set; } = 0;

        [Column("stock_minimum")]
        [Range(0, int.MaxValue)]
        public int StockMinimum { get; set; } = 10;

        [Column("stock_maximum")]
        [Range(0, int.MaxValue)]
        public int? StockMaximum { get; set; }

        [Column("categorie_id")]
        public int? CategorieId { get; set; }

        [Column("fournisseur_id")]
        public int? FournisseurId { get; set; }

        [Column("unite_mesure")]
        [MaxLength(20)]
        public string UniteMesure { get; set; } = "unité";

        [Column("est_actif")]
        public bool EstActif { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey("CategorieId")]
        public Categorie? Categorie { get; set; }

        [ForeignKey("FournisseurId")]
        public Fournisseur? Fournisseur { get; set; }

        public ICollection<MouvementStock> MouvementsStock { get; set; } = new List<MouvementStock>();
        public ICollection<StockAlerte> Alertes { get; set; } = new List<StockAlerte>();

        // Méthodes métier
        public bool EstEnAlerteStock() => QuantiteStock <= StockMinimum;
        
        public bool EstEnRupture() => QuantiteStock == 0;
        
        public decimal GetMarge() => PrixVente - PrixAchat;
        
        public decimal GetValeurStock() => QuantiteStock * PrixAchat;
    }
}
