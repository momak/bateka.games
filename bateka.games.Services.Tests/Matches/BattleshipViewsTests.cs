using bateka.games.Engine.Battleship;
using bateka.games.Services.Matches;
using bateka.games.Shared.Contracts.Matches;
using B = bateka.games.Services.Tests.TestData.BattleshipMatches;
using M = bateka.games.Services.Tests.TestData.Matches;
using P = bateka.games.Services.Tests.TestData.Players;

namespace bateka.games.Services.Tests.Matches;

/// <summary>The important ones: a player never learns where unsunk enemy ships are before the end.</summary>
public sealed class BattleshipViewsTests
{
    [Fact]
    public void While_placing_you_only_learn_that_the_other_is_ready()
    {
        var match = B.Placing();
        match.CreatorFleet = B.AnasFleet;

        var mine = BattleshipViews.For(match, M.Me)!;

        Assert.True(mine.OpponentPlaced);
        Assert.Null(mine.YourShips);
        Assert.Null(mine.OpponentSea);
        Assert.Empty(mine.OpponentShips);
    }

    [Fact]
    public void A_view_never_shows_an_enemy_ship_that_is_not_sunk()
    {
        // Ana misses; I hit her carrier once (0), sink her destroyer (40, 41) and miss
        var match = B.Playing(B.Water, 0, 40, 41, B.Water);

        var mine = BattleshipViews.For(match, M.Me)!;

        Assert.Equal(ShipKind.Destroyer, Assert.Single(mine.OpponentShips).Ship);
        int[] known = [0, 40, 41, B.Water];
        for (var cell = 0; cell < BattleshipRules.CellCount; cell++)
        {
            Assert.Equal(known.Contains(cell), mine.OpponentSea![cell] != SeaCell.Unknown);
        }

        // and Ana, who only missed, knows nothing but that
        var anas = BattleshipViews.For(match, M.Ana)!;
        Assert.Empty(anas.OpponentShips);
        Assert.Single(anas.OpponentSea!, cell => cell != SeaCell.Unknown);
    }

    [Fact]
    public void Each_player_sees_their_own_side_as_yours()
    {
        var match = B.Playing(50, B.Water);

        var anas = BattleshipViews.For(match, M.Ana)!;
        var mine = BattleshipViews.For(match, M.Me)!;

        Assert.Equal(0, anas.YourShips![0].Start);
        Assert.Equal(50, mine.YourShips![0].Start);
        Assert.Equal(SeaCell.Hit, anas.OpponentSea![50]);
        Assert.Equal(SeaCell.Hit, mine.YourSea![50]);
        Assert.Equal(BattleshipPlayer.You, anas.LastShot!.By);
        Assert.Equal(BattleshipPlayer.Opponent, mine.LastShot!.By);
    }

    [Fact]
    public void After_the_end_both_fleets_are_shown()
    {
        var match = B.Playing(B.Water);
        MatchEnding.Finish(match, M.Ana, MatchEndReason.Resigned, P.At(1));

        Assert.Equal(5, BattleshipViews.For(match, M.Me)!.OpponentShips.Count);
        Assert.Equal(5, BattleshipViews.For(match, M.Ana)!.OpponentShips.Count);
    }

    [Fact]
    public void Nobody_else_gets_a_view()
    {
        Assert.Null(BattleshipViews.For(B.Playing(), "eve"));
        Assert.Null(BattleshipViews.For(M.Playing([4]), M.Me));
    }
}
