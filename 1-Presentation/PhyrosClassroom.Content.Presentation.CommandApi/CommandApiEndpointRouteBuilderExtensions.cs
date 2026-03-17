using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PhyrosClassroom.Content.Orchestration;

namespace PhyrosClassroom.Content.Presentation.CommandApi;

public static class CommandApiEndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapContentCommandApi(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/command/content");

        group.MapPost("/", async (
            RegisterContentRequest request,
            IRegisterContentUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            var content = await useCase.ExecuteAsync(request, cancellationToken);
            return Results.Created($"/command/content/{content.ContentId}", content);
        });

        group.MapGet("/{contentId:guid}", async (
            Guid contentId,
            IGetContentByIdUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            var content = await useCase.ExecuteAsync(contentId, cancellationToken);
            return content is null ? Results.NotFound() : Results.Ok(content);
        });

        group.MapGet("/{contentId:guid}/point-in-time", async (
            Guid contentId,
            DateTimeOffset at,
            IGetContentAtPointInTimeUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            var content = await useCase.ExecuteAsync(contentId, at, cancellationToken);
            return content is null ? Results.NotFound() : Results.Ok(content);
        });

        group.MapGet("/{contentId:guid}/history", async (
            Guid contentId,
            IGetContentEventHistoryUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            var history = await useCase.ExecuteAsync(contentId, cancellationToken);
            return Results.Ok(history);
        });

        group.MapPut("/{contentId:guid}/profile", async (
            Guid contentId,
            UpdateContentProfileInput input,
            IUpdateContentProfileUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            var content = await useCase.ExecuteAsync(
                new UpdateContentProfileRequest(
                    contentId,
                    input.ContentName,
                    input.WantsEmailNotifications,
                    input.WantsSmsNotifications,
                    input.OnboardingStatus,
                    input.Contacts.Select(contact => new Content.Models.ContentContact(
                        contact.FullName,
                        contact.RelationshipToChildren,
                        contact.Email,
                        contact.Phone,
                        contact.IsPrimaryContact,
                        contact.WantsPortalAccess)).ToArray(),
                    input.Students.Select(student => new Content.Models.ContentStudent(
                        student.StudentId,
                        student.StudentCode,
                        student.GivenName,
                        student.FamilyName,
                        student.GradeLevel,
                        student.BirthDate,
                        student.RelationshipToPrimaryContact)).ToArray(),
                    input.SourceRegistrationId,
                    input.SourceRegistrationStatus,
                    input.SourceRegistrationUpdatedAtUtc,
                    input.BirthDate,
                    input.GradeLevel,
                    input.PrimaryGuardianName,
                    input.PrimaryGuardianEmail,
                    input.HasMedicalAlert,
                    input.MedicalNotes,
                    input.HasIep,
                    input.Documents.Select(document => new Content.Models.ContentDocumentReference(
                        document.DocumentType,
                        document.FileName,
                        document.UploadedAtUtc,
                        document.UploadedByUserId)).ToArray(),
                    input.Notes.Select(note => new Content.Models.ContentRecordNote(
                        note.Category,
                        note.Body,
                        note.RecordedAtUtc,
                        note.RecordedByUserId)).ToArray()),
                cancellationToken);

            return Results.Ok(content);
        });

        group.MapPut("/pages/{pageKey}", async (
            string pageKey,
            SaveSitePageContentInput input,
            ISaveSitePageContentUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            var page = await useCase.ExecuteAsync(
                new SaveSitePageContentRequest(
                    pageKey,
                    input.RoutePath,
                    input.Title,
                    input.Summary,
                    input.JsonPayload,
                    input.Published,
                    input.RequiresReview,
                    input.ReviewNotes,
                    input.UpdatedByUserId),
                cancellationToken);

            return Results.Ok(page);
        });

        group.MapPost("/pages/{pageKey}/review", async (
            string pageKey,
            ReviewSitePageContentInput input,
            IReviewSitePageContentUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            var page = await useCase.ExecuteAsync(
                new ReviewSitePageContentRequest(
                    pageKey,
                    input.Decision,
                    input.ReviewNotes,
                    input.ReviewedByUserId),
                cancellationToken);

            return Results.Ok(page);
        });

        return endpoints;
    }
}

public sealed class SaveSitePageContentInput
{
    public string RoutePath { get; set; } = "/";
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string JsonPayload { get; set; } = "{}";
    public bool Published { get; set; } = true;
    public bool RequiresReview { get; set; }
    public string? ReviewNotes { get; set; }
    public string UpdatedByUserId { get; set; } = string.Empty;
}

public sealed class ReviewSitePageContentInput
{
    public string Decision { get; set; } = "Approved";
    public string? ReviewNotes { get; set; }
    public string ReviewedByUserId { get; set; } = string.Empty;
}

public sealed class UpdateContentProfileInput
{
    public string ContentName { get; set; } = string.Empty;
    public bool WantsEmailNotifications { get; set; }
    public bool WantsSmsNotifications { get; set; }
    public string? OnboardingStatus { get; set; }
    public Guid? SourceRegistrationId { get; set; }
    public string? SourceRegistrationStatus { get; set; }
    public DateTimeOffset? SourceRegistrationUpdatedAtUtc { get; set; }
    public List<ContentContactInput> Contacts { get; set; } = [];
    public List<ContentStudentInput> Students { get; set; } = [];
    public DateOnly? BirthDate { get; set; }
    public string? GradeLevel { get; set; }
    public string? PrimaryGuardianName { get; set; }
    public string? PrimaryGuardianEmail { get; set; }
    public bool HasMedicalAlert { get; set; }
    public string? MedicalNotes { get; set; }
    public bool HasIep { get; set; }
    public List<ContentDocumentInput> Documents { get; set; } = [];
    public List<ContentNoteInput> Notes { get; set; } = [];
}

public sealed class ContentContactInput
{
    public string FullName { get; set; } = string.Empty;
    public string RelationshipToChildren { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool IsPrimaryContact { get; set; }
    public bool WantsPortalAccess { get; set; }
}

public sealed class ContentStudentInput
{
    public Guid? StudentId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string GivenName { get; set; } = string.Empty;
    public string FamilyName { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public DateOnly? BirthDate { get; set; }
    public string RelationshipToPrimaryContact { get; set; } = string.Empty;
}

public sealed class ContentDocumentInput
{
    public string DocumentType { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public DateTimeOffset UploadedAtUtc { get; set; }
    public string UploadedByUserId { get; set; } = string.Empty;
}

public sealed class ContentNoteInput
{
    public string Category { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTimeOffset RecordedAtUtc { get; set; }
    public string RecordedByUserId { get; set; } = string.Empty;
}
