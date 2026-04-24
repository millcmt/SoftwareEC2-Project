using System.Security.Cryptography;
using System.Text;

namespace BnsBankingApp.Utilities
{
    public static class PasswordGenerator
    {
        public static string GenerateTemporaryPassword(int length = 10)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789@#$!";
            var bytes = new byte[length];
            RandomNumberGenerator.Fill(bytes);

            var sb = new StringBuilder();
            foreach (var b in bytes)
            {
                sb.Append(chars[b % chars.Length]);
            }

            sb.Append("1!");
            return sb.ToString();
        }
    }
}