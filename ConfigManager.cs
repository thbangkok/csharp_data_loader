using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace TextLoader
{
    internal static class ConfigManager
    {
        private static readonly string ConfigPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "loader.config");

        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("TextLoader_v1");

        public static string Encrypt(string plainText)
        {
            byte[] plain = Encoding.UTF8.GetBytes(plainText);
            byte[] cipher = ProtectedData.Protect(plain, Entropy, DataProtectionScope.LocalMachine);
            return Convert.ToBase64String(cipher);
        }

        public static string Decrypt(string cipherBase64)
        {
            byte[] cipher = Convert.FromBase64String(cipherBase64);
            byte[] plain = ProtectedData.Unprotect(cipher, Entropy, DataProtectionScope.LocalMachine);
            return Encoding.UTF8.GetString(plain);
        }

        public static void SaveConnectionString(string connectionString)
        {
            File.WriteAllText(ConfigPath, Encrypt(connectionString));
        }

        public static string LoadConnectionString()
        {
            if (!File.Exists(ConfigPath))
                throw new FileNotFoundException(
                    $"Config file not found. Run 'TextLoader.exe configure' first.\nExpected: {ConfigPath}");

            return Decrypt(File.ReadAllText(ConfigPath).Trim());
        }
    }
}
