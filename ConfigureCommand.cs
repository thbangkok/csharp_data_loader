using System;
using ManyConsole;
using NLog;

namespace TextLoader
{
    public class ConfigureCommand : ConsoleCommand
    {
        private static readonly ILogger Log = LogManager.GetCurrentClassLogger();

        public string ConnectionString { get; set; }

        public ConfigureCommand()
        {
            IsCommand("configure", "Save encrypted database connection string to config file");
            HasRequiredOption("c|connection=", "SQL Server connection string to encrypt and save", v => ConnectionString = v);
        }

        public override int Run(string[] remainingArguments)
        {
            try
            {
                Log.Info("Saving encrypted connection string to config file...");
                ConfigManager.SaveConnectionString(ConnectionString);
                Log.Info("Connection string saved and encrypted successfully.");
                return 0;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save connection string.");
                return 1;
            }
        }
    }
}
