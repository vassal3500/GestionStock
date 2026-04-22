namespace Service.DTO
{
    public class MouvementStockDto
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public string ArticleCode { get; set; } = string.Empty;
        public string ArticleNom { get; set; } = string.Empty;
        public string TypeMouvement { get; set; } = string.Empty;
        public int Quantite { get; set; }
        public int QuantiteAvant { get; set; }
        public int QuantiteApres { get; set; }
        public string? Motif { get; set; }
        public string? ReferenceDocument { get; set; }
        public int? UtilisateurId { get; set; }
        public DateTime DateMouvement { get; set; }
    }

    public class MouvementStockCreateDto
    {
        public int ArticleId { get; set; }
        public string TypeMouvement { get; set; } = string.Empty; // ENTREE, SORTIE, AJUSTEMENT
        public int Quantite { get; set; }
        public string? Motif { get; set; }
        public string? ReferenceDocument { get; set; }
        public int? UtilisateurId { get; set; }
    }

    public class StockAlerteDto
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public string ArticleCode { get; set; } = string.Empty;
        public string ArticleNom { get; set; } = string.Empty;
        public string TypeAlerte { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool EstLue { get; set; }
        public DateTime DateAlerte { get; set; }
    }
}
