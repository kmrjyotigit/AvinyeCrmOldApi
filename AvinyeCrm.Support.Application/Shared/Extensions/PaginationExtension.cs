using AvinyeCrm.Support.Application.Shared.Models;

namespace AvinyeCrm.Support.Application.Shared.Extensions
{
    public static class PaginationExtension
    {
        public static Task<PaginatedList<TDestination>> PaginatedListAsync<TDestination>(this IQueryable<TDestination> queryable,
            int offset, int limit, long _count, CancellationToken cancellationToken)
        {
            return PaginatedList<TDestination>.CreateAsync(queryable, offset, limit, _count, cancellationToken);
        }
    }
}
