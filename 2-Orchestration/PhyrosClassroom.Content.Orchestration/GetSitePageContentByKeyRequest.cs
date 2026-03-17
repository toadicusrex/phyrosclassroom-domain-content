namespace PhyrosClassroom.Content.Orchestration;

public sealed record SaveSitePageContentRequest(
    string PageKey,
    string RoutePath,
    string Title,
    string Summary,
    string JsonPayload,
    bool Published,
    bool RequiresReview,
    string? ReviewNotes,
    string UpdatedByUserId);
