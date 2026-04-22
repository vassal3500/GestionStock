using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    [Table("mouvements_stock", Schema = "stock")]
    public class MouvementStock
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("article_id")]
        public int ArticleId { get; set; }

        [Required]
        [Column("type_mouvement")]
        [MaxLength(20)]
        public string TypeMouvement { get; set; } = string.Empty;

        [Required]
        [Column("quantite")]
        [Range(0, int.MaxValue)]
        public int Quantite { get; set; }

        [Required]
        [Column("quantite_avant")]
        public int QuantiteAvant { get; set; }

        [Required]
        [Column("quantite_apres")]
        public int QuantiteApres { get; set; }

        [Column("motif")]
        public string? Motif { get; set; }

        [Column("reference_document")]
        [MaxLength(100)]
        public string? ReferenceDocument { get; set; }

        [Column("utilisateur_id")]
        public int? UtilisateurId { get; set; }

        [Column("date_mouvement")]
        public DateTime DateMouvement { get; set; } = DateTime.UtcNow;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey("ArticleId")]
        public Article Article { get; set; } = null!;
    }
}
