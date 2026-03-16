using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public sealed record RegisterContentRequest(
    string GivenName,
    string FamilyName,
    string SubjectId = "",
    string ContentName = "",
    bool WantsEmailNotifications = false,
    bool WantsSmsNotifications = false,
    string? OnboardingStatus = null,
    IReadOnlyList<ContentContact>? Contacts = null,
    IReadOnlyList<ContentStudent>? Students = null,
    Guid? SourceRegistrationId = null,
    string? SourceRegistrationStatus = null,
    DateTimeOffset? SourceRegistrationUpdatedAtUtc = null,
    string? SourceSystem = null,
    string? SourceReference = null);
