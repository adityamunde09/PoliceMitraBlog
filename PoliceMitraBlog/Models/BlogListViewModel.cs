namespace PoliceMitraBlog.Models;

public record BlogListViewModel
{
    public required IReadOnlyList<Post> Posts { get; init; }
    public string? SearchQuery { get; init; }
    public string SortOrder { get; init; } = "latest";
    public int CurrentPage { get; init; } = 1;
    public int TotalPages { get; init; }
    public int TotalCount { get; init; }
    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
}
