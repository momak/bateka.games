using bateka.games.Engine;
using bateka.games.Shared.Contracts.Games;
using bateka.games.Shared.Contracts.Results;
using bateka.games.Shared.Validation;

namespace bateka.games.Services.Tests.Validation;

public sealed class DotsAndBoxesResultValidationTests
{
    private readonly RecordGameResultRequestValidator _validator = new();

    private static RecordGameResultRequest Game(GameOutcome outcome, int boxes, int size = 4) => new()
    {
        Game = GameKind.DotsAndBoxes,
        Outcome = outcome,
        Difficulty = Difficulty.Medium,
        Columns = size,
        Score = boxes
    };

    [Theory]
    [InlineData(GameOutcome.Win, 9, 4)]
    [InlineData(GameOutcome.Draw, 8, 4)]
    [InlineData(GameOutcome.Loss, 7, 4)]
    [InlineData(GameOutcome.Win, 5, 3)]
    [InlineData(GameOutcome.Loss, 12, 5)]
    [InlineData(GameOutcome.Win, 25, 5)]
    public void A_score_with_the_matching_outcome_is_valid(GameOutcome outcome, int boxes, int size)
    {
        Assert.True(_validator.Validate(Game(outcome, boxes, size)).IsValid);
    }

    public static TheoryData<RecordGameResultRequest> Invalid =>
    [
        // the outcome must follow from the boxes
        Game(GameOutcome.Win, 8),
        Game(GameOutcome.Draw, 5, size: 3),
        Game(GameOutcome.Loss, 9),
        // more boxes than the board has, or fewer than none
        Game(GameOutcome.Win, 17),
        Game(GameOutcome.Loss, -1),
        // sizes the game doesn't offer
        Game(GameOutcome.Win, 20, size: 6),
        Game(GameOutcome.Loss, 1, size: 2),
        // size, score and difficulty are required
        new RecordGameResultRequest { Game = GameKind.DotsAndBoxes, Outcome = GameOutcome.Win, Difficulty = Difficulty.Hard, Score = 9 },
        new RecordGameResultRequest { Game = GameKind.DotsAndBoxes, Outcome = GameOutcome.Win, Difficulty = Difficulty.Hard, Columns = 4 },
        new RecordGameResultRequest { Game = GameKind.DotsAndBoxes, Outcome = GameOutcome.Win, Columns = 4, Score = 9 },
        // other games' fields
        new RecordGameResultRequest { Game = GameKind.DotsAndBoxes, Outcome = GameOutcome.Win, Difficulty = Difficulty.Hard, Columns = 4, Score = 9, Moves = 12 },
        new RecordGameResultRequest { Game = GameKind.DotsAndBoxes, Outcome = GameOutcome.Win, Difficulty = Difficulty.Hard, Columns = 4, Score = 9, Colours = 6 },
        new RecordGameResultRequest { Game = GameKind.DotsAndBoxes, Outcome = GameOutcome.Finished, Difficulty = Difficulty.Hard, Columns = 4, Score = 9 }
    ];

    [Theory]
    [MemberData(nameof(Invalid))]
    public void Results_that_cant_come_from_the_game_are_refused(RecordGameResultRequest request)
    {
        Assert.False(_validator.Validate(request).IsValid);
    }

    [Fact]
    public void Columns_is_still_refused_on_games_without_a_board_size()
    {
        Assert.False(_validator.Validate(new RecordGameResultRequest
        {
            Game = GameKind.ConnectFour, Outcome = GameOutcome.Win, Difficulty = Difficulty.Hard, Moves = 10, Columns = 4
        }).IsValid);
    }
}
