namespace Domain.Contracts
{
    public interface ISpecifications<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        // Signature for property [Expression ==> Where]
        public Expression<Func<TEntity, bool>>? Criteria { get; }
        // Signature for property [List of Includes]
        // .Include(p => p.ProductType).Include(p => p.ProductBrand)
        public List<Expression<Func<TEntity, object>>> IncludeExpressions { get; }

    }
}
