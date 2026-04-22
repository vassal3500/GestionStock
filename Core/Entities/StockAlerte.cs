using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    [Table("alertes_stock", Schema = "stock")]
    public class StockAlerte
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("article_id")]
        public int ArticleId { get; set; }

        [Required]
        [Column("type_alerte")]
        [MaxLength(20)]
        public string TypeAlerte { get; set; } = string.Empty;

        [Required]
        [Column("message")]
        public string Message { get; set; } = string.Empty;

        [Column("est_lue")]
        public bool EstLue { get; set; } = false;

        [Column("date_alerte")]
        public DateTime DateAlerte { get; set; } = DateTime.UtcNow;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey("ArticleId")]
        public Article Article { get; set; } = null!;
    }
}
