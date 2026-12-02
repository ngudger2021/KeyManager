namespace KeyManager.Core.Vault;

public enum PasswordRating
{
    Empty,
    VeryWeak,
    Weak,
    Fair,
    Strong,
    Excellent,
}

/// <summary>Quick entropy-style estimate used for the master-password meter.</summary>
public static class PasswordStrength
{
    public static double EstimateBits(string password)
    {
        if (string.IsNullOrEmpty(password)) return 0;

        var pool = 0;
        if (password.Any(char.IsLower)) pool += 26;
        if (password.Any(char.IsUpper)) pool += 26;
        if (password.Any(char.IsDigit)) pool += 10;
        if (password.Any(c => !char.IsLetterOrDigit(c) && c < 128)) pool += 33;
        if (password.Any(c => c >= 128)) pool += 64;
        if (pool == 0) return 0;

        // Repeated characters and simple runs contribute much less than fresh ones.
        var effectiveLength = 0.0;
        for (var i = 0; i < password.Length; i++)
        {
            var weight = 1.0;
            if (i > 0 && password[i] == password[i - 1]) weight = 0.2;
            else if (i > 1 && password[i] - password[i - 1] == password[i - 1] - password[i - 2]
                     && Math.Abs(password[i] - password[i - 1]) == 1) weight = 0.3;
            effectiveLength += weight;
        }

        var bits = effectiveLength * Math.Log2(pool);
        if (CommonPasswords.Contains(password.ToLowerInvariant())) bits = Math.Min(bits, 10);
        return bits;
    }

    public static PasswordRating Rate(string password)
    {
        if (string.IsNullOrEmpty(password)) return PasswordRating.Empty;
        var bits = EstimateBits(password);
        return bits switch
        {
            < 28 => PasswordRating.VeryWeak,
            < 40 => PasswordRating.Weak,
            < 60 => PasswordRating.Fair,
            < 80 => PasswordRating.Strong,
            _ => PasswordRating.Excellent,
        };
    }

    private static readonly HashSet<string> CommonPasswords = new()
    {
        "password", "password1", "123456", "12345678", "123456789", "qwerty", "qwerty123", "letmein",
        "admin", "welcome", "iloveyou", "abc123", "monkey", "dragon", "football", "baseball",
    };
}
