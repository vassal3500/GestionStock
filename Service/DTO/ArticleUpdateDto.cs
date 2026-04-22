using System.ComponentModel.DataAnnotations;

namespace Service.DTO
{
    public class ArticleUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(200)]
        public string Nom { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal PrixAchat { get; set; }

        [Range(0, double.MaxValue)]
        public decimal PrixVente { get; set; }

        [Range(0, int.MaxValue)]
        public int StockMinimum { get; set; }

        [Range(0, int.MaxValue)]
        public int? StockMaximum { get; set; }

        public int? CategorieId { get; set; }
        public int? FournisseurId { get; set; }

        [StringLength(20)]
        public string UniteMesure { get; set; } = "unité";

        public bool EstActif { get; set; } = true;
    }
}
