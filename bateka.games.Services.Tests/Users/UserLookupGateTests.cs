using bateka.games.Services.Users;

namespace bateka.games.Services.Tests.Users;

public sealed class UserLookupGateTests
{
    private const string Ana = "ana-id";
    private const string Bo = "bo-id";

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void The_same_id_isnt_asked_about_again_right_away(bool answered)
    {
        var gate = new UserLookupGate(TimeProvider.System);
        Assert.True(gate.MayAsk([Ana]));

        gate.Asked([Ana], answered);

        Assert.False(gate.MayAsk([Ana]));
    }

    [Fact]
    public void A_new_id_doesnt_have_to_wait()
    {
        var gate = new UserLookupGate(TimeProvider.System);
        gate.Asked([Ana], answered: true);

        Assert.True(gate.MayAsk([Ana, Bo]));
    }
}
