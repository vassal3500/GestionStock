using Service.DTO;

namespace Service.IService
{
    public interface ICategorieService
    {
        Task<CategorieDto?> GetByIdAsync(int id);
        Task<CategorieDto?> GetByNomAsync(string nom);
        Task<IEnumerable<CategorieDto>> GetAllAsync();
        Task<CategorieDto> CreateAsync(CategorieCreateDto dto);
        Task<CategorieDto> UpdateAsync(CategorieUpdateDto dto);
        Task DeleteAsync(int id);
        Task<bool> NomExistsAsync(string nom);
    }
}
