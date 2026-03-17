using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PhyrosClassroom.Content.Engines;
using PhyrosClassroom.Content.Engines.Default;
using PhyrosClassroom.Content.Infrastructure.Persistence;
using PhyrosClassroom.Content.Infrastructure.Persistence.Default;
using PhyrosClassroom.Content.Orchestration;
using PhyrosClassroom.Content.Orchestration.Default;

namespace PhyrosClassroom.Content.Composition;

public static class ContentServiceCollectionExtensions
{
    public static IServiceCollection AddContentCommandServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddContentSharedServices(configuration);
        services.AddScoped<IRegisterContentUseCase, RegisterContentUseCase>();
        services.AddScoped<IUpdateContentProfileUseCase, UpdateContentProfileUseCase>();
        services.AddScoped<IGetContentByIdUseCase, GetContentByIdUseCase>();
        services.AddScoped<IGetContentAtPointInTimeUseCase, GetContentAtPointInTimeUseCase>();
        services.AddScoped<IGetContentEventHistoryUseCase, GetContentEventHistoryUseCase>();
        services.AddScoped<ISaveSitePageContentUseCase, SaveSitePageContentUseCase>();
        services.AddScoped<IReviewSitePageContentUseCase, ReviewSitePageContentUseCase>();

        return services;
    }

    public static IServiceCollection AddContentQueryServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddContentSharedServices(configuration);
        services.AddScoped<IListContentUseCase, ListContentUseCase>();
        services.AddScoped<IGetContentReadModelByIdUseCase, GetContentReadModelByIdUseCase>();
        services.AddScoped<IGetContentReadModelBySubjectIdUseCase, GetContentReadModelBySubjectIdUseCase>();
        services.AddScoped<IGetSitePageContentByKeyUseCase, GetSitePageContentByKeyUseCase>();
        services.AddScoped<IListSitePageContentUseCase, ListSitePageContentUseCase>();
        services.AddScoped<IListContentReviewQueueUseCase, ListContentReviewQueueUseCase>();
        services.AddScoped<IListPublishedSitePageContentUseCase, ListPublishedSitePageContentUseCase>();
        services.AddScoped<IListSitePageContentRevisionsUseCase, ListSitePageContentRevisionsUseCase>();

        return services;
    }

    private static IServiceCollection AddContentSharedServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<ContentStorageOptions>()
            .Bind(configuration.GetSection(ContentStorageOptions.SectionName));

        services.AddSingleton<IContentEventStore, FileContentEventStore>();
        services.AddSingleton<IContentReadModelStore, FileContentReadModelStore>();
        services.AddSingleton<IContentHydratedModelCache, InMemoryContentHydratedModelCache>();
        services.AddSingleton<ISitePageContentStore, FileSitePageContentStore>();
        services.AddSingleton<IContentCodeGenerator, ContentCodeGenerator>();

        return services;
    }
}
