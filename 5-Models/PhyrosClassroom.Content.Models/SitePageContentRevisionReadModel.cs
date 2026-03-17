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
    DateTimeOffset SavedAtUtc,
    string SavedByUserId);
