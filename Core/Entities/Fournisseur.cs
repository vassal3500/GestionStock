using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    [Table("fournisseurs", Schema = "stock")]
    public class Fournisseur
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("nom")]
        [MaxLength(150)]
        public string Nom { get; set; } = string.Empty;

        [Column("contact")]
        [MaxLength(100)]
        public string? Contact { get; set; }

        [Column("email")]
        [MaxLength(100)]
        public string? Email { get; set; }

        [Column("telephone")]
        [MaxLength(20)]
        public string? Telephone { get; set; }

        [Column("adresse")]
        public string? Adresse { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<Article> Articles { get; set; } = new List<Article>();
    }
}
