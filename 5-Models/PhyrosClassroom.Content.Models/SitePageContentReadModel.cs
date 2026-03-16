namespace PhyrosClassroom.Content.Models;

public sealed record SitePageContentReadModel(
    string PageKey,
    string RoutePath,
    string JsonPayload,
    bool Published,
    DateTimeOffset UpdatedAtUtc,
    string UpdatedByUserId);
