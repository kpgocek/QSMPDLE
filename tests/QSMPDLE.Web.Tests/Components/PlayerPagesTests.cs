using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using QSMPDLE.Web.Components.Pages.Profile;
using QSMPDLE.Web.Features.Gameplay.Models;
using QSMPDLE.Web.Features.Gameplay.Services;
using QSMPDLE.Web.Features.Personalization.Models;
using QSMPDLE.Web.Features.Personalization.Services;
using QSMPDLE.Web.Infrastructure.Persistence;
using QSMPDLE.Web.Tests.GameplayFlow;

namespace QSMPDLE.Web.Tests.Components;

public sealed class PlayerPagesTests : BunitContext
{
    public PlayerPagesTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        // Only the pages' own gate is under test, so their child components are stubbed out.
        ComponentFactories.AddStub(type => type != typeof(Profile) && type != typeof(Settings));
        Services.AddSingleton<IPreferencesService>(new StubPreferencesService());
        Services.AddSingleton<ICharacterStore>(new InMemoryCharacterStore([], randomCharacterId: 0));
        Services.AddSingleton(TimeProvider.System);
    }

    [Fact]
    public void Profile_BeforeThePremiere_RedirectsToTheDailyGame()
    {
        // Arrange
        UsePremiere(DateOnly.MaxValue);
        var navigation = Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo("/player");

        // Act
        Render<Profile>();

        // Assert
        navigation.Uri.Should().Be(navigation.BaseUri);
    }

    [Fact]
    public void Settings_BeforeThePremiere_RedirectsToTheDailyGame()
    {
        // Arrange
        UsePremiere(DateOnly.MaxValue);
        var navigation = Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo("/player/settings");

        // Act
        Render<Settings>();

        // Assert
        navigation.Uri.Should().Be(navigation.BaseUri);
    }

    [Fact]
    public void Settings_AfterThePremiere_StaysOnThePage()
    {
        // Arrange
        UsePremiere(DateOnly.MinValue);
        var navigation = Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo("/player/settings");

        // Act
        Render<Settings>();

        // Assert
        navigation.Uri.Should().EndWith("/player/settings");
    }

    private void UsePremiere(DateOnly premiere) =>
        Services.AddSingleton<IGameplayAvailabilityService>(new GameplayAvailabilityService(
            new DayService(TimeProvider.System),
            Options.Create(new GameplayOptions
            {
                CluePremieres = Enum.GetValues<ClueGroup>().ToDictionary(clue => clue, _ => premiere)
            })));

    private sealed class StubPreferencesService : IPreferencesService
    {
        public Task<PlayerPreferences> GetAsync() => Task.FromResult(new PlayerPreferences());

        public Task<PlayerPreferences> SaveAsync(PlayerPreferences preferences) => Task.FromResult(preferences);

        public Task<string?> GetDisplayNameAsync() => Task.FromResult<string?>(null);
    }
}
