using AutoMapper;
using Core.Entities;
using DAL;
using Service.DTO;
using Service.IService;

namespace Service.Service
{
    public class MouvementStockService : IMouvementStockService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MouvementStockService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<MouvementStockDto?> GetByIdAsync(int id)
        {
            var mouvement = await _unitOfWork.MouvementsStock.GetByIdAsync(id);
            if (mouvement == null) return null;

            await LoadMouvementRelations(mouvement);
            return MapToDto(mouvement);
        }

        public async Task<IEnumerable<MouvementStockDto>> GetAllAsync()
        {
            var mouvements = await _unitOfWork.MouvementsStock.GetAllAsync();
            return mouvements.Select(MapToDto);
        }

        public async Task<IEnumerable<MouvementStockDto>> GetByArticleAsync(int articleId)
        {
            var mouvements = await _unitOfWork.MouvementsStock.FindAsync(
                m => m.ArticleId == articleId);
            
            foreach (var m in mouvements)
            {
                await LoadMouvementRelations(m);
            }
            
            return mouvements.Select(MapToDto);
        }

        public async Task<IEnumerable<MouvementStockDto>> GetByDateRangeAsync(DateTime debut, DateTime fin)
        {
            var mouvements = await _unitOfWork.MouvementsStock.FindAsync(
                m => m.DateMouvement >= debut && m.DateMouvement <= fin);
            
            foreach (var m in mouvements)
            {
                await LoadMouvementRelations(m);
            }
            
            return mouvements.Select(MapToDto);
        }

        public async Task<MouvementStockDto> CreateAsync(MouvementStockCreateDto dto)
        {
            // Vérifier que l'article existe
            var article = await _unitOfWork.Articles.GetByIdAsync(dto.ArticleId);
            if (article == null)
                throw new InvalidOperationException($"Article avec ID {dto.ArticleId} non trouvé.");

            // Valider le type de mouvement
            if (!Enum.TryParse<TypeMouvementStock>(dto.TypeMouvement, out var typeMouvement))
                throw new InvalidOperationException($"Type de mouvement invalide: {dto.TypeMouvement}");

            var quantiteAvant = article.QuantiteStock;
            var quantiteApres = quantiteAvant;

            // Calculer la nouvelle quantité
            switch (typeMouvement)
            {
                case TypeMouvementStock.ENTREE:
                    quantiteApres = quantiteAvant + dto.Quantite;
                    break;
                case TypeMouvementStock.SORTIE:
                    if (quantiteAvant < dto.Quantite)
                        throw new InvalidOperationException("Stock insuffisant pour cette sortie.");
                    quantiteApres = quantiteAvant - dto.Quantite;
                    break;
                case TypeMouvementStock.AJUSTEMENT:
                    quantiteApres = dto.Quantite; // La quantité représente la nouvelle valeur
                    break;
            }

            // Transaction pour garantir la cohérence
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Créer le mouvement
                var mouvement = new MouvementStock
                {
                    ArticleId = dto.ArticleId,
                    TypeMouvement = dto.TypeMouvement,
                    Quantite = dto.Quantite,
                    QuantiteAvant = quantiteAvant,
                    QuantiteApres = quantiteApres,
                    Motif = dto.Motif,
                    ReferenceDocument = dto.ReferenceDocument,
                    UtilisateurId = dto.UtilisateurId,
                    DateMouvement = DateTime.UtcNow
                };

                await _unitOfWork.MouvementsStock.AddAsync(mouvement);

                // Mettre à jour le stock de l'article
                article.QuantiteStock = quantiteApres;
                article.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.Articles.Update(article);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                // Vérifier si alerte nécessaire
                await VerifierEtCreerAlerteStock(article);

                await LoadMouvementRelations(mouvement);
                return MapToDto(mouvement);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<IEnumerable<StockAlerteDto>> GetAlertesAsync(bool? nonLuesOnly = null)
        {
            IEnumerable<StockAlerte> alertes;
            
            if (nonLuesOnly == true)
            {
                alertes = await _unitOfWork.StockAlertes.FindAsync(a => !a.EstLue);
            }
            else
            {
                alertes = await _unitOfWork.StockAlertes.GetAllAsync();
            }

            foreach (var alerte in alertes)
            {
                await LoadAlerteRelations(alerte);
            }

            return alertes.Select(MapToAlerteDto);
        }

        public async Task MarquerAlerteCommeLueAsync(int alerteId)
        {
            var alerte = await _unitOfWork.StockAlertes.GetByIdAsync(alerteId);
            if (alerte == null)
                throw new InvalidOperationException($"Alerte avec ID {alerteId} non trouvée.");

            alerte.EstLue = true;
            _unitOfWork.StockAlertes.Update(alerte);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<StockMovementSummaryDto> GetMovementSummaryAsync(DateTime debut, DateTime fin)
        {
            var mouvements = await _unitOfWork.MouvementsStock.FindAsync(
                m => m.DateMouvement >= debut && m.DateMouvement <= fin);

            var mouvementsList = mouvements.ToList();

            var entrees = mouvementsList.Where(m => m.TypeMouvement == TypeMouvementStock.ENTREE.ToString());
            var sorties = mouvementsList.Where(m => m.TypeMouvement == TypeMouvementStock.SORTIE.ToString());
            var ajustements = mouvementsList.Where(m => m.TypeMouvement == TypeMouvementStock.AJUSTEMENT.ToString());

            return new StockMovementSummaryDto
            {
                TotalEntrees = entrees.Count(),
                TotalSorties = sorties.Count(),
                TotalAjustements = ajustements.Count(),
                ValeurEntrees = entrees.Sum(e => e.Quantite),
                ValeurSorties = sorties.Sum(s => s.Quantite)
            };
        }

        // Méthodes privées
        private async Task LoadMouvementRelations(MouvementStock mouvement)
        {
            if (mouvement.Article == null)
            {
                mouvement.Article = await _unitOfWork.Articles.GetByIdAsync(mouvement.ArticleId);
            }
        }

        private async Task LoadAlerteRelations(StockAlerte alerte)
        {
            if (alerte.Article == null)
            {
                alerte.Article = await _unitOfWork.Articles.GetByIdAsync(alerte.ArticleId);
            }
        }

        private MouvementStockDto MapToDto(MouvementStock mouvement)
        {
            return new MouvementStockDto
            {
                Id = mouvement.Id,
                ArticleId = mouvement.ArticleId,
                ArticleCode = mouvement.Article?.Code ?? string.Empty,
                ArticleNom = mouvement.Article?.Nom ?? string.Empty,
                TypeMouvement = mouvement.TypeMouvement,
                Quantite = mouvement.Quantite,
                QuantiteAvant = mouvement.QuantiteAvant,
                QuantiteApres = mouvement.QuantiteApres,
                Motif = mouvement.Motif,
                ReferenceDocument = mouvement.ReferenceDocument,
                UtilisateurId = mouvement.UtilisateurId,
                DateMouvement = mouvement.DateMouvement
            };
        }

        private StockAlerteDto MapToAlerteDto(StockAlerte alerte)
        {
            return new StockAlerteDto
            {
                Id = alerte.Id,
                ArticleId = alerte.ArticleId,
                ArticleCode = alerte.Article?.Code ?? string.Empty,
                ArticleNom = alerte.Article?.Nom ?? string.Empty,
                TypeAlerte = alerte.TypeAlerte,
                Message = alerte.Message,
                EstLue = alerte.EstLue,
                DateAlerte = alerte.DateAlerte
            };
        }

        private async Task VerifierEtCreerAlerteStock(Article article)
        {
            if (article.QuantiteStock <= article.StockMinimum)
            {
                var typeAlerte = article.QuantiteStock == 0 
                    ? TypeAlerteStock.RUPTURE.ToString() 
                    : TypeAlerteStock.STOCK_MIN.ToString();
                
                var message = article.QuantiteStock == 0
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
