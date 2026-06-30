using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using ManyConsole;
using NLog;

namespace TextLoader
{
    public class LoadCommand : ConsoleCommand
    {
        private static readonly ILogger Log = LogManager.GetCurrentClassLogger();

        public string SourceFile { get; set; }
        public string TableName { get; set; }
        public string Delimiter { get; set; } = ",";
        public bool Truncate { get; set; } = false;
        public bool DeleteSource { get; set; } = false;

        public LoadCommand()
        {
            IsCommand("load", "Load text file into MS SQL table");
            HasRequiredOption("f|file=", "Source text file path", v => SourceFile = v);
            HasRequiredOption("t|table=", "Target table name", v => TableName = v);
            HasOption("d|delimiter=", "Field delimiter (default: comma)", v => Delimiter = v);
            HasOption("truncate", "Truncate table before loading", v => Truncate = v != null);
            HasOption("delete-source", "Delete source file after successful load", v => DeleteSource = v != null);
        }

        public override int Run(string[] remainingArguments)
        {
            Log.Info("=== Load started ===");
            Log.Info($"Source file : {SourceFile}");
            Log.Info($"Target table: {TableName}");
            Log.Info($"Delimiter   : {(Delimiter == "," ? "comma" : Delimiter)}");
            Log.Info($"Truncate    : {Truncate}");
            Log.Info($"DeleteSource: {DeleteSource}");

            if (!File.Exists(SourceFile))
            {
                Log.Error($"Source file not found: {SourceFile}");
                return 1;
            }

            string connectionString;
            try
            {
                connectionString = ConfigManager.LoadConnectionString();
                Log.Info("Connection string loaded from config.");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to load connection string from config.");
                return 1;
            }

            try
            {
                var table = ReadFile(SourceFile, Delimiter);
                Log.Info($"Read {table.Rows.Count} rows and {table.Columns.Count} columns from file.");

                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    Log.Info("Database connection opened.");

                    if (Truncate)
                    {
                        TruncateTable(conn, TableName);
                        Log.Info($"Table {TableName} truncated.");
                    }

                    BulkInsert(conn, table, TableName);
                    Log.Info($"Loaded {table.Rows.Count} rows into {TableName} successfully.");
                }

                if (DeleteSource)
                {
                    File.Delete(SourceFile);
                    Log.Info($"Source file deleted: {SourceFile}");
                }

                Log.Info("=== Load completed ===");
                return 0;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Load failed.");
                return 1;
            }
        }

        private static DataTable ReadFile(string filePath, string delimiter)
        {
            var table = new DataTable();
            bool isFirstLine = true;

            foreach (var line in File.ReadLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var fields = line.Split(new[] { delimiter }, StringSplitOptions.None);

                if (isFirstLine)
                {
                    foreach (var header in fields)
                        table.Columns.Add(header.Trim());
                    isFirstLine = false;
                    continue;
                }

                var row = table.NewRow();
                for (int i = 0; i < fields.Length && i < table.Columns.Count; i++)
                    row[i] = fields[i];
                table.Rows.Add(row);
            }

            return table;
        }

        private static void TruncateTable(SqlConnection conn, string tableName)
        {
            using (var cmd = new SqlCommand($"TRUNCATE TABLE {tableName}", conn))
                cmd.ExecuteNonQuery();
        }

        private static void BulkInsert(SqlConnection conn, DataTable table, string tableName)
        {
            using (var bulk = new SqlBulkCopy(conn))
            {
                bulk.DestinationTableName = tableName;
                foreach (DataColumn col in table.Columns)
                    bulk.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                bulk.WriteToServer(table);
            }
        }
    }
}
