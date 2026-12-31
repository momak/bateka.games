using bateka.games.Engine;
using bateka.games.Engine.Battleship;
using bateka.games.Presentation;
using bateka.games.Services;
using bateka.games.Shared.Contracts.Stats;
using Bateka.UI.Components.Common;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace bateka.games.Pages.Battleship;

/// <summary>
/// Battleship against the computer: place the fleet, then shoot in turns. Rules and AI are in
/// <see cref="BattleshipGame"/>; this page draws both seas, plays the computer's shots one by one
/// (it shoots again after a hit) and sends the result once at the end.
/// </summary>
public partial class BattleshipPage : BusyComponentBase, IDisposable
{
    /// <summary>The pause before each computer shot, so a run of hits can be followed.</summary>
    private const int ComputerShotMs = 800;

    private const string SetupHelp = "Tap a ship to pick it up, then tap where it should go. Tap it again to turn it.";
    private const string NoRoomToTurn = "No room to turn it there — move it first.";
    private const string InTheWay = "Another ship is in the way.";

    private static readonly IReadOnlyList<Difficulty> Difficulties = [Difficulty.Easy, Difficulty.Medium, Difficulty.Hard];

    [Inject] private StatsApiClient StatsApi { get; set; } = default!;
    [Inject] private ResultsApiClient ResultsApi { get; set; } = default!;

    private readonly BattleshipGame _game = new(new BattleshipAi(Random.Shared), Random.Shared);

    /// <summary>The layout being edited; the game plays with a copy.</summary>
    private BattleshipFleet _fleet = BattleshipFleet.CreateRandom(Random.Shared);
    private ShipKind? _selected;

    /// <summary>Why the last tap did nothing; null shows the help text.</summary>
    private string? _hint;

    private Difficulty _difficulty = Difficulty.Medium;
    private bool _playing;

    /// <summary>True while the computer shoots — the board and buttons wait.</summary>
    private bool _computerPlaying;

    /// <summary>Set when the user leaves the page, so a computer turn still running stops.</summary>
    private bool _left;

    /// <summary>Null while loading (the stats bar shows a skeleton).</summary>
    private BattleshipStatsDto? Stats { get; set; }

    private bool CanFire => _playing && !_computerPlaying && !_game.IsOver && !_game.IsAiTurn;

    /// <summary>Their ships that went down; after the game, the ones you didn't find too.</summary>
    private IReadOnlyList<ShipPlacement> EnemyShips =>
        _game.EnemySea.Fleet.Ships.Where(ship => _game.IsOver || _game.EnemySea.IsSunk(ship.Ship)).ToList();

    private string StatusMessage => _game switch
    {
        { Winner: BattleshipPlayer.You } => $"🎉 You win in {_game.YourShots} shots!",
        { Winner: BattleshipPlayer.Computer } => "🤖 The computer sank your fleet",
        { LastShot: { } shot } => BattleshipText.Shot(shot),
        _ => "Your turn — tap a cell to shoot"
    };

    private Color StatusColor => _game.Winner switch
    {
        BattleshipPlayer.You => Color.Success,
        BattleshipPlayer.Computer => Color.Error,
        _ => Color.Default
    };

    protected override async Task OnInitializedAsync()
    {
        var mine = await LoadAsync(() => StatsApi.GetMineAsync());
        Stats = mine?.Battleship ?? BattleshipStatsDto.Empty;
    }

    // ── Placing the fleet ────────────────────────────────────

    /// <summary>On a ship: pick it up, or turn it when it's already picked. On water: move the picked ship there.</summary>
    private void OnSetupCell(int cell)
    {
        _hint = null;

        if (_fleet.ShipAt(cell) is { } ship && ship != _selected)
        {
            _selected = ship;
        }
        else if (_selected is { } selected)
        {
            if (_fleet.ShipAt(cell) == selected) RotateSelected();
            else if (!_fleet.TryMove(selected, cell)) _hint = InTheWay;
        }
    }

    private void RotateSelected()
    {
        if (_selected is not { } ship) return;

        _hint = _fleet.TryRotate(ship) ? null : NoRoomToTurn;
    }

    private void ShuffleFleet()
    {
        _fleet = BattleshipFleet.CreateRandom(Random.Shared);
        _selected = null;
        _hint = null;
    }

    // ── Playing ──────────────────────────────────────────────

    private void StartGame()
    {
        _selected = null;
        _hint = null;
        _game.Start(_fleet, _difficulty);
        _playing = true;
    }

    private void BackToSetup() => _playing = false;

    private int LastCellOf(BattleshipPlayer player) =>
        _game.LastShot is { } shot && shot.By == player ? shot.Cell : -1;

    private async Task OnFireAsync(int cell)
    {
        if (!CanFire || !_game.Fire(cell)) return;

        if (_game.IsAiTurn) await PlayComputerAsync();
        if (_game.IsOver) await RecordAsync();
    }

    /// <summary>The computer's whole turn: one shot at a time, with a pause before each.</summary>
    private async Task PlayComputerAsync()
    {
        _computerPlaying = true;
        try
        {
            while (_game.IsAiTurn)
            {
                StateHasChanged();
                await Task.Delay(ComputerShotMs);
                if (_left) return;

                _game.AiFire();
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
            var response = await ResultsApi.RecordAsync(ResultRequests.ForBattleship(_game));
            Stats = response.Stats.Battleship;
            if (PassedMessages.For(response.Passed) is { } message) Snackbar.Add(message, Severity.Success);
        });
    }

    public void Dispose()
    {
        _left = true;
        GC.SuppressFinalize(this);
    }
}
