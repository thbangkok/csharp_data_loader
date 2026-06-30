using System;
using ManyConsole;
using NLog;

namespace TextLoader
{
    public class DecryptCommand : ConsoleCommand
    {
        private static readonly ILogger Log = LogManager.GetCurrentClassLogger();

        public string CipherText { get; set; }

        public DecryptCommand()
        {
            IsCommand("decrypt", "Decrypt DPAPI-encrypted text and print the result");
            HasRequiredOption("t|text=", "Encrypted Base64 text to decrypt", v => CipherText = v);
        }

        public override int Run(string[] remainingArguments)
        {
            try
            {
                Log.Info("Decrypting text...");
                string plain = ConfigManager.Decrypt(CipherText);
                Log.Info("Decryption successful.");
                Console.WriteLine(plain);
                return 0;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Decryption failed.");
                return 1;
            }
        }
    }
}
