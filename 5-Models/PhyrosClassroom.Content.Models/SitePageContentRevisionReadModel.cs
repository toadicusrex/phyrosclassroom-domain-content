namespace PhyrosClassroom.Content.Models;

public sealed record SitePageContentRevisionReadModel(
    string PageKey,
    int RevisionNumber,
    string RoutePath,
    string Title,
    string Summary,
    string JsonPayload,
    bool Published,
    DateTimeOffset? PublishedAtUtc,
    string? PublishedByUserId,
    bool RequiresReview,
    string? ReviewNotes,
    DateTimeOffset SavedAtUtc,
    string SavedByUserId);
