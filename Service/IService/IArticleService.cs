using Service.DTO;

namespace Service.IService
{
    public interface IArticleService
    {
        Task<ArticleDto?> GetByIdAsync(int id);
        Task<ArticleDto?> GetByCodeAsync(string code);
        Task<IEnumerable<ArticleDto>> GetAllAsync();
        Task<(IEnumerable<ArticleDto> Items, int TotalCount)> GetPagedAsync(
            int pageNumber, 
            int pageSize, 
            string? searchTerm = null,
            int? categorieId = null,
            bool? enAlerte = null);
        Task<ArticleDto> CreateAsync(ArticleCreateDto dto);
        Task<ArticleDto> UpdateAsync(ArticleUpdateDto dto);
        Task DeleteAsync(int id);
        Task<bool> CodeExistsAsync(string code);
        Task<IEnumerable<ArticleDto>> GetArticlesEnAlerteAsync();
        Task<IEnumerable<ArticleDto>> GetArticlesEnRuptureAsync();
        Task<StockStatisticsDto> GetStatisticsAsync();
    }
}
