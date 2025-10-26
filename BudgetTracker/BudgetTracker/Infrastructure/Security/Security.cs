using System.Security.Cryptography;
using System.Text;

namespace BudgetTracker.Infrastructure.Security
{
    public sealed class Security
    {
        public static string GenerateSalt()
        {
            string result = "";
            string base_chars = "abcdefghijklmnouprstwxyz0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            for (int i = 0; i < new Random().Next(10, 20); i++)
            {
                Random random = new Random();
                char c = base_chars[random.Next(base_chars.Length)];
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
