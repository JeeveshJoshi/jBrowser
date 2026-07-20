using System.IO;

namespace JBrowser.Home
{
    /*
     * 
     * Manages the Home Page related functionality
     * Allows storing and retrieval of home page URL 
     * Allows read/write operation from a file, so that the changes made are not session dependant
     * 
     */
    public class HomePageManager
    {
        private const string homePagePreferencesFilePath = "homePage.txt";
        private string homePageUrl;

        /*
         * Constructor method to initialise the HomePageManager class
         */
        public HomePageManager()
        {
            LoadHomePage();
        }
        /* 
         * Method to fetch home page URL from saved preferences file
         */
        public string GetHomePageUrl()
        {
            if (File.Exists(homePagePreferencesFilePath))
            {
                homePageUrl = File.ReadAllText(homePagePreferencesFilePath);
            }
            return homePageUrl ?? "https://www.hw.ac.uk/";
        }
        /*
         * Boilerplate method to set Home Page URL
         */
        public void SetHomePageUrl(string url)
        {
            homePageUrl = url;
            SaveHomePage();
        }
        /*
         * Method to read the home page URL from the saved preferences file
         */
        private void LoadHomePage()
        {
            if (File.Exists(homePagePreferencesFilePath))
            {
                homePageUrl = File.ReadAllText(homePagePreferencesFilePath);
            }
        }
        /*
         * Method to write the home page URL to the saved preferences file
         */
        private void SaveHomePage()
        {
            File.WriteAllText(homePagePreferencesFilePath, homePageUrl);
        }
    }
}
