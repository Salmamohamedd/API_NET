using Domain.Entities;

namespace Domain.Contracts
{
    public interface IUnitOfWork
    {
        // Complete, saveChangeAsync
        Task<int> SaveChangesAsync();
        // Method to return object from generic repository [Entity]
        // new GenericRepository<Product, int>
        // new GenericRepository<Order, Guid>
        // new GenericRepository<User, string>
        IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>;
    }
}
