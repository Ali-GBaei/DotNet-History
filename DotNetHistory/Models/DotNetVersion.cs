namespace DotNetHistory.Models;

public class DotNetVersion
{
    public string VersionNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string NamePersian { get; set; } = string.Empty;
    public DateTime ReleaseDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public string DescriptionPersian { get; set; } = string.Empty;
    public List<string> KeyFeatures { get; set; } = new();
    public List<string> KeyFeaturesPersian { get; set; } = new();
    public List<string> Advantages { get; set; } = new();
    public List<string> AdvantagesPersian { get; set; } = new();
    public List<string> Disadvantages { get; set; } = new();
    public List<string> DisadvantagesPersian { get; set; } = new();
    public List<CodeExample> CodeExamples { get; set; } = new();
    public string IconColor { get; set; } = "#512BD4";
}

public class CodeExample
{
    public string Title { get; set; } = string.Empty;
    public string TitlePersian { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionPersian { get; set; } = string.Empty;
}

