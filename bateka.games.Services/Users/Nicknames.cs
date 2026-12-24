using System.Security.Cryptography;
using System.Text;

namespace bateka.games.Services.Users;

/// <summary>A name for a player who isn't in Bateka.Auth any more: "Vanished Walrus". The same id always gets the same one.</summary>
public static class Nicknames
{
    private static readonly string[] Moods =
    [
        "Vanished", "Retired", "Runaway", "Forgotten", "Wandering", "Invisible", "Mysterious", "Sleepy",
        "Escaped", "Legendary", "Undercover", "Absent", "Drifting", "Hibernating", "Phantom", "Lost"
    ];

    private static readonly string[] Animals =
    [
        "Walrus", "Penguin", "Llama", "Octopus", "Badger", "Flamingo", "Hedgehog", "Platypus",
        "Raccoon", "Otter", "Pelican", "Armadillo", "Sloth", "Wombat", "Moose", "Gecko",
        "Lemur", "Narwhal", "Capybara", "Puffin", "Yak", "Meerkat", "Toucan", "Beaver",
        "Koala", "Lobster", "Ostrich", "Hamster", "Iguana", "Donkey", "Turtle", "Goose"
    ];

    public static string For(string userId)
    {
        // not GetHashCode: that one differs after every restart
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(userId));
        return $"{Moods[hash[0] % Moods.Length]} {Animals[hash[1] % Animals.Length]}";
    }
}
