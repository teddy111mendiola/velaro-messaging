namespace Velaro.Messaging.Data;

public class AzureIndexes
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int SiteId { get; set; }
    public string Type { get; set; } = AzureIndexType.Vector;
    public int SearchSize { get; set; }
    public bool SemanticSearchEnabled { get; set; } = false;
}

public static class AzureIndexType
{
    public const string Vector = "Vector";
    public const string UserDefined = "UserDefined";
}