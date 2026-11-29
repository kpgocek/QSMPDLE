using MudBlazor;
using QSMPDLE.Web.Features.Gameplay.Models;

namespace QSMPDLE.Web.Extensions;

public static class CssHelper
{
    public static Color ToColor(ComparisonResult result)
    {
        return result switch
        {
            ComparisonResult.Correct => Color.Success,
            ComparisonResult.Wrong => Color.Error,

            // Direction clues share --partial with partial matches, as their board tiles do.
            ComparisonResult.Partial or
                ComparisonResult.Earlier or
                ComparisonResult.Later or
                ComparisonResult.More or
                ComparisonResult.Less
                => Color.Warning,

            _ => Color.Default
        };
    }
}
