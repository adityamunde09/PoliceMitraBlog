namespace PoliceMitraBlog.Models;

public record AdminDashboardViewModel
{
    public int TotalPosts { get; init; }
    public int TotalCategories { get; init; }
    public int TotalComments { get; init; }
    public int PendingComments { get; init; }
    public required IReadOnlyList<Post> RecentPosts { get; init; }
    public required IReadOnlyList<Comment> RecentComments { get; init; }
}
