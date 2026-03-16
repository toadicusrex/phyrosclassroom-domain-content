using PhyrosClassroom.Content.Engines;
using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

public sealed class RegisterContentUseCase(
    IContentCodeGenerator codeGenerator,
    IContentEventStore eventStore,
    IContentReadModelStore readModelStore,
    IContentHydratedModelCache hydratedModelCache) : IRegisterContentUseCase
{
    private const string IdentitySubjectSourceSystem = "identity-subject";

    public async Task<ContentAggregate> ExecuteAsync(RegisterContentRequest request, CancellationToken cancellationToken = default)
    {
        var sourceSystem = string.IsNullOrWhiteSpace(request.SourceSystem) ? IdentitySubjectSourceSystem : request.SourceSystem.Trim();
        var sourceReference = string.IsNullOrWhiteSpace(request.SourceReference) ? request.SubjectId.Trim() : request.SourceReference.Trim();

        if (sourceSystem is not null && sourceReference is not null)
        {
            var existingReadModel = await readModelStore.GetBySourceReferenceAsync(sourceSystem, sourceReference, cancellationToken);
            if (existingReadModel is not null)
            {
                var cachedContent = await hydratedModelCache.GetAsync(existingReadModel.ContentId, cancellationToken);
                if (cachedContent is not null)
                {
                    return cachedContent;
                }

                var eventHistory = await eventStore.GetByIdAsync(existingReadModel.ContentId, cancellationToken);
                var hydratedContent = ContentAggregate.Rehydrate(eventHistory);
                if (hydratedContent is not null)
                {
                    await hydratedModelCache.SetAsync(hydratedContent, cancellationToken);
                    return hydratedContent;
                }
            }
        }

        var contentId = Guid.NewGuid();
        var occurredUtc = DateTimeOffset.UtcNow;
        var contentCode = codeGenerator.GenerateCode(request.GivenName, request.FamilyName, occurredUtc);

        var content = ContentAggregate.Register(
            contentId,
            contentCode,
            request.GivenName,
            request.FamilyName,
            occurredUtc,
            request.SubjectId,
            request.ContentName,
            request.WantsEmailNotifications,
            request.WantsSmsNotifications,
            request.OnboardingStatus,
            request.Contacts,
            request.Students,
            request.SourceRegistrationId,
            request.SourceRegistrationStatus,
            request.SourceRegistrationUpdatedAtUtc,
            sourceSystem,
            sourceReference);

        await eventStore.AppendAsync(content.ContentId, content.Events, cancellationToken);
        await readModelStore.UpsertAsync(content.ToReadModel(), cancellationToken);
        await hydratedModelCache.SetAsync(content, cancellationToken);

        return content;
    }
}
