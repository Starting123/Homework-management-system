using Codehard.Common.DomainModel;
using Outlier.Application.Common.Mvc;

namespace Outlier.Application.Common.Extensions;

public static class PaginatedListExtensions
{
    public static PaginatedQueryResult<T> ToResult<T>(this IPaginatedList<T> paginatedList)
        => new(paginatedList, paginatedList.TotalCount);

    public static PaginatedQueryResult<TR> ToResult<T, TR>(this IPaginatedList<T> paginatedList, Func<T, TR> mapper)
        => new(paginatedList.Map(mapper), paginatedList.TotalCount);

    public static PaginatedQueryResult<TR> ToResult<T, TR>(this IPaginatedList<T> paginatedList, Func<T, TR> mapper, int totalRecords)
        => new(paginatedList.Map(mapper), totalRecords);
}