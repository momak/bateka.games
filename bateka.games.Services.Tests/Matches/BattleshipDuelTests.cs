using bateka.games.Services.Matches;
using bateka.games.Shared.Contracts.Matches;
using bateka.games.Shared.Matches;
using B = bateka.games.Services.Tests.TestData.BattleshipMatches;
using M = bateka.games.Services.Tests.TestData.Matches;
using P = bateka.games.Services.Tests.TestData.Players;

namespace bateka.games.Services.Tests.Matches;

public sealed class BattleshipDuelTests
{
    [Fact]
    public void There_is_no_duel_until_both_fleets_are_placed()
    {
        var match = B.Placing();
        Assert.Null(BattleshipDuel.For(match));

        match.CreatorFleet = B.AnasFleet;
        Assert.Null(BattleshipDuel.For(match));

        match.OpponentFleet = B.MyFleet;
        Assert.NotNull(BattleshipDuel.For(match));
    }

    [Fact]
    public void A_hit_shoots_again_and_a_miss_passes_the_turn()
    {
        Assert.Equal(M.Ana, MatchPlayers.ToMove(B.Playing()));
        Assert.Equal(M.Ana, MatchPlayers.ToMove(B.Playing(50)));
        Assert.Equal(M.Me, MatchPlayers.ToMove(B.Playing(50, B.Water)));
        Assert.Equal(M.Me, MatchPlayers.ToMove(B.Playing(50, B.Water, 0)));
    }

    [Fact]
    public void Whoever_moves_first_shoots_at_the_other_fleet()
    {
        var match = B.Playing(0);
        match.FirstPlayerId = M.Me;

        // 0 is a ship of Ana's: I hit and go on
        Assert.Equal(M.Me, MatchPlayers.ToMove(match));
    }

    [Fact]
    public void Shots_are_checked()
    {
        var match = B.Playing(50);

        Assert.Equal(MatchMoveCheck.Ok, MatchReferee.Check(match, 51));
        Assert.Equal(MatchMoveCheck.Taken, MatchReferee.Check(match, 50));
        Assert.Equal(MatchMoveCheck.OffTheBoard, MatchReferee.Check(match, 100));
        Assert.Equal(MatchMoveCheck.OffTheBoard, MatchReferee.Check(match, -1));
    }

    [Fact]
    public void Sinking_the_whole_fleet_wins()
    {
        int[] all = [.. B.AnasShipCells.Select(cell => cell + 50)];

        Assert.Null(MatchReferee.Outcome(B.Playing(all[..^1])).Winner);

        var match = B.Playing(all);
        Assert.Equal(MatchSide.First, MatchReferee.Outcome(match).Winner);
        Assert.Equal(MatchMoveCheck.GameOver, MatchReferee.Check(match, B.Water));
    }

    [Fact]
    public void The_one_who_placed_in_time_wins_when_the_other_did_not()
    {
        var match = B.Placing();
        match.OpponentFleet = B.MyFleet;

        Assert.False(MatchTimeouts.Apply(match, P.At(0)));
        Assert.True(MatchTimeouts.Apply(match, P.At(1)));

        Assert.Equal(MatchStatus.Finished, match.Status);
        Assert.Equal(MatchEndReason.TimedOut, match.EndReason);
        Assert.Equal(M.Me, match.WinnerId);
    }

    [Fact]
    public void Nobody_loses_when_nobody_placed_a_fleet()
    {
        var match = B.Placing();

        Assert.True(MatchTimeouts.Apply(match, P.At(1)));

        Assert.Equal(MatchStatus.Cancelled, match.Status);
        Assert.Equal(MatchEndReason.FleetsNotPlaced, match.EndReason);
        Assert.Null(match.WinnerId);
        Assert.Null(match.MoveDeadline);
    }
}
