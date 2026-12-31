using bateka.games.Engine.Battleship;
using bateka.games.Shared.Contracts.Matches;
using Microsoft.AspNetCore.Components;

namespace bateka.games.Components.Matches;

/// <summary>
/// The board part of an online Battleship match. It only draws what the server sent
/// (<see cref="BattleshipViewDto"/>); the page does the calls. Give it the match id as @key, so a
/// rematch starts with a new fleet.
/// </summary>
public partial class BattleshipMatch
{
    [Parameter, EditorRequired] public MatchDto Match { get; set; } = default!;

    [Parameter, EditorRequired] public BattleshipViewDto View { get; set; } = default!;

    /// <summary>The other player's name.</summary>
    [Parameter, EditorRequired] public string OpponentName { get; set; } = string.Empty;

    [Parameter] public bool CanFire { get; set; }

    /// <summary>Any call of the page is running: the fleet and its button wait.</summary>
    [Parameter] public bool Busy { get; set; }

    /// <summary>The fleet is being sent: the button shows it.</summary>
    [Parameter] public bool Placing { get; set; }

    [Parameter] public EventCallback<IReadOnlyList<ShipPlacement>> OnPlace { get; set; }

    [Parameter] public EventCallback<int> OnFire { get; set; }

    /// <summary>The layout being edited. It lives here, so a live update (they are ready) doesn't reset it.</summary>
    private readonly BattleshipFleet _fleet = BattleshipFleet.CreateRandom(Random.Shared);

    private Task PlaceAsync() => OnPlace.InvokeAsync(_fleet.Ships);
}
