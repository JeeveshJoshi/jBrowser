using System;
using System.Collections.Generic;
using System.Data.SQLite;
using JBrowser.Data;

namespace JBrowser.Favorites
{
    /*
     * 
     * Manages all the Favourites related functionality
     * Allows read/write operation from a database, so that the Favourites can be saved or read
     * Allows a user to delete from previously saved list of favourites
     * Allows a user to view and modify Favourites details
     * 
     */
    public class FavoritesManager
    {
        private SQLiteHelper databaseHelper;

        /*
         * Constructor method to initialise the FavouritesManager class
         */
        public FavoritesManager()
        {
            databaseHelper = new SQLiteHelper();
        }

        /*
         * Method to save the URL into Favourites and assign it a name of users choice
         * 
         * input params
         * name - string parameter which is to be added to favourites
         * url - string parameter which is to be added to favourites
         */
        public void addToFavorites(string name, string url)
        {
            using (var connection = databaseHelper.GetConnection())
            {
                var query = "INSERT INTO Favorites (Name, Url) VALUES (@name, @url)";
                databaseHelper.ExecuteNonQuery(query, connection,
                    new SQLiteParameter("@name", name),
                    new SQLiteParameter("@url", url));
            }
        }

        /*
         * Method to get all Favourites from the database
         * 
         * return 
         * list of favourites comprising of name and url of all saved items
         */
        public List<(string Name, string Url)> getFavorites()
        {
            var favorites = new List<(string Name, string Url)>();

            using (var connection = databaseHelper.GetConnection())
            {
                var query = "SELECT Name, Url FROM Favorites";
                var reader = databaseHelper.ExecuteReader(query, connection);

                while (reader.Read())
                {
                    favorites.Add((reader["Name"].ToString(), reader["Url"].ToString()));
                }
            }

            return favorites;
        }

        /*
         * Method to edit one particluar Favourite from the list of saved Favourites
         * 
         * input param
         * oldName - the original name of the favourite to be editted
         * newName - new name of the favourite being saved
         * newUrl - the Url to be saved along with the new name
         */
        public void modifyFavorite(string oldName, string newName, string newUrl)
        {
            using (var connection = databaseHelper.GetConnection())
            {
                var query = "UPDATE Favorites SET Name = @newName, Url = @newUrl WHERE Name = @oldName";
                databaseHelper.ExecuteNonQuery(query, connection,
                    new SQLiteParameter("@newName", newName),
                    new SQLiteParameter("@newUrl", newUrl),
                    new SQLiteParameter("@oldName", oldName));
            }
        }

        /*
         * Method to delete one particluar Favourite from the list of saved Favourites
         * 
         * input param
         * name - the name of the favourite to be deleted
         */
        public void deleteFavorite(string name)
        {
            using (var connection = databaseHelper.GetConnection())
            {
                var query = "DELETE FROM Favorites WHERE Name = @name";
                databaseHelper.ExecuteNonQuery(query, connection,
                    new SQLiteParameter("@name", name));
            }
        }
    }
}
