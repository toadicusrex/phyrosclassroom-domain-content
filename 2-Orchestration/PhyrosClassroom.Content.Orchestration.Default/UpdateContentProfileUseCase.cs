using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class UpdateContentProfileUseCase(
    IContentEventStore eventStore,
    IContentReadModelStore readModelStore,
    IContentHydratedModelCache hydratedModelCache) : IUpdateContentProfileUseCase
{
    public async Task<ContentAggregate> ExecuteAsync(UpdateContentProfileRequest request, CancellationToken cancellationToken = default)
    {
        var content = await hydratedModelCache.GetAsync(request.ContentId, cancellationToken);
        if (content is null)
        {
            var eventHistory = await eventStore.GetByIdAsync(request.ContentId, cancellationToken);
            content = ContentAggregate.Rehydrate(eventHistory);
        }

        if (content is null)
        {
            throw new InvalidOperationException("Content was not found.");
        }

        content.UpdateProfile(
            request.ContentName,
            request.WantsEmailNotifications,
            request.WantsSmsNotifications,
            request.OnboardingStatus,
            request.Contacts ?? [],
            request.Students ?? [],
            request.SourceRegistrationId,
            request.SourceRegistrationStatus,
            request.SourceRegistrationUpdatedAtUtc,
            request.BirthDate,
            request.GradeLevel,
            request.PrimaryGuardianName,
            request.PrimaryGuardianEmail,
            request.HasMedicalAlert,
            request.MedicalNotes,
            request.HasIep,
            request.Documents ?? [],
            request.Notes ?? [],
            DateTimeOffset.UtcNow);

        await eventStore.AppendAsync(content.ContentId, [content.Events[^1]], cancellationToken);
        await readModelStore.UpsertAsync(content.ToReadModel(), cancellationToken);
        await hydratedModelCache.SetAsync(content, cancellationToken);

        return content;
    }
}
