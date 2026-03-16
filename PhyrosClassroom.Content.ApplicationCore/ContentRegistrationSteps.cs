using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PhyrosClassroom.Content.Composition;
using PhyrosClassroom.Content.Models;
using PhyrosClassroom.Content.Orchestration;
using Reqnroll;

namespace PhyrosClassroom.Content.ApplicationCore;

[Binding]
public sealed class ContentRegistrationSteps
{
    private ServiceProvider? _serviceProvider;
    private ContentAggregate? _registeredContent;
    private ContentReadModel? _queriedContent;

    [Given("the Content application composition is configured")]
    public void GivenTheContentApplicationCompositionIsConfigured()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ContentStorage:BasePath"] = Path.Combine(
                    Path.GetTempPath(),
                    "phyrosclassroom-content-tests",
                    Guid.NewGuid().ToString("N")),
            })
            .Build();

        var services = new ServiceCollection();
        services.AddContentCommandServices(configuration);
        services.AddContentQueryServices(configuration);

        _serviceProvider = services.BuildServiceProvider();
    }

    [When("I register a content named {string} {string}")]
    public async Task WhenIRegisterAContentNamed(string givenName, string familyName)
    {
        var useCase = _serviceProvider!.GetRequiredService<IRegisterContentUseCase>();
        _registeredContent = await useCase.ExecuteAsync(new RegisterContentRequest(givenName, familyName));
    }

    [Then("the registered content can be retrieved from the query side")]
    public async Task ThenTheRegisteredContentCanBeRetrievedFromTheQuerySide()
    {
        var useCase = _serviceProvider!.GetRequiredService<IGetContentReadModelByIdUseCase>();
        _queriedContent = await useCase.ExecuteAsync(_registeredContent!.ContentId);

        Assert.NotNull(_queriedContent);
        Assert.Equal(_registeredContent.ContentId, _queriedContent!.ContentId);
        Assert.Equal(_registeredContent.GivenName, _queriedContent.GivenName);
        Assert.Equal(_registeredContent.FamilyName, _queriedContent.FamilyName);
    }
}
