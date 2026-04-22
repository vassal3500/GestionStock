using Service.DTO;

namespace Service.IService
{
    public interface IMouvementStockService
    {
        Task<MouvementStockDto?> GetByIdAsync(int id);
        Task<IEnumerable<MouvementStockDto>> GetAllAsync();
        Task<IEnumerable<MouvementStockDto>> GetByArticleAsync(int articleId);
        Task<IEnumerable<MouvementStockDto>> GetByDateRangeAsync(DateTime debut, DateTime fin);
        Task<MouvementStockDto> CreateAsync(MouvementStockCreateDto dto);
        Task<IEnumerable<StockAlerteDto>> GetAlertesAsync(bool? nonLuesOnly = null);
        Task MarquerAlerteCommeLueAsync(int alerteId);
        Task<StockMovementSummaryDto> GetMovementSummaryAsync(DateTime debut, DateTime fin);
    }
}
