using bateka.games.Engine;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Results;
using bateka.games.Shared.Validation;

namespace bateka.games.Services.Tests.Validation;

public sealed class BattleshipResultValidationTests
{
    private readonly RecordGameResultRequestValidator _validator = new();

    [Theory]
    [InlineData(GameOutcome.Win, 17, true)]
    [InlineData(GameOutcome.Win, 100, true)]
    [InlineData(GameOutcome.Win, 16, false)]   // fewer shots than ship cells
    [InlineData(GameOutcome.Win, 101, false)]
    [InlineData(GameOutcome.Loss, 1, true)]
    [InlineData(GameOutcome.Loss, 99, true)]
    [InlineData(GameOutcome.Loss, 0, false)]   // you shoot first
    [InlineData(GameOutcome.Loss, 100, false)] // that would have sunk everything
    [InlineData(GameOutcome.Draw, 50, false)]
    [InlineData(GameOutcome.Finished, 50, false)]
    public void Shots_must_fit_the_outcome(GameOutcome outcome, int shots, bool valid)
    {
        var request = new RecordGameResultRequest
        {
            Game = GameKind.Battleship, Outcome = outcome, Difficulty = Difficulty.Medium, Moves = shots
        };

        Assert.Equal(valid, _validator.Validate(request).IsValid);
    }

    public static TheoryData<RecordGameResultRequest> Invalid =>
    [
        new RecordGameResultRequest { Game = GameKind.Battleship, Outcome = GameOutcome.Win, Moves = 50 },
        new RecordGameResultRequest { Game = GameKind.Battleship, Outcome = GameOutcome.Win, Difficulty = Difficulty.Hard },
        new RecordGameResultRequest { Game = GameKind.Battleship, Outcome = GameOutcome.Win, Difficulty = Difficulty.Hard, Moves = 50, Score = 5 },
        new RecordGameResultRequest { Game = GameKind.Battleship, Outcome = GameOutcome.Win, Difficulty = Difficulty.Hard, Moves = 50, Columns = 10 },
        new RecordGameResultRequest { Game = GameKind.Battleship, Outcome = GameOutcome.Win, Difficulty = Difficulty.Hard, Moves = 50, DurationMs = 1000 }
    ];

    [Theory]
    [MemberData(nameof(Invalid))]
    public void Missing_or_other_games_fields_are_refused(RecordGameResultRequest request)
    {
        Assert.False(_validator.Validate(request).IsValid);
    }
}
