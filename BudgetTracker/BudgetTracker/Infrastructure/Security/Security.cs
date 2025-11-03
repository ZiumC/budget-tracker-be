using Microsoft.AspNetCore.DataProtection;
using OtpNet;
using QRCoder;
using System.Security.Cryptography;
using System.Text;

namespace BudgetTracker.Infrastructure.Security
{
    public sealed class Security
    {
        private readonly IDataProtector _protector;

        public Security(IDataProtector protector)
        {
            _protector = protector;
        }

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

        public (byte[] keyBytes, string base32Secret) GenerateTotpSecret(int length = 20)
        {
            var key = KeyGeneration.GenerateRandomKey(length);
            var base32 = Base32Encoding.ToString(key);
            return (key, base32);
        }

        public string CreateOtpAuthUri(
            string issuer,
            string accountName,
            string base32Secret,
            int digits = 6,
            int period = 30,
            string algorithm = "SHA1")
        {
            var label = $"{issuer}:{accountName}";
            var uri = $"otpauth://totp/{Uri.EscapeDataString(label)}?" +
                $"secret={base32Secret}&" +
                $"issuer={Uri.EscapeDataString(issuer)}&" +
                $"digits={digits}&" +
                $"period={period}&" +
                $"algorithm={algorithm}";

            return uri;
        }

        public string ProtectTotpSecret(string base32Secret) => _protector.Protect(base32Secret);

        public string UnprotectTotpSecret(string protectedSecret) => _protector.Unprotect(protectedSecret);

        public bool VerifyTotp(string base32Secret, string code, int allowedWindow = 1)
        {
            var secretBytes = Base32Encoding.ToBytes(base32Secret);
            var totp = new Totp(secretBytes);
            var window = new VerificationWindow(allowedWindow, allowedWindow);
            return totp.VerifyTotp(code, out long timeStepMatched, window);
        }

        public byte[] GenerateTotpQrCodePng(string otpAuthUri, int pixelsPerModule = 6)
        {
            using var qr = new QRCodeGenerator();
            var qrData = qr.CreateQrCode(otpAuthUri, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrData);
            var png = qrCode.GetGraphic(pixelsPerModule);
            return png;
        }

        private static byte[] GetHash(string input)
        {
            using (HashAlgorithm algorithm = SHA256.Create())
                return algorithm.ComputeHash(Encoding.UTF8.GetBytes(input));
        }
    }
}
