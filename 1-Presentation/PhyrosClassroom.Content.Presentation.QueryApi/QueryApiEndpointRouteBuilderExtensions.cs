using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using PhyrosClassroom.Content.Orchestration;

namespace PhyrosClassroom.Content.Presentation.QueryApi;

public static class QueryApiEndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapContentQueryApi(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/query/content");

        group.MapGet("/", async (
            IListContentUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            var content = await useCase.ExecuteAsync(cancellationToken);
            return Results.Ok(content);
        });

        group.MapGet("/{contentId:guid}", async (
            Guid contentId,
            IGetContentReadModelByIdUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            var content = await useCase.ExecuteAsync(contentId, cancellationToken);
            return content is null ? Results.NotFound() : Results.Ok(content);
        });

        group.MapGet("/by-subject/{subjectId}", async (
            string subjectId,
            IGetContentReadModelBySubjectIdUseCase useCase,
            CancellationToken cancellationToken) =>
        {
            var content = await useCase.ExecuteAsync(subjectId, cancellationToken);
            return content is null ? Results.NotFound() : Results.Ok(content);
        });

        return endpoints;
    }
}
