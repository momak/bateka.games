using bateka.games.Engine.Battleship;
using bateka.games.Shared.Contracts.Matches;
using FluentValidation;

namespace bateka.games.Shared.Validation;

public sealed class PlaceFleetRequestValidator : AbstractValidator<PlaceFleetRequest>
{
    private const string NotAFleet = "Place all five ships on the board, without overlap.";

    public PlaceFleetRequestValidator()
    {
        RuleFor(x => x.Ships)
            .Must(ships => ships is not null && BattleshipFleet.From(ships) is not null)
            .WithMessage(NotAFleet);
    }
}
