using System.ComponentModel.DataAnnotations;

namespace Service.DTO
{
    public class ArticleCreateDto
    {
        [Required(ErrorMessage = "Le code est obligatoire")]
        [StringLength(50, ErrorMessage = "Le code ne doit pas dépasser 50 caractères")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(200, ErrorMessage = "Le nom ne doit pas dépasser 200 caractères")]
        public string Nom { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Le prix d'achat doit être positif")]
        public decimal PrixAchat { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessage = "Le prix de vente doit être positif")]
        public decimal PrixVente { get; set; } = 0;

        [Range(0, int.MaxValue, ErrorMessage = "La quantité doit être positive")]
        public int QuantiteStock { get; set; } = 0;

        [Range(0, int.MaxValue, ErrorMessage = "Le stock minimum doit être positif")]
        public int StockMinimum { get; set; } = 10;

        [Range(0, int.MaxValue, ErrorMessage = "Le stock maximum doit être positif")]
        public int? StockMaximum { get; set; }

        public int? CategorieId { get; set; }
        public int? FournisseurId { get; set; }

        [StringLength(20)]
        public string UniteMesure { get; set; } = "unité";
    }
}
