namespace PhyrosClassroom.Content.Orchestration;

public sealed record ReviewSitePageContentRequest(
    string PageKey,
    string Decision,
    string? ReviewNotes,
    string ReviewedByUserId);
