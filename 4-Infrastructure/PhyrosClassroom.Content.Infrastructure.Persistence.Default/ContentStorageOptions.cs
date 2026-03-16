namespace PhyrosClassroom.Content.Infrastructure.Persistence.Default;

public sealed class ContentStorageOptions
{
    public const string SectionName = "ContentStorage";

    public string BasePath { get; set; } = "App_Data";
}
