using System.Diagnostics;
using bateka.games.Engine;
using bateka.games.Engine.Minesweeper;
using bateka.games.Presentation;
using bateka.games.Services;
using bateka.games.Shared.Contracts.Stats;
using Bateka.UI.Components.Common;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace bateka.games.Pages.Minesweeper;

/// <summary>
/// Minesweeper: pick a level, clear the field, and the time of a win goes on the leaderboard. Rules
/// are in <see cref="MinesweeperGame"/>; this page owns the clock and what a tap does (dig or flag).
/// A game you leave halfway isn't recorded.
/// </summary>
public partial class MinesweeperPage : BusyComponentBase, IDisposable
{
    private static readonly TimeSpan ClockTick = TimeSpan.FromSeconds(1);
    private static readonly IReadOnlyList<Difficulty> Difficulties = [Difficulty.Easy, Difficulty.Medium, Difficulty.Hard];

    [Inject] private StatsApiClient StatsApi { get; set; } = default!;
    [Inject] private ResultsApiClient ResultsApi { get; set; } = default!;

    private readonly MinesweeperGame _game = new(Random.Shared);

    /// <summary>The exact time: from the first dig to the last.</summary>
    private readonly Stopwatch _time = new();

    private Difficulty _difficulty = Difficulty.Easy;
    private bool _playing;
    private bool _flagging;
    private bool _isNewBest;

    /// <summary>Only redraws the time while a game runs.</summary>
    private CancellationTokenSource? _clockLoop;

    /// <summary>Null while loading (the stats bar shows a skeleton).</summary>
    private MinesweeperStatsDto? Stats { get; set; }

    private int ElapsedMs => (int)_time.Elapsed.TotalMilliseconds;

    private string ClockText => _game.IsOver ? TimeFormat.Tenths(ElapsedMs) : TimeFormat.MinutesSeconds(_time.Elapsed.TotalSeconds);

    private string BestText => Stats?.BestMs(_difficulty) is { } best ? TimeFormat.Tenths(best) : "–";

    private string ResultText => _game.Status == MinesweeperStatus.Won
        ? $"🎉 Cleared in {TimeFormat.Tenths(ElapsedMs)}{(_isNewBest ? " — new best!" : string.Empty)}"
        : "💥 Boom! That was a mine";

    protected override async Task OnInitializedAsync()
    {
        var mine = await LoadAsync(() => StatsApi.GetMineAsync());
        Stats = mine?.Minesweeper ?? MinesweeperStatsDto.Empty;
    }

    private void StartGame()
    {
        StopClock();
        _time.Reset();
        _game.Start(_difficulty);
        _flagging = false;
        _isNewBest = false;
        _playing = true;
    }

    private void BackToSetup()
    {
        StopClock();
        _playing = false;
    }

    private Task OnTapAsync(int cell)
    {
        if (!_flagging) return DigAsync(cell);

        ToggleFlag(cell);
        return Task.CompletedTask;
    }

    private void ToggleFlag(int cell) => _game.ToggleFlag(cell);

    private async Task DigAsync(int cell)
    {
        var isFirst = _game.Status == MinesweeperStatus.Ready;
        if (!_game.Dig(cell)) return;

        if (isFirst) StartClock();
        if (!_game.IsOver) return;

        StopClock();
        await RecordAsync();
    }

    private async Task RecordAsync()
    {
        await RunAsync(async () =>
        {
            var response = await ResultsApi.RecordAsync(ResultRequests.ForMinesweeper(_game, _time.Elapsed));
            Stats = response.Stats.Minesweeper;
            _isNewBest = response.IsPersonalBest;
            if (PassedMessages.For(response.Passed) is { } message) Snackbar.Add(message, Severity.Success);
        });
    }

    // ── Clock ────────────────────────────────────────────────

    private void StartClock()
    {
        _time.Restart();
        _clockLoop = new CancellationTokenSource();
        _ = RedrawClockAsync(_clockLoop.Token);
    }

    private void StopClock()
    {
        _time.Stop();
        _clockLoop?.Cancel();
        _clockLoop?.Dispose();
        _clockLoop = null;
    }

    private async Task RedrawClockAsync(CancellationToken token)
    {
        using var clock = new PeriodicTimer(ClockTick);
        try
        {
            while (await clock.WaitForNextTickAsync(token))
            {
                StateHasChanged();
            }
        }
        catch (OperationCanceledException)
        {
            // over, restarted or left the page
        }
    }

    // ── Text ─────────────────────────────────────────────────

    /// <summary>"8 × 8 · 10 mines".</summary>
    private static string SetupText(Difficulty difficulty)
    {
        var setup = MinesweeperRules.SetupFor(difficulty);
        return $"{setup.Columns} × {setup.Rows} · {setup.Mines} mines";
    }

    private static string AriaPressed(bool pressed) => pressed ? "true" : "false";

    public void Dispose()
    {
        StopClock();
        GC.SuppressFinalize(this);
    }
}
