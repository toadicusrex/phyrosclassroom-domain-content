namespace PhyrosClassroom.Content.Models;

public sealed record SitePageContentReadModel(
    string PageKey,
    string RoutePath,
    string Title,
    string Summary,
    string JsonPayload,
    bool Published,
    DateTimeOffset? PublishedAtUtc,
    string? PublishedByUserId,
    bool RequiresReview,
    string? ReviewNotes,
    DateTimeOffset UpdatedAtUtc,
    string UpdatedByUserId);
