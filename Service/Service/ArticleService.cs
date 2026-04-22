using AutoMapper;
using Core.Entities;
using DAL;
using Microsoft.EntityFrameworkCore;
using Service.DTO;
using Service.IService;
using System.Linq.Expressions;

namespace Service.Service
{
    public class ArticleService : IArticleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ArticleService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ArticleDto?> GetByIdAsync(int id)
        {
            var article = await _unitOfWork.Articles.GetByIdAsync(id);
            if (article == null) return null;
            
            await LoadArticleRelations(article);
            return MapToDto(article);
        }

        public async Task<ArticleDto?> GetByCodeAsync(string code)
        {
            var article = await _unitOfWork.Articles.SingleOrDefaultAsync(a => a.Code == code);
            if (article == null) return null;
            
            await LoadArticleRelations(article);
            return MapToDto(article);
        }

        public async Task<IEnumerable<ArticleDto>> GetAllAsync()
        {
            var articles = await _unitOfWork.Articles.GetAllAsync();
            return articles.Select(MapToDto);
        }

        public async Task<(IEnumerable<ArticleDto> Items, int TotalCount)> GetPagedAsync(
            int pageNumber, 
            int pageSize, 
            string? searchTerm = null,
            int? categorieId = null,
            bool? enAlerte = null)
        {
            var predicate = (Expression<Func<Article, bool>>)(a => 
                (string.IsNullOrEmpty(searchTerm) || 
                 a.Nom.Contains(searchTerm) || 
                 a.Code.Contains(searchTerm)) &&
                (!categorieId.HasValue || a.CategorieId == categorieId) &&
                (!enAlerte.HasValue || (enAlerte.Value ? a.QuantiteStock <= a.StockMinimum : a.QuantiteStock > a.StockMinimum)));
            
            var items = await _unitOfWork.Articles.FindAsync(predicate);
            var filtered = items.AsQueryable()
                .OrderBy(a => a.Nom)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            var totalCount = items.Count();

            var dtos = filtered.Select(MapToDto);
            return (dtos, totalCount);
        }

        public async Task<ArticleDto> CreateAsync(ArticleCreateDto dto)
        {
            if (await CodeExistsAsync(dto.Code))
                throw new InvalidOperationException($"Un article avec le code '{dto.Code}' existe déjà.");

            var article = new Article
            {
                Code = dto.Code,
                Nom = dto.Nom,
                Description = dto.Description,
                PrixAchat = dto.PrixAchat,
                PrixVente = dto.PrixVente,
                QuantiteStock = dto.QuantiteStock,
                StockMinimum = dto.StockMinimum,
                StockMaximum = dto.StockMaximum,
                CategorieId = dto.CategorieId,
                FournisseurId = dto.FournisseurId,
                UniteMesure = dto.UniteMesure
            };

            await _unitOfWork.Articles.AddAsync(article);
            await _unitOfWork.SaveChangesAsync();

            // Créer mouvement de stock initial si quantité > 0
            if (dto.QuantiteStock > 0)
            {
                await CreerMouvementStockInitial(article);
            }

            // Vérifier alerte stock
            await VerifierEtCreerAlerteStock(article);

            await LoadArticleRelations(article);
            return MapToDto(article);
        }

        public async Task<ArticleDto> UpdateAsync(ArticleUpdateDto dto)
        {
            var article = await _unitOfWork.Articles.GetByIdAsync(dto.Id);
            if (article == null)
                throw new InvalidOperationException($"Article avec ID {dto.Id} non trouvé.");

            article.Nom = dto.Nom;
            article.Description = dto.Description;
            article.PrixAchat = dto.PrixAchat;
            article.PrixVente = dto.PrixVente;
            article.StockMinimum = dto.StockMinimum;
            article.StockMaximum = dto.StockMaximum;
            article.CategorieId = dto.CategorieId;
            article.FournisseurId = dto.FournisseurId;
            article.UniteMesure = dto.UniteMesure;
            article.EstActif = dto.EstActif;
            article.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Articles.Update(article);
            await _unitOfWork.SaveChangesAsync();

            await VerifierEtCreerAlerteStock(article);
            await LoadArticleRelations(article);
            return MapToDto(article);
        }

        public async Task DeleteAsync(int id)
        {
            var article = await _unitOfWork.Articles.GetByIdAsync(id);
            if (article == null)
                throw new InvalidOperationException($"Article avec ID {id} non trouvé.");

            // Soft delete - marquer comme inactif
            article.EstActif = false;
            article.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.Articles.Update(article);
            
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> CodeExistsAsync(string code)
        {
            return await _unitOfWork.Articles.ExistsAsync(a => a.Code == code);
        }

        public async Task<IEnumerable<ArticleDto>> GetArticlesEnAlerteAsync()
        {
            var articles = await _unitOfWork.Articles.FindAsync(
                a => a.QuantiteStock <= a.StockMinimum && a.EstActif);
            return articles.Select(MapToDto);
        }

        public async Task<IEnumerable<ArticleDto>> GetArticlesEnRuptureAsync()
        {
            var articles = await _unitOfWork.Articles.FindAsync(
                a => a.QuantiteStock == 0 && a.EstActif);
            return articles.Select(MapToDto);
        }

        public async Task<StockStatisticsDto> GetStatisticsAsync()
        {
            var articles = await _unitOfWork.Articles.GetAllAsync();
            var articlesList = articles.ToList();

            return new StockStatisticsDto
            {
                TotalArticles = articlesList.Count,
                ArticlesActifs = articlesList.Count(a => a.EstActif),
                ArticlesEnAlerte = articlesList.Count(a => a.EstEnAlerteStock()),
                ArticlesEnRupture = articlesList.Count(a => a.EstEnRupture()),
                ValeurTotaleStock = articlesList.Sum(a => a.GetValeurStock())
            };
        }

        // Méthodes privées helper
        private async Task LoadArticleRelations(Article article)
        {
            if (article.CategorieId.HasValue && article.Categorie == null)
            {
                article.Categorie = await _unitOfWork.Categories.GetByIdAsync(article.CategorieId.Value);
            }
            if (article.FournisseurId.HasValue && article.Fournisseur == null)
            {
                article.Fournisseur = await _unitOfWork.Fournisseurs.GetByIdAsync(article.FournisseurId.Value);
            }
        }

        private ArticleDto MapToDto(Article article)
        {
            return new ArticleDto
            {
                Id = article.Id,
                Code = article.Code,
                Nom = article.Nom,
                Description = article.Description,
                PrixAchat = article.PrixAchat,
                PrixVente = article.PrixVente,
                QuantiteStock = article.QuantiteStock,
                StockMinimum = article.StockMinimum,
                StockMaximum = article.StockMaximum,
                UniteMesure = article.UniteMesure,
                EstActif = article.EstActif,
                EstEnAlerte = article.EstEnAlerteStock(),
                EstEnRupture = article.EstEnRupture(),
                ValeurStock = article.GetValeurStock(),
                Marge = article.GetMarge(),
                CategorieId = article.CategorieId,
                CategorieNom = article.Categorie?.Nom,
                FournisseurId = article.FournisseurId,
                FournisseurNom = article.Fournisseur?.Nom,
                CreatedAt = article.CreatedAt,
                UpdatedAt = article.UpdatedAt
            };
        }

        private async Task CreerMouvementStockInitial(Article article)
        {
            var mouvement = new MouvementStock
            {
                ArticleId = article.Id,
                TypeMouvement = TypeMouvementStock.ENTREE.ToString(),
                Quantite = article.QuantiteStock,
                QuantiteAvant = 0,
                QuantiteApres = article.QuantiteStock,
                Motif = "Stock initial",
                DateMouvement = DateTime.UtcNow
            };

            await _unitOfWork.MouvementsStock.AddAsync(mouvement);
            await _unitOfWork.SaveChangesAsync();
        }

        private async Task VerifierEtCreerAlerteStock(Article article)
        {
            if (article.EstEnAlerteStock())
            {
                var typeAlerte = article.EstEnRupture() 
                    ? TypeAlerteStock.RUPTURE.ToString() 
                    : TypeAlerteStock.STOCK_MIN.ToString();
                
                var message = article.EstEnRupture()
                    ? $"RUPTURE DE STOCK: {article.Nom} (Code: {article.Code})"
                    : $"Stock minimum atteint: {article.Nom} - Quantité: {article.QuantiteStock} (Min: {article.StockMinimum})";

                var alerte = new StockAlerte
                {
                    ArticleId = article.Id,
                    TypeAlerte = typeAlerte,
                    Message = message,
                    EstLue = false,
                    DateAlerte = DateTime.UtcNow
                };

                await _unitOfWork.StockAlertes.AddAsync(alerte);
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
