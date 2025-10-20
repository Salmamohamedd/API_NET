using Microsoft.EntityFrameworkCore;

namespace Persistence
{
    internal static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery ,
            ISpecifications<TEntity, TKey> specifications) where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;
            if (specifications.Criteria is not null) // where
                query = query.Where(specifications.Criteria);

            if (specifications.OrderBy is not null) // OrderBy
                query = query.OrderBy(specifications.OrderBy);
            if (specifications.OrderByDescending is not null) // OrderByDescending
                query = query.OrderByDescending(specifications.OrderByDescending);

            if (specifications.IncludeExpressions is not null && specifications.IncludeExpressions.Count > 0)
            {
                //foreach (var exp in specifications.IncludeExpressions)
                //{
                //    query = query.Include(exp);
                //}
                query = specifications.IncludeExpressions.Aggregate(query, (currentQuery, expression) =>
                currentQuery.Include(expression));
            }

            if (specifications.IsPaginated) // Pagination
                query = query.Skip(specifications.Skip).Take(specifications.Take);
            return query;
        }
    }
}
