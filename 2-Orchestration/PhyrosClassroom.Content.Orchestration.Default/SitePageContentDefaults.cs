using System.Text.Json;
using PhyrosClassroom.Content.Models;

namespace PhyrosClassroom.Content.Orchestration.Default;

internal static class SitePageContentDefaults
{
    public static SitePageContentReadModel Get(string pageKey)
    {
        var normalizedKey = (pageKey ?? string.Empty).Trim().ToLowerInvariant();

        return normalizedKey switch
        {
            "home" => new SitePageContentReadModel(
                "home",
                "/",
                "Home",
                "Public landing page for Liahona families.",
                JsonSerializer.Serialize(new
                {
                    eyebrow = "Liahona Preparatory Academy",
                    heroTitle = "Education centered on Christ, family, and flexible opportunity.",
                    heroBody = "Public content, sign-in, and registration stay in one front door while families move from exploration to enrollment and school participation.",
                    programSectionTitle = "Choose the path that fits your family.",
                    whySectionTitle = "Why Liahona",
                    footerNote = "Public content and authenticated workflows now share one front door."
                }),
                true,
                DateTimeOffset.UtcNow,
                "system",
                false,
                null,
                DateTimeOffset.UtcNow,
                "system"),
            _ => new SitePageContentReadModel(
                normalizedKey,
                $"/{normalizedKey}",
                normalizedKey,
                string.Empty,
                "{}",
                false,
                null,
                null,
                true,
                "Draft page created from defaults.",
                DateTimeOffset.UtcNow,
                "system"),
        };
    }
}
