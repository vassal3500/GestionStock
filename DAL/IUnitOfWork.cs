using DAL.IRepository;
using Core.Entities;

namespace DAL
{
    public interface IUnitOfWork : IDisposable
    {
        IRepositoryAsync<Article> Articles { get; }
        IRepositoryAsync<Categorie> Categories { get; }
        IRepositoryAsync<Fournisseur> Fournisseurs { get; }
        IRepositoryAsync<MouvementStock> MouvementsStock { get; }
        IRepositoryAsync<StockAlerte> StockAlertes { get; }
        
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
