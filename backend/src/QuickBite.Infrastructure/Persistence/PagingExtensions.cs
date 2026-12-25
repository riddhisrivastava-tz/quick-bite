using Microsoft.EntityFrameworkCore;
using QuickBite.Application.Common;

namespace QuickBite.Infrastructure.Persistence;

public static class PagingExtensions
{
    /// <summary>
    /// Runs the query for one page only. Sort the query first, ending with a unique column,
    /// or rows can move between pages.
    /// </summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var totalCount = await query.CountAsync(cancellationToken);

        // long, because a huge page number would overflow an int and become a negative offset.
        var skip = (long)(page - 1) * pageSize;
        if (skip >= totalCount)
        {
            return new PagedResult<T>([], page, pageSize, totalCount);
        }

        var items = await query.Skip((int)skip).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<T>(items, page, pageSize, totalCount);
    }
}
