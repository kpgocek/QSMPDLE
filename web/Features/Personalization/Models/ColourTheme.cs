namespace QSMPDLE.Web.Features.Personalization.Models;

/// <summary>A theme the player can pick. <see cref="Id" /> names its <c>[data-theme]</c> block in wwwroot/css/themes.css.</summary>
public sealed record ColourTheme(string Id, string Name, bool IsCharacterBased)
{
    private static readonly ColourTheme Classic = new("classic", "Classic", false);
    private static readonly ColourTheme Modern = new("modern", "Modern", false);
    private static readonly ColourTheme Grayscale = new("grayscale", "Grayscale", false);
    private static readonly ColourTheme Colmena = new("colmena", "Colmena", true);
    private static readonly ColourTheme YoungMulti = new("young-multi", "YoungMulti", true);
    private static readonly ColourTheme Ashswag = new("ashswag", "Ashswag", true);
    private static readonly ColourTheme Mike = new("mike", "Mike", true);
    private static readonly ColourTheme Katie = new("katie", "KatieB", true);
    private static readonly ColourTheme Harry = new("harry", "AverageHarry", true);
    private static readonly ColourTheme Ewron = new("ewron", "Ewron", true);
    private static readonly ColourTheme Ewronka = new("ewronka", "Ewronka", true);
    private static readonly ColourTheme Foolish = new("foolish", "Foolish", true);

    public static readonly ColourTheme Default = Classic;

    private static readonly IReadOnlyList<ColourTheme> All =
    [
        // Generic themes
        Classic,
        Modern,
        Grayscale,

        // Character-based themes
        Ashswag,
        Katie,
        Colmena,
        YoungMulti,
        Ewron,
        Mike,
        Harry,
        Ewronka,
        Foolish,
    ];

    public static readonly IReadOnlyList<ColourTheme> CharacterBased = [.. All.Where(theme => theme.IsCharacterBased)];
    public static readonly IReadOnlyList<ColourTheme> Generic = [.. All.Where(theme => !theme.IsCharacterBased)];

    /// <summary>The saved theme, or <see cref="Default" /> when none is saved or it was removed.</summary>
    public static ColourTheme Find(string? id) => All.FirstOrDefault(theme => theme.Id == id) ?? Default;
}
