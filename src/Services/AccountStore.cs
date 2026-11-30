using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using NerdDinner.Models;

namespace NerdDinner.Services;

public static class AccountStore
{
    public static async Task<bool> Register(NerdDinnerContext db, string userName, string password)
    {
        if (string.IsNullOrWhiteSpace(userName) || password.Length < 6) return false;
        if (await db.UserAccounts.AnyAsync(a => a.UserName == userName)) return false;

        var salt = RandomNumberGenerator.GetBytes(32);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        db.UserAccounts.Add(new UserAccount { UserName = userName, PasswordHash = hash, PasswordSalt = salt });
        await db.SaveChangesAsync();
        return true;
    }

    public static async Task<bool> Validate(NerdDinnerContext db, string userName, string password)
    {
        var account = await db.UserAccounts.FirstOrDefaultAsync(a => a.UserName == userName);
        if (account is null) return false;
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, account.PasswordSalt, 100_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(actual, account.PasswordHash);
    }
}
