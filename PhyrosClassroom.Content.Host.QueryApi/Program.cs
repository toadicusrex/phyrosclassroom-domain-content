using PhyrosClassroom.Content.Composition;
using PhyrosClassroom.Content.Presentation.QueryApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddContentQueryServices(builder.Configuration);

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    service = "phyrosclassroom-domain-content-query",
    status = "ok",
    timestampUtc = DateTimeOffset.UtcNow,
}));
app.MapContentQueryApi();

app.Run();
