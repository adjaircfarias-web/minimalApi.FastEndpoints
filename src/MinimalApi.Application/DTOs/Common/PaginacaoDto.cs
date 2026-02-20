namespace MinimalApi.Application.DTOs.Common;

public record PaginationRequest(
    int Page = 1,
    int PageSize = 10
);

public record PaginationResponse<T>(
    IEnumerable<T> Data,
    int CurrentPage,
    int PageSize,
    int TotalRecords,
    int TotalPages
);
