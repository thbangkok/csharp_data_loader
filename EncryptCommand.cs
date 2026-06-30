using System;
using ManyConsole;
using NLog;

namespace TextLoader
{
    public class EncryptCommand : ConsoleCommand
    {
        private static readonly ILogger Log = LogManager.GetCurrentClassLogger();

        public string PlainText { get; set; }

        public EncryptCommand()
        {
            IsCommand("encrypt", "Encrypt plain text using DPAPI and print the result");
            HasRequiredOption("t|text=", "Plain text to encrypt", v => PlainText = v);
        }

        public override int Run(string[] remainingArguments)
        {
            try
            {
                Log.Info("Encrypting text...");
                string encrypted = ConfigManager.Encrypt(PlainText);
                Log.Info("Encryption successful.");
                Console.WriteLine(encrypted);
                return 0;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Encryption failed.");
                return 1;
            }
        }
    }
}
