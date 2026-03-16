using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration;

public sealed record UpdateContentProfileRequest(
    Guid ContentId,
    string ContentName,
    bool WantsEmailNotifications,
    bool WantsSmsNotifications,
    string? OnboardingStatus,
    IReadOnlyList<ContentContact> Contacts,
    IReadOnlyList<ContentStudent> Students,
    Guid? SourceRegistrationId,
    string? SourceRegistrationStatus,
    DateTimeOffset? SourceRegistrationUpdatedAtUtc,
    DateOnly? BirthDate,
    string? GradeLevel,
    string? PrimaryGuardianName,
    string? PrimaryGuardianEmail,
    bool HasMedicalAlert,
    string? MedicalNotes,
    bool HasIep,
    IReadOnlyList<ContentDocumentReference> Documents,
    IReadOnlyList<ContentRecordNote> Notes);
