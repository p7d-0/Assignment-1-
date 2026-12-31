using System;
using System.Security.Cryptography;
public static class Security
{
    private const int Iterations = 10000;
    private static byte[] Derive(string password, byte[] salt, int n)
    {
        using (Rfc2898DeriveBytes k = new Rfc2898DeriveBytes(password, salt, n)) { return k.GetBytes(20); }
    }
    public static string HashPassword(string password)
    {
        byte[] salt = new byte[16];
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider()) { rng.GetBytes(salt); }
        return Iterations + "." + Convert.ToBase64String(salt) + "." + Convert.ToBase64String(Derive(password, salt, Iterations));
    }
    public static bool VerifyPassword(string password, string stored)
    {
        string[] p = (stored ?? "").Split('.');
        if (p.Length != 3) { return false; }
        byte[] expected = Convert.FromBase64String(p[2]);
        byte[] actual = Derive(password, Convert.FromBase64String(p[1]), int.Parse(p[0]));
        int diff = expected.Length ^ actual.Length;
        for (int i = 0; i < expected.Length && i < actual.Length; i++) { diff |= expected[i] ^ actual[i]; }
        return diff == 0;
    }
}
