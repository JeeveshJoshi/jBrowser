using System;
using System.Collections.Generic;
using System.Data.SQLite;
using JBrowser.Data;

namespace JBrowser.History
{
    /*
     * 
     * Manages the History related functionality
     * Allows read/write operation from a database, so that the changes made are permanent
     * Maintains stacks of history to use in forward and back operations
     * Allows a user to view and fetch history details
     * 
     */
    public class HistoryManager
    {
        private Stack<string> backwardStack;
        private Stack<string> forwardStack;
        private SQLiteHelper databaseHelper;

        /*
         * Constructor method to initialise the HistoryManager class
         */
        public HistoryManager()
        {
            backwardStack = new Stack<string>();
            forwardStack = new Stack<string>();
            databaseHelper = new SQLiteHelper();
        }

        /*
         * Method to add the URL into the History table in the database
         * Add currently viewed URL into backStack
         * Clears forward stack when URL is visited
         * 
         * input params
         * url - string parameter which is to be added to history
         */
        public void addToHistory(string url)
        {
            if (backwardStack.Count == 0 || backwardStack.Peek() != url)
            {
                backwardStack.Push(url);
                forwardStack.Clear();
            }

            using (var connection = databaseHelper.GetConnection())
            {
                var query = "INSERT INTO History (Url) VALUES (@url)";
                databaseHelper.ExecuteNonQuery(query, connection,
                    new SQLiteParameter("@url", url));
            }
        }

        /*
         * Method to add the URL, response code, and byte size to the history table in the database
         * Add currently viewed URL into backStack
         * Clears forward stack when URL is visited
         * 
         * input params
         * url - string parameter which is to be added to history
         * response code - int value which indicates the response code returned by the website, ex: 200, 404 etc
         * byteSize - numeric value indicating the size of the httpResponse returned by website in bytes
         */
        public void addToHistory(string url, int responseCode, long byteSize)
        {

            if (backwardStack.Count == 0 || backwardStack.Peek() != url)
            {
                backwardStack.Push(url);
                forwardStack.Clear();
            }

            using (var connection = databaseHelper.GetConnection())
            {
                var query = "INSERT INTO History (Url, ResponseCode, Bytes) VALUES (@url, @responseCode, @byteSize)";
                databaseHelper.ExecuteNonQuery(query, connection,
                    new SQLiteParameter("@url", url),
                    new SQLiteParameter("@responseCode", responseCode),
                    new SQLiteParameter("@byteSize", byteSize));
            }
        }

        /*
         * Method to get the URL from the history table in the database
         * 
         * returns
         * List of history items conatining the URL of each previously visited website
         */
        public List<string> getHistoryForView()
        {
            var history = new List<string>();

            using (var connection = databaseHelper.GetConnection())
            {
                var query = "SELECT Url FROM History ORDER BY VisitedAt DESC";
                var reader = databaseHelper.ExecuteReader(query, connection);

                while (reader.Read())
                {
                    history.Add(reader["Url"].ToString());
                }
            }

            return history;
        }

        /*
         * Method to get the URL, response code and byte size from the history table in the database
         * 
         * returns
         * List of history items conatining the URL, response code and byte size of each previously visited website
         */
        public List<(int responseCode, long byteSize, string url)> getHistory()
        {
            var history = new List<(int ResponseCode, long Bytes, string Url)>();

            using (var connection = databaseHelper.GetConnection())
            {
                var query = "SELECT ResponseCode, Bytes, Url FROM History ORDER BY VisitedAt DESC";
                var reader = databaseHelper.ExecuteReader(query, connection);

                while (reader.Read())
                {
                    int responseCode = Convert.ToInt32(reader["ResponseCode"]);
                    long byteSize = Convert.ToInt64(reader["Bytes"]);
                    string url = reader["Url"].ToString();

                    history.Add((responseCode, byteSize, url));
                }
            }

            return history;
        }

        /*
         * Method to return the Url of the previously visited webpage or null if no history found
         * Add current URL to the forward stack
         * 
         * returns
         * String parameter containing the last visited URL
         */
        public string goBack()
        {
            if (backwardStack.Count > 1)
            {
                string currentUrl = backwardStack.Pop();
                forwardStack.Push(currentUrl);
                return backwardStack.Peek();
            }
            return null;
        }

        /*
         * Method to return the Url of the page from which the user weent backor null if no history found
         * Add netx URL to the backward stack
         * 
         * returns
         * String parameter containing the previous source URL
         */
        public string goForward()
        {
            if (forwardStack.Count > 0)
            {
                string nextUrl = forwardStack.Pop();
                backwardStack.Push(nextUrl);
                return nextUrl;
            }
            return null;
        }

        /*
         * Method to clear the history data by deleting all records from the history table
         * 
         */
        public void clearHistory()
        {
            using (var connection = databaseHelper.GetConnection())
            {
                var query = "DELETE FROM History";
                databaseHelper.ExecuteNonQuery(query, connection);
            }

            backwardStack.Clear();
            forwardStack.Clear();
        }
    }
}
