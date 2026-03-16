namespace PhyrosClassroom.Content.Presentation.QueryApi.Tests;

public sealed class QueryApiCompilationGuardTests
{
    [Fact]
    public void PresentationAssembly_IsLoadable()
    {
        var assembly = typeof(PhyrosClassroom.Content.Presentation.QueryApi.QueryApiEndpointRouteBuilderExtensions).Assembly;

        Assert.NotNull(assembly);
    }
}
