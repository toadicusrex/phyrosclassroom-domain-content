namespace PhyrosClassroom.Content.Presentation.CommandApi.Tests;

public sealed class CommandApiCompilationGuardTests
{
    [Fact]
    public void PresentationAssembly_IsLoadable()
    {
        var assembly = typeof(PhyrosClassroom.Content.Presentation.CommandApi.CommandApiEndpointRouteBuilderExtensions).Assembly;

        Assert.NotNull(assembly);
    }
}
