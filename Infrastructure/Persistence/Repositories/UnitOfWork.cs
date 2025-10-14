namespace Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _dbContext;
        private ConcurrentDictionary<string, object> _repositories;

        public UnitOfWork(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
            _repositories = new();
        }
        public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        => (IGenericRepository<TEntity, TKey>)_repositories
            .GetOrAdd(typeof(TEntity).Name, (_) => new GenericRepository<TEntity, TKey>(_dbContext));
            //return new GenericRepository<TEntity, TKey>(_dbContext);
            // Dictioanry => Collection [Key, Value]
            // Key: NameOfEntity [Product]
            // Value: object of generic repository
            // Product: new GenericRepository<Product, int>()
            // Dictionary<string, object>
            //var key = typeof(TEntity).Name;// Product [string]
            //if (_repositories.ContainsKey(key))
            //    _repositories[key] = new GenericRepository<TEntity, TKey>(_dbContext);
            //return (IGenericRepository<TEntity, TKey>)_repositories[key];

        public async Task<int> SaveChangesAsync()
        => await _dbContext.SaveChangesAsync();
    }
}
