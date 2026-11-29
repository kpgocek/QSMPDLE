using MudBlazor;
using QSMPDLE.Web.Extensions;
using QSMPDLE.Web.Features.Gameplay.Models;

namespace QSMPDLE.Web.Tests.Services;

public sealed class CssHelperTests
{
    // The first-guess legend chips must match the board tiles, which paint these with --partial (MudBlazor Warning).
    [Theory]
    [InlineData(ComparisonResult.Partial)]
    [InlineData(ComparisonResult.Earlier)]
    [InlineData(ComparisonResult.Later)]
    [InlineData(ComparisonResult.More)]
    [InlineData(ComparisonResult.Less)]
    public void ToColor_PartialAndDirectionResults_UsePartialColour(ComparisonResult result)
    {
        Assert.Equal(Color.Warning, CssHelper.ToColor(result));
    }
}
