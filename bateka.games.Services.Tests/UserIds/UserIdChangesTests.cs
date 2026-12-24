using bateka.games.Services.UserIds;

namespace bateka.games.Services.Tests.UserIds;

public sealed class UserIdChangesTests
{
    private static readonly AuthUser Ana = new(Guid.Parse("11111111-1111-1111-1111-111111111111"), "ana");

    [Fact]
    public void A_username_becomes_the_users_id()
    {
        var change = Assert.Single(UserIdChanges.For(["ana"], [Ana]));

        Assert.Equal(new UserIdChange("ana", Ana.Id.ToString(), IsMoved: true), change);
    }

    [Fact]
    public void Usernames_match_in_any_case() =>
        Assert.Equal(Ana.Id.ToString(), Assert.Single(UserIdChanges.For(["ANA"], [Ana])).To);

    [Fact]
    public void A_deleted_users_name_is_set_aside()
    {
        var change = Assert.Single(UserIdChanges.For(["bo"], [Ana]));

        Assert.Equal(new UserIdChange("bo", "former:bo", IsMoved: false), change);
    }

    [Fact]
    public void Ids_and_former_names_are_left_alone() =>
        Assert.Empty(UserIdChanges.For([Ana.Id.ToString(), "former:ana"], [Ana]));

    [Fact]
    public void Of_two_spellings_only_the_one_from_auth_gets_the_id()
    {
        var changes = UserIdChanges.For(["ANA", "ana"], [Ana]);

        Assert.Equal(2, changes.Count);
        Assert.Equal("ana", Assert.Single(changes, change => change.IsMoved).From);
        Assert.Equal("former:ANA", Assert.Single(changes, change => !change.IsMoved).To);
    }
}
