namespace IpBlocker.Helper;

public record PaginatedResponse<T>(
    List<T> Data,
    int TotalCount
);