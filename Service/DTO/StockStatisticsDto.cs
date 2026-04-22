namespace Service.DTO
{
    public class StockStatisticsDto
    {
        public int TotalArticles { get; set; }
        public int ArticlesActifs { get; set; }
        public int ArticlesEnAlerte { get; set; }
        public int ArticlesEnRupture { get; set; }
        public decimal ValeurTotaleStock { get; set; }
    }

    public class StockMovementSummaryDto
    {
        public int TotalEntrees { get; set; }
        public int TotalSorties { get; set; }
        public int TotalAjustements { get; set; }
        public decimal ValeurEntrees { get; set; }
        public decimal ValeurSorties { get; set; }
    }
}
