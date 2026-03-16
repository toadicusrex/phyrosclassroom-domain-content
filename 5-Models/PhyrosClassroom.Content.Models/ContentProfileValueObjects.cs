namespace PhyrosClassroom.Content.Models;

public sealed record ContentContact(
    string FullName,
    string RelationshipToChildren,
    string Email,
    string Phone,
    bool IsPrimaryContact,
    bool WantsPortalAccess);

public sealed record ContentStudent(
    Guid? StudentId,
    string StudentCode,
    string GivenName,
    string FamilyName,
    string GradeLevel,
    DateOnly? BirthDate,
    string RelationshipToPrimaryContact);

public sealed record ContentDocumentReference(
    string DocumentType,
    string FileName,
    DateTimeOffset UploadedAtUtc,
    string UploadedByUserId);

public sealed record ContentRecordNote(
    string Category,
    string Body,
    DateTimeOffset RecordedAtUtc,
    string RecordedByUserId);
