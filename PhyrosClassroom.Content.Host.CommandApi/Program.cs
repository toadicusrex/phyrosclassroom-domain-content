using PhyrosClassroom.Content.Composition;
using PhyrosClassroom.Content.Presentation.CommandApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddContentCommandServices(builder.Configuration);

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    service = "phyrosclassroom-domain-content-command",
    status = "ok",
    timestampUtc = DateTimeOffset.UtcNow,
}));
app.MapContentCommandApi();

app.Run();
