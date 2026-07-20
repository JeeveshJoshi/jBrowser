using System.Data.SQLite;
using System.IO;
using System;

namespace JBrowser.Data
{
    /*
     * Manages the SQL related Code and functionality.
     * Initializes and creates a database if it does not exist.
     * Creates the initial database tables.
     * Creates supporting methods to allow connectivity to the database.
     */
    public class SQLiteHelper
    {
        private readonly string databaseFile = "browser_data.db";
        private readonly string connectionString;

        /*
         * Constructor method to initialize the SQLite helper.
         * Creates a connection string to the database.
         */
        public SQLiteHelper()
        {
            connectionString = $"Data Source={databaseFile};Version=3;";
            InitializeDatabase();
        }

        /*
         * Method to initialize the SQLite database.
         * Creates the database if it does not already exist.
         * Creates the Favorites and History tables in the database.
         */
        private void InitializeDatabase()
        {
            if (!File.Exists(databaseFile))
            {
                SQLiteConnection.CreateFile(databaseFile);
            }

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string createFavoritesTable = @"
                    CREATE TABLE IF NOT EXISTS Favorites (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Url TEXT NOT NULL
                    );";

                string createHistoryTable = @"
                    CREATE TABLE IF NOT EXISTS History (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Url TEXT NOT NULL,
                        ResponseCode INTEGER NOT NULL,
                        Bytes INTEGER NOT NULL,
                        VisitedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                    );";

                ExecuteNonQuery(createFavoritesTable, connection);
                ExecuteNonQuery(createHistoryTable, connection);
            }
        }

        // Execute a non-query (e.g., INSERT, UPDATE, DELETE)
        public void ExecuteNonQuery(string query, SQLiteConnection connection)
        {
            using (var cmd = new SQLiteCommand(query, connection))
            {
                cmd.ExecuteNonQuery();
            }
        }

        // Execute a parameterized non-query (e.g., INSERT, UPDATE, DELETE).
        // Parameters are bound safely to prevent SQL injection.
        public void ExecuteNonQuery(string query, SQLiteConnection connection, params SQLiteParameter[] parameters)
        {
            using (var cmd = new SQLiteCommand(query, connection))
            {
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                cmd.ExecuteNonQuery();
            }
        }

        // Execute a query that returns multiple rows
        public SQLiteDataReader ExecuteReader(string query, SQLiteConnection connection)
        {
            var cmd = new SQLiteCommand(query, connection);
            return cmd.ExecuteReader();
        }

        // Return a connection to the SQLite database
        public SQLiteConnection GetConnection()
        {
            var connection = new SQLiteConnection(connectionString);
            connection.Open();
            return connection;
        }
    }
}
