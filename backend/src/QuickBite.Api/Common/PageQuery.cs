using System.ComponentModel.DataAnnotations;

namespace QuickBite.Api.Common;

/// <summary>The paging part of a list request: ?page=1&amp;pageSize=10</summary>
public class PageQuery
{
    [Range(1, int.MaxValue)]
    public int Page { get; init; } = 1;

    [Range(1, 50)]
    public int PageSize { get; init; } = 10;
}
