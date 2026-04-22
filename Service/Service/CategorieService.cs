using AutoMapper;
using Core.Entities;
using DAL;
using Service.DTO;
using Service.IService;

namespace Service.Service
{
    public class CategorieService : ICategorieService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategorieService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CategorieDto?> GetByIdAsync(int id)
        {
            var categorie = await _unitOfWork.Categories.GetByIdAsync(id);
            if (categorie == null) return null;

            return MapToDto(categorie);
        }

        public async Task<CategorieDto?> GetByNomAsync(string nom)
        {
            var categorie = await _unitOfWork.Categories.SingleOrDefaultAsync(c => c.Nom == nom);
            if (categorie == null) return null;

            return MapToDto(categorie);
        }

        public async Task<IEnumerable<CategorieDto>> GetAllAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            return categories.Select(MapToDto);
        }

        public async Task<CategorieDto> CreateAsync(CategorieCreateDto dto)
        {
            if (await NomExistsAsync(dto.Nom))
                throw new InvalidOperationException($"Une catégorie avec le nom '{dto.Nom}' existe déjà.");

            var categorie = new Categorie
            {
                Nom = dto.Nom,
                Description = dto.Description
            };

            await _unitOfWork.Categories.AddAsync(categorie);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(categorie);
        }

        public async Task<CategorieDto> UpdateAsync(CategorieUpdateDto dto)
        {
            var categorie = await _unitOfWork.Categories.GetByIdAsync(dto.Id);
            if (categorie == null)
                throw new InvalidOperationException($"Catégorie avec ID {dto.Id} non trouvée.");

            // Vérifier si le nouveau nom n'est pas déjà utilisé par une autre catégorie
            if (categorie.Nom != dto.Nom && await NomExistsAsync(dto.Nom))
                throw new InvalidOperationException($"Une catégorie avec le nom '{dto.Nom}' existe déjà.");

            categorie.Nom = dto.Nom;
            categorie.Description = dto.Description;
            categorie.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Categories.Update(categorie);
            await _unitOfWork.SaveChangesAsync();

            return MapToDto(categorie);
        }

        public async Task DeleteAsync(int id)
        {
            var categorie = await _unitOfWork.Categories.GetByIdAsync(id);
            if (categorie == null)
                throw new InvalidOperationException($"Catégorie avec ID {id} non trouvée.");

            // Vérifier s'il y a des articles associés
            var articlesAssocies = await _unitOfWork.Articles.FindAsync(a => a.CategorieId == id);
            if (articlesAssocies.Any())
                throw new InvalidOperationException("Impossible de supprimer cette catégorie car elle contient des articles.");

            _unitOfWork.Categories.Remove(categorie);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> NomExistsAsync(string nom)
        {
            return await _unitOfWork.Categories.ExistsAsync(c => c.Nom == nom);
        }

        private CategorieDto MapToDto(Categorie categorie)
        {
            return new CategorieDto
            {
                Id = categorie.Id,
                Nom = categorie.Nom,
                Description = categorie.Description,
                NombreArticles = categorie.Articles?.Count ?? 0,
                CreatedAt = categorie.CreatedAt
            };
        }
    }
}
