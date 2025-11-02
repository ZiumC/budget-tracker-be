using System.Security.Cryptography;
using System.Text;

namespace BudgetTracker.Infrastructure.Security
{
    public sealed class Security
    {

        public static string GeneratePassword()
        {
            const string baseCharacters = "abcdefghijklmnouprstwxyz0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            Random random = new Random();
            return new string(Enumerable.Repeat(baseCharacters, 12)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string GenerateChallangeCode()
        {
            const string baseCharacters = "0123456789";
            Random random = new Random();
            return new string(Enumerable.Repeat(baseCharacters, 9)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static string GenerateSalt()
        {
            string result = "";
            const string baseCharacters = "abcdefghijklmnouprstwxyz0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            for (int i = 0; i < new Random().Next(10, 20); i++)
            {
                Random random = new Random();
                char c = baseCharacters[random.Next(baseCharacters.Length)];
                result = result + c;
            }

            return result;
        }

        public static string HashPassword(string password, string passwordSalt, string passwordPepper)
        {
            string passwordToHash = $"{passwordPepper}{password}{passwordSalt}";

            StringBuilder sb = new StringBuilder();
            foreach (byte b in GetHash(passwordToHash))
            {
                sb.Append(b.ToString("X2"));
            }

            return sb.ToString();
        }

        private static byte[] GetHash(string input)
        {
            using (HashAlgorithm algorithm = SHA256.Create())
                return algorithm.ComputeHash(Encoding.UTF8.GetBytes(input));
        }
    }
}
