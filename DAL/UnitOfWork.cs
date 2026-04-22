using DAL.IRepository;
using DAL.Repository;
using Core.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GestionStockDbContext _context;
        private IDbContextTransaction? _transaction;

        public IRepositoryAsync<Article> Articles { get; }
        public IRepositoryAsync<Categorie> Categories { get; }
        public IRepositoryAsync<Fournisseur> Fournisseurs { get; }
        public IRepositoryAsync<MouvementStock> MouvementsStock { get; }
        public IRepositoryAsync<StockAlerte> StockAlertes { get; }

        public UnitOfWork(GestionStockDbContext context)
        {
            _context = context;
            Articles = new RepositoryAsync<Article>(context);
            Categories = new RepositoryAsync<Categorie>(context);
            Fournisseurs = new RepositoryAsync<Fournisseur>(context);
            MouvementsStock = new RepositoryAsync<MouvementStock>(context);
            StockAlertes = new RepositoryAsync<StockAlerte>(context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
