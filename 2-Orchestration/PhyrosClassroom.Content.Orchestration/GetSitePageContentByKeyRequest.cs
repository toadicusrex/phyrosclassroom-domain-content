namespace PhyrosClassroom.Content.Orchestration;

public sealed record SaveSitePageContentRequest(
    string PageKey,
    string RoutePath,
    string JsonPayload,
    bool Published,
    string UpdatedByUserId);
