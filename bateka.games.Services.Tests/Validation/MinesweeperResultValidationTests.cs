using bateka.games.Engine;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Results;
using bateka.games.Shared.Validation;

namespace bateka.games.Services.Tests.Validation;

public sealed class MinesweeperResultValidationTests
{
    private readonly RecordGameResultRequestValidator _validator = new();

    [Theory]
    [InlineData(GameOutcome.Win, true)]
    [InlineData(GameOutcome.Loss, true)]
    [InlineData(GameOutcome.Draw, false)]
    [InlineData(GameOutcome.Finished, false)]
    public void A_game_is_won_or_lost(GameOutcome outcome, bool valid)
    {
        var request = new RecordGameResultRequest
        {
            Game = GameKind.Minesweeper, Outcome = outcome, Difficulty = Difficulty.Easy, DurationMs = 42_300
        };

        Assert.Equal(valid, _validator.Validate(request).IsValid);
    }

    public static TheoryData<RecordGameResultRequest> Invalid =>
    [
        new RecordGameResultRequest { Game = GameKind.Minesweeper, Outcome = GameOutcome.Win, DurationMs = 1000 },
        new RecordGameResultRequest { Game = GameKind.Minesweeper, Outcome = GameOutcome.Win, Difficulty = Difficulty.Hard },
        new RecordGameResultRequest { Game = GameKind.Minesweeper, Outcome = GameOutcome.Win, Difficulty = Difficulty.Hard, DurationMs = -1 },
        new RecordGameResultRequest { Game = GameKind.Minesweeper, Outcome = GameOutcome.Win, Difficulty = Difficulty.Hard, DurationMs = 1000, Moves = 5 },
        new RecordGameResultRequest { Game = GameKind.Minesweeper, Outcome = GameOutcome.Win, Difficulty = Difficulty.Hard, DurationMs = 1000, Columns = 10 }
    ];

    [Theory]
    [MemberData(nameof(Invalid))]
    public void Missing_or_other_games_fields_are_refused(RecordGameResultRequest request)
    {
        Assert.False(_validator.Validate(request).IsValid);
    }
}
