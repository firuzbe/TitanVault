using OtpNet;
using System;

namespace TitanVault.Core.Totp
{
    public static class TotpManager
    {
        public static string GenerateSecret() => Base32Encoding.ToString(KeyGeneration.GenerateRandomKey(20));

        public static string GenerateTotp(string secret)
        {
            var key = Base32Encoding.ToBytes(secret);
            var totp = new OtpNet.Totp(key); // полное имя, чтобы избежать конфликта
            return totp.ComputeTotp();
        }

        public static bool VerifyTotp(string secret, string code)
        {
            var key = Base32Encoding.ToBytes(secret);
            var totp = new OtpNet.Totp(key);
            return totp.VerifyTotp(code, out _);
        }
    }
}