using System.Security.Cryptography;
using System.Text;

namespace KeyManager.Core.Secrets;

/// <summary>One-off secret generation: passwords, passphrases, raw AES keys, UUIDs.</summary>
public static class SecretGenerator
{
    public const string PasswordCharsLower = "abcdefghijklmnopqrstuvwxyz";
    public const string PasswordCharsUpper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    public const string PasswordCharsDigits = "0123456789";
    public const string PasswordCharsSymbols = "!@#$%^&*()-_=+[]{}<>?";

    public static string Password(int length, bool includeSymbols = true)
    {
        if (length < 4) throw new ArgumentException("Password length must be at least 4.");
        var lower = PasswordCharsLower;
        var upper = PasswordCharsUpper;
        var digits = PasswordCharsDigits;
        var symbols = includeSymbols ? PasswordCharsSymbols : "";
        var all = lower + upper + digits + symbols;

        // One character from each mandatory class, remainder random from the combined pool, then shuffle.
        var chars = new List<char>
        {
            Pick(lower),
            Pick(upper),
            Pick(digits),
        };
        if (includeSymbols) chars.Add(Pick(symbols));
        while (chars.Count < length) chars.Add(Pick(all));
        Shuffle(chars);
        return new string(chars.ToArray());
    }

    /// <summary>Approximate entropy of a passphrase with the given number of words from the built-in list.</summary>
    public static double PassphraseEntropyBits(int words) => words * Math.Log2(WordList.Distinct().Count());

    public static string Passphrase(int words = 8)
    {
        if (words < 2) throw new ArgumentException("Passphrases need at least 2 words.");
        var list = new List<string>();
        for (var i = 0; i < words; i++) list.Add(UniqueWords[RandomNumberGenerator.GetInt32(0, UniqueWords.Length)]);
        return string.Join("-", list);
    }

    public static string Aes256KeyBase64() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

    public static string Aes256KeyHex() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();

    public static string Uuid() => Guid.NewGuid().ToString();

    private static char Pick(string set) => set[RandomNumberGenerator.GetInt32(0, set.Length)];

    private static void Shuffle(List<char> list)
    {
        for (var i = list.Count - 1; i > 0; i--)
        {
            var j = RandomNumberGenerator.GetInt32(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    private static string[]? _unique;

    private static string[] UniqueWords => _unique ??= WordList.Distinct().ToArray();

    private static readonly string[] WordList =
    {
        "anchor", "bishop", "canvas", "dagger", "eagle", "falcon", "granite", "harbor", "island", "jasmine",
        "kettle", "lantern", "marble", "nebula", "orchid", "pepper", "quartz", "ribbon", "summit", "tundra",
        "umbrella", "violet", "walnut", "xenon", "yonder", "zephyr", "amber", "bridge", "copper", "delta",
        "ember", "foggy", "glacier", "hunter", "iodine", "jagged", "kernel", "lagoon", "meadow", "noble",
        "onyx", "paddle", "quiver", "rustic", "saddle", "timber", "unfold", "vessel", "whisper", "yellow",
        "zodiac", "alpine", "breeze", "cobalt", "dune", "eclipse", "fjord", "geyser", "holly", "ivory",
        "juniper", "krypton", "lunar", "mosaic", "nectar", "opaline", "plateau", "quartz", "ridge", "sequoia",
        "topaz", "ultra", "vista", "willow", "xerox", "yacht", "zinc", "aurora", "basalt", "cinder",
        "drifter", "estuary", "flint", "grove", "haven", "inlet", "jester", "kelp", "lumen", "marlin",
        "north", "oracle", "pingo", "quail", "reef", "sleet", "talon", "umber", "vault", "wander",
    };
}
