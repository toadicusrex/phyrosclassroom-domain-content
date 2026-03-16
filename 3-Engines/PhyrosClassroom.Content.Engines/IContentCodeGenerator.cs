namespace PhyrosClassroom.Content.Engines;

public interface IContentCodeGenerator
{
    string GenerateCode(string givenName, string familyName, DateTimeOffset occurredUtc);
}
