using bateka.games.Services.UserIds;
using bateka.games.Services.Users;

namespace bateka.games.Services.Tests.Users;

public sealed class PlayerNamesTests
{
    private const string Ana = "11111111-1111-1111-1111-111111111111";
    private const string Bo = "22222222-2222-2222-2222-222222222222";
    private const string Deleted = "44444444-4444-4444-4444-444444445d6e";

    private static readonly PlayerNames Names = new([new AuthUser(Guid.Parse(Ana), "ana"), new AuthUser(Guid.Parse(Bo), "Bo")]);

    [Fact]
    public void A_user_has_their_username() => Assert.Equal("ana", Names.Of(Ana));

    [Fact]
    public void A_name_leads_to_the_user_in_any_case() => Assert.Equal(Bo, Names.IdOf("BO"));

    [Theory]
    [InlineData(Deleted)]
    [InlineData("former:carl")]
    public void A_deleted_user_always_has_the_same_nickname(string id)
    {
        Assert.Equal(Nicknames.For(id), Names.Of(id));
        Assert.False(Names.IsCurrent(id));
    }

    [Fact]
    public void A_nickname_cant_be_invited() => Assert.Null(Names.IdOf(Names.Of(Deleted)));

    // fixed on purpose: a changed word list would rename everyone who's gone
    [Fact]
    public void The_nickname_survives_a_restart() => Assert.Equal("Wandering Koala", Nicknames.For(Deleted));
}
