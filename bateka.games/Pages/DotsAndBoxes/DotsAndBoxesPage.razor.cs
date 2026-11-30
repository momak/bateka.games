using bateka.games.Engine;
using bateka.games.Engine.DotsAndBoxes;
using bateka.games.Presentation;
using bateka.games.Services;
using bateka.games.Shared.Contracts.Stats;
using Bateka.UI.Components.Common;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace bateka.games.Pages.DotsAndBoxes;

/// <summary>
/// Dots and Boxes against the computer. Rules and AI are in <see cref="DotsAndBoxesGame"/>; this page
/// draws the board, plays the computer's lines one by one (it keeps the turn after closing a box), and
/// sends the result once at the end.
/// </summary>
public partial class DotsAndBoxesPage : BusyComponentBase
{
    /// <summary>The pause before each computer line, so a run of captured boxes can be followed.</summary>
    private const int ComputerLineMs = 450;

    private static readonly IReadOnlyList<Difficulty> Difficulties = [Difficulty.Easy, Difficulty.Medium, Difficulty.Hard];

    [Inject] private StatsApiClient StatsApi { get; set; } = default!;
    [Inject] private ResultsApiClient ResultsApi { get; set; } = default!;

    private readonly DotsAndBoxesGame _game = new(new DotsAndBoxesAi(Random.Shared));

    private int _size = DotsAndBoxesRules.DefaultSize;
    private Difficulty _difficulty = Difficulty.Medium;
    private bool _playing;

    /// <summary>True while the computer draws its lines — the board and buttons wait.</summary>
    private bool _computerPlaying;

    /// <summary>Bumped by New Game / Change Board, so a computer turn still running stops.</summary>
    private int _gameNumber;

    /// <summary>Null while loading (the stats bar shows a skeleton).</summary>
    private DotsAndBoxesStatsDto? Stats { get; set; }

    private bool CanDraw => _playing && !_computerPlaying && !_game.IsOver && !_game.IsAiTurn;

    private string StatusMessage => _game.Result switch
    {
        DotsAndBoxesResult.OneWins => $"🎉 You win {_game.YourScore}–{_game.ComputerScore}!",
        DotsAndBoxesResult.TwoWins => $"🤖 The computer wins {_game.ComputerScore}–{_game.YourScore}",
        DotsAndBoxesResult.Draw => $"🤝 A draw, {_game.YourScore}–{_game.ComputerScore}",
        _ when _game.IsAiTurn || _computerPlaying => "Computer is drawing…",
        _ => "Your turn — draw a line"
    };

    private Color StatusColor => _game.Result switch
    {
        DotsAndBoxesResult.OneWins => Color.Success,
        DotsAndBoxesResult.TwoWins => Color.Error,
        DotsAndBoxesResult.Draw => Color.Warning,
        _ => Color.Default
    };

    protected override async Task OnInitializedAsync()
    {
        var mine = await LoadAsync(() => StatsApi.GetMineAsync());
        Stats = mine?.DotsAndBoxes ?? DotsAndBoxesStatsDto.Empty;
    }

    private void StartGame()
    {
        _gameNumber++;
        _game.Start(_size, _difficulty);
        _playing = true;
    }

    private void BackToSetup()
    {
        _gameNumber++;
        _playing = false;
    }

    private async Task OnLineAsync(int line)
    {
        if (!CanDraw || !_game.Draw(line)) return;

        if (_game.IsAiTurn) await PlayComputerAsync();
        if (_game.IsOver) await RecordAsync();
    }

    /// <summary>The computer's whole turn: one line at a time, with a pause before each.</summary>
    private async Task PlayComputerAsync()
    {
        var game = _gameNumber;
        _computerPlaying = true;
        try
        {
            while (_game.IsAiTurn)
            {
                StateHasChanged();
                await Task.Delay(ComputerLineMs);
                if (game != _gameNumber) return; // a new game was started meanwhile

                _game.AiMove();
            }
        }
        finally
        {
            _computerPlaying = false;
        }
    }

    private async Task RecordAsync()
    {
        await RunAsync(async () =>
        {
            var response = await ResultsApi.RecordAsync(ResultRequests.ForDotsAndBoxes(_game));
            Stats = response.Stats.DotsAndBoxes;
            if (PassedMessages.For(response.Passed) is { } message) Snackbar.Add(message, Severity.Success);
        });
    }
}
