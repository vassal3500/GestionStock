namespace Service.DTO
{
    public class ArticleDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal PrixAchat { get; set; }
        public decimal PrixVente { get; set; }
        public int QuantiteStock { get; set; }
        public int StockMinimum { get; set; }
        public int? StockMaximum { get; set; }
        public string UniteMesure { get; set; } = "unité";
        public bool EstActif { get; set; }
        public bool EstEnAlerte { get; set; }
        public bool EstEnRupture { get; set; }
        public decimal ValeurStock { get; set; }
        public decimal Marge { get; set; }
        
        // Relations
        public int? CategorieId { get; set; }
        public string? CategorieNom { get; set; }
        public int? FournisseurId { get; set; }
        public string? FournisseurNom { get; set; }
        
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
