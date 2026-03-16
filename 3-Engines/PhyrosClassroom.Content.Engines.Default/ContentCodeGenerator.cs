using PhyrosClassroom.Content.Engines;

namespace PhyrosClassroom.Content.Engines.Default;

public sealed class ContentCodeGenerator : IContentCodeGenerator
{
    public string GenerateCode(string givenName, string familyName, DateTimeOffset occurredUtc)
    {
        var initials = $"{GetInitial(givenName)}{GetInitial(familyName)}";
        return $"{initials}-{occurredUtc:yyyyMMddHHmmss}";
    }

    private static char GetInitial(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? 'X' : char.ToUpperInvariant(value.Trim()[0]);
    }
}
