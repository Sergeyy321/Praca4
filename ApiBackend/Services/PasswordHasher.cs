using System.Security.Cryptography;

namespace ApiBackend.Services;

public static class PasswordHasher
{
    public static string Hash(string password)
    {
        using var rng = RandomNumberGenerator.Create();
        var salt = new byte[16];
        rng.GetBytes(salt);

        var derived = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        var result = new byte[1 + salt.Length + derived.Length];
        result[0] = 0x01; // version
        Buffer.BlockCopy(salt, 0, result, 1, salt.Length);
        Buffer.BlockCopy(derived, 0, result, 1 + salt.Length, derived.Length);
        return Convert.ToBase64String(result);
    }

    public static bool Verify(string hash, string password)
    {
        var data = Convert.FromBase64String(hash);
        if (data[0] != 0x01) return false;
        var salt = new byte[16];
        Buffer.BlockCopy(data, 1, salt, 0, 16);
        var stored = new byte[data.Length - 1 - 16];
        Buffer.BlockCopy(data, 1 + 16, stored, 0, stored.Length);
        var derived = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, stored.Length);
        return CryptographicOperations.FixedTimeEquals(derived, stored);
    }
}
