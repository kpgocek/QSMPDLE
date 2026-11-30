using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MudBlazor.Services;
using QSMPDLE.Web.Components.Pages.Game;
using QSMPDLE.Web.Features.Gameplay.Models;
using QSMPDLE.Web.Features.Gameplay.Services;
using QSMPDLE.Web.Features.HiLo.Models;
using QSMPDLE.Web.Features.HiLo.Services;

namespace QSMPDLE.Web.Tests.Components;

public sealed class HiLoTests : BunitContext
{
    private readonly ScriptedHiLoService hiLo = new();

    public HiLoTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
        Services.AddSingleton<IHiLoService>(hiLo);
        Services.AddSingleton<IGameplayAvailabilityService>(CreateAvailability(new GameplayOptions()));
    }

    [Fact]
    public void OnInitialized_BeforeThePremiere_RedirectsToTheDailyGame()
    {
        // Arrange: every clue premieres long after today.
        Services.AddSingleton(CreateAvailability(new GameplayOptions
        {
            CluePremieres = Enum.GetValues<ClueGroup>().ToDictionary(clue => clue, _ => DateOnly.MaxValue)
        }));
        var navigation = Services.GetRequiredService<NavigationManager>();
        navigation.NavigateTo("/hi-lo");

        // Act
        Render<HiLo>();

        // Assert
        navigation.Uri.Should().Be(navigation.BaseUri);
    }

    [Fact]
    public async Task AnswerAsync_RetriedSaveFinishesAfterNewRun_DoesNotAdvanceTheNewRound()
    {
        // Arrange: a miss retries a failed save, which hangs while the player starts a new run and answers it right.
        var page = await StartWithFailedSaveAsync();
        var missSave = hiLo.HoldNextSave();
        var miss = Answer(page, HiLoAnswer.Lower);
        await StartNewRunAsync(page);
        var newRunSave = hiLo.HoldNextSave();
        var newRunRight = Answer(page, HiLoAnswer.Higher);

        // Act
        missSave.SetResult();
        await miss;

        // Assert: the miss leaves the new round alone; the new round's own answer still advances it.
        hiLo.RoundsCreated.Should().Be(3);
        newRunSave.SetResult();
        await newRunRight;
        hiLo.RoundsCreated.Should().Be(4);
    }

    [Fact]
    public async Task SaveBestAsync_OlderSaveSucceedsAfterNewerFails_KeepsTheFailureShown()
    {
        // Arrange: the miss's retry hangs, then the new run's save fails.
        var page = await StartWithFailedSaveAsync();
        var missSave = hiLo.HoldNextSave();
        var miss = Answer(page, HiLoAnswer.Lower);
        await StartNewRunAsync(page);
        hiLo.FailNextSave();
        _ = Answer(page, HiLoAnswer.Higher);

        // Act
        missSave.SetResult();
        await miss;

        // Assert: the newer failure still needs a retry, so the banner stays.
        page.Markup.Should().Contain("couldn't be saved yet");
    }

    private static IGameplayAvailabilityService CreateAvailability(GameplayOptions options) =>
        new GameplayAvailabilityService(new DayService(TimeProvider.System), Options.Create(options));

    private async Task<IRenderedComponent<HiLo>> StartWithFailedSaveAsync()
    {
        var page = Render<HiLo>();
        page.WaitForElements(".hilo-outcome");
        hiLo.FailNextSave();
        var right = Answer(page, HiLoAnswer.Higher);
        await page.Find(".hilo-pair").ClickAsync(new());
        await right;
        return page;
    }

    private static async Task StartNewRunAsync(IRenderedComponent<HiLo> page)
    {
        await page.FindAll("button").Single(button => button.TextContent.Contains("New run")).ClickAsync(new());
    }

    private static Task Answer(IRenderedComponent<HiLo> page, HiLoAnswer answer)
    {
        // Outcome buttons are stacked Higher, Equal, Lower.
        var index = answer switch { HiLoAnswer.Higher => 0, HiLoAnswer.Equal => 1, _ => 2 };
        return page.FindAll(".hilo-outcome")[index].ClickAsync(new());
    }

    private sealed class ScriptedHiLoService : IHiLoService
    {
        private static readonly Character Known = new() { Id = 1, Name = "Known" };
        private static readonly Character Hidden = new() { Id = 2, Name = "Hidden" };

        private Task nextSave = Task.CompletedTask;

        public int RoundsCreated { get; private set; }

        public TaskCompletionSource HoldNextSave()
        {
            var save = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            nextSave = save.Task;
            return save;
        }

        public void FailNextSave()
        {
            nextSave = Task.FromException(new InvalidOperationException("Database down"));
        }

        public Task<HiLoRound> CreateRoundAsync(HiLoRound? previous = null, CancellationToken cancellationToken = default)
        {
            RoundsCreated++;
            return Task.FromResult(new HiLoRound(HiLoStat.YouTubeSubscribers, Known, 10, Hidden, 20));
        }

        public Task<int> GetBestScoreAsync(CancellationToken cancellationToken = default)
        {
            return Task.FromResult(0);
        }

        public Task RecordScoreAsync(int score, CancellationToken cancellationToken = default)
        {
            var save = nextSave;
            nextSave = Task.CompletedTask;
            return save;
        }
    }
}
