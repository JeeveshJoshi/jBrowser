using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using JBrowser.Favorites;
using JBrowser.History;
using JBrowser.Home;
using JBrowser.HttpHandling;

namespace JBrowser.UI
{
    /*
     * Manages all the  code pertaining to the browser form elements
     * All event handling and button clicks handled here as well
     */
    public partial class BrowserForm : Form
    {
        private readonly HistoryManager historyManager;
        private readonly HomePageManager homePageManager;
        private readonly HttpHandler httpHandler;
        private readonly FavoritesManager favouritesManager;

        private bool isPrivateBrowsingEnabled = false;

        /*
         * 
         * Constructor event to initialise the Browser form and all of its elements
         * 
         */
        public BrowserForm()
        {
            InitializeComponent();
            historyManager = new HistoryManager();
            homePageManager = new HomePageManager();
            httpHandler = new HttpHandler();
            favouritesManager = new FavoritesManager();
            isPrivateBrowsingEnabled = false;

            this.Load += new EventHandler(BrowserForm_Load);
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(this.BrowserForm_KeyDown);
            txtUrl.KeyDown += new KeyEventHandler(this.TxtUrl_KeyDown);

        }
        /*
         * Method to load the browser form
         * 
         */
        private async void BrowserForm_Load(object sender, EventArgs e)
        {
            string homePageUrl = homePageManager.GetHomePageUrl();

            if (!string.IsNullOrWhiteSpace(homePageUrl))
            {
                await NavigateToUrl(homePageUrl);
            }
        }

        private async Task NavigateToUrl(string url)
        {
            try
            {

                url = httpHandler.ensureUrlFormat(url);

                // Fetch the content using HttpHandler
                HttpResponseMessage response = await httpHandler.FetchHttpResponse(url);

                // Get the content of the page
                string content = await response.Content.ReadAsStringAsync();
                long byteSize = response.Content.Headers.ContentLength ?? content.Length; // Size in bytes
                int responseCode = (int)response.StatusCode; // HTTP Response Code
                string statusCodeMessage = response.StatusCode.ToString();

                string pageTitle = extractTitle(content);

                // Update form title with status code and page title (if found)
                this.Text = $"Status: {responseCode} {statusCodeMessage}" +
                            (string.IsNullOrEmpty(pageTitle) ? "" : $" | {pageTitle}");


                // Display the fetched content in the web content text box
                webContentTextBox.Text = content;
                if (isPrivateBrowsingEnabled == false)
                {
                    // Add the URL, response code, and byte size to the history
                    historyManager.addToHistory(url, responseCode, byteSize);
                }
                // Update the URL text box with the navigated URL
                txtUrl.Text = url;
                /* url = httpHandler.EnsureUrlFormat(url);
                 string content = await httpHandler.FetchWebContent(url);
                 webContentTextBox.Text = content;
                 historyManager.AddToHistory(url);
                 txtUrl.Text = url;*/
            }
            catch (Exception ex)
            {
                //MessageBox.Show({ex.Message}");
                webContentTextBox.Text = $"{ex.Message}";
            }
        }

        /*
         * Event Handler to handle the Click on the Go Button
         */
        private async void btnGo_Click(object sender, EventArgs e)
        {
            await NavigateToUrl(txtUrl.Text);
        }

        /*
         * Event Handler to handle the Click on the Back Button
         */
        private async void btnBack_Click(object sender, EventArgs e)
        {
            string previousUrl = historyManager.goBack();
            if (previousUrl != null)
            {
                await NavigateToUrl(previousUrl);
            }
            else
            {
                MessageBox.Show("No previous page in history.");
            }
        }

        /*
         * Event Handler to handle the Click on the Forward Button
         */
        private async void btnForward_Click(object sender, EventArgs e)
        {
            string nextUrl = historyManager.goForward();
            if (nextUrl != null)
            {
                await NavigateToUrl(nextUrl);
            }
            else
            {
                MessageBox.Show("No forward page in history.");
            }
        }

        /*
         * Event Handler to handle the Click on the History Button
         */
        private void btnHistory_Click(object sender, EventArgs e)
        {
            var history = historyManager.getHistoryForView();
            if (history.Count == 0)
            {
                MessageBox.Show("No browsing history.");
                return;
            }

            MessageBox.Show(string.Join(Environment.NewLine, history), "Browsing History");
        }

        /*
         * Event Handler to handle the Click on the Home Button
         */
        private async void btnHome_Click(object sender, EventArgs e)
        {
            string homePageUrl = homePageManager.GetHomePageUrl();
            await NavigateToUrl(homePageUrl);
        }

        /*
         * Event Handler to handle the Click on the Set Home Page Button
         */
        private void btnSetHomePage_Click(object sender, EventArgs e)
        {
            string currentUrl = txtUrl.Text;
            homePageManager.SetHomePageUrl(currentUrl);
            MessageBox.Show($"Home page set to: {currentUrl}");
        }

        /*
         * Event Handler to handle the Click on the Add to Favourites Button
         */
        private void btnAddToFavorites_Click(object sender, EventArgs e)
        {
            string currentUrl = txtUrl.Text;

            // Ask the user for a name for the favorite
            string favoriteName = PromptForInput("Enter a name for the favorite:", "Add Favorite");

            if (!string.IsNullOrEmpty(favoriteName))
            {
                try
                {
                    favouritesManager.addToFavorites(favoriteName, currentUrl);
                    MessageBox.Show($"Added to Favorites: {favoriteName} ({currentUrl})");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        /*
         * Event Handler to handle the Click on the View Favourites Button
         */
        private void btnViewFavorites_Click(object sender, EventArgs e)
        {
            List<(string Name, string Url)> favoriteNames = favouritesManager.getFavorites();

            if (favoriteNames.Count == 0)
            {
                MessageBox.Show("No favorites added.");
                return;
            }

            using (var form = new Form())
            {
                form.Text = "Select Favorite";
                var listBox = new ListBox { Dock = DockStyle.Fill };
                var favoriteUrlMap = new Dictionary<string, string>();

                // Populate the ListBox and map
                foreach (var fav in favoriteNames)
                {
                    listBox.Items.Add(fav.Name);
                    favoriteUrlMap[fav.Name] = fav.Url; // Store URL by favorite name
                }

                /*foreach (var fav in favoriteNames)
                {
                    listBox.Items.Add($"{fav.Name} ({fav.Url})");
                }*/

                /*listBox.DoubleClick += async (s, ev) =>
                {
                    // On double-click, load the selected favorite URL
                    if (listBox.SelectedItem != null)
                    {
                        string selectedItem = listBox.SelectedItem.ToString();
                        string selectedUrl = selectedItem.Substring(selectedItem.IndexOf("(") + 1).Trim(')', ' ');
                        await NavigateToUrl(selectedUrl);
                        form.Close(); // Close the favorites window after loading the page
                    }
                };*/

                // Handle double-click event
                listBox.DoubleClick += async (s, ev) =>
                {
                    if (listBox.SelectedItem != null)
                    {
                        string selectedName = listBox.SelectedItem.ToString();
                        if (favoriteUrlMap.TryGetValue(selectedName, out string selectedUrl))
                        {
                            await NavigateToUrl(selectedUrl);
                            form.Close(); // Close the form after navigating
                        }
                    }
                };

                var modifyButton = new Button { Text = "Modify", Dock = DockStyle.Bottom };
                var deleteButton = new Button { Text = "Delete", Dock = DockStyle.Bottom };
                var okButton = new Button { Text = "OK", Dock = DockStyle.Bottom };

                modifyButton.Click += (s, et) => ModifyFavorite(listBox.SelectedItem?.ToString());
                deleteButton.Click += (s, et) => DeleteFavorite(listBox.SelectedItem?.ToString());
                okButton.Click += (s, et) => form.DialogResult = DialogResult.OK;

                form.Controls.Add(listBox);
                form.Controls.Add(modifyButton);
                form.Controls.Add(deleteButton);
                form.Controls.Add(okButton);

                form.ShowDialog();
            }
        }

        /*
         * Event Handler to handle the Click on the Modify Favourites Button
         */
        private void ModifyFavorite(string selectedFavorite)
        {
            if (string.IsNullOrEmpty(selectedFavorite)) return;

            // Extract name and URL from the selected item (format: "Name (URL)")
            string oldName = selectedFavorite.Split('(')[0].Trim();
            string newName = PromptForInput("Enter new name for the favorite:", "Modify Favorite");
            string newUrl = PromptForInput("Enter new URL for the favorite:", "Modify Favorite");

            if (!string.IsNullOrEmpty(newName) && !string.IsNullOrEmpty(newUrl))
            {
                try
                {
                    favouritesManager.modifyFavorite(oldName, newName, newUrl);
                    MessageBox.Show($"Favorite modified: {newName} ({newUrl})");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        /*
         * Event Handler to handle the Click on the Delete Favourites Button
         */
        private void DeleteFavorite(string name)
        {
            if (string.IsNullOrEmpty(name)) return;

            var result = MessageBox.Show($"Are you sure you want to delete {name}?", "Delete Favorite", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    favouritesManager.deleteFavorite(name);
                    MessageBox.Show($"Favorite {name} deleted.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        /*
         * Helper method to handle the Prompt for Input
         */
        private string PromptForInput(string prompt, string title)
        {
            using (var form = new Form())
            {
                form.Text = title;
                var label = new Label { Text = prompt, Dock = DockStyle.Top };
                var textBox = new TextBox { Dock = DockStyle.Top };
                var buttonOk = new Button { Text = "OK", Dock = DockStyle.Bottom };

                form.Controls.Add(textBox);
                form.Controls.Add(buttonOk);
                form.Controls.Add(label);

                buttonOk.Click += (s, e) => form.DialogResult = DialogResult.OK;

                return form.ShowDialog() == DialogResult.OK ? textBox.Text : null;
            }
        }

        /*
         * Event Handler to handle the Click on the Dwonload History Button
         */
        private void btnDownloadHistory_Click(object sender, EventArgs e)
        {
            // Get the browsing history from the HistoryManager
            var history = historyManager.getHistory();

            if (history.Count == 0)
            {
                MessageBox.Show("No browsing history to download.");
                return;
            }

            // Open a SaveFileDialog to let the user choose where to save the history file
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveFileDialog.Title = "Save Browsing History";
                saveFileDialog.FileName = "BrowsingHistory.txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Write the history to the selected file

                        var historyLines = new List<string>();
                        foreach (var entry in history)
                        {
                            string line = $"{entry.responseCode} {entry.byteSize} {entry.url}";
                            historyLines.Add(line);
                        }

                        File.WriteAllLines(saveFileDialog.FileName, historyLines);
                        MessageBox.Show($"Browsing history saved to {saveFileDialog.FileName}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving file: {ex.Message}");
                    }
                }
            }
        }

        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            historyManager.clearHistory();
            var history = historyManager.getHistoryForView();
            if (history.Count == 0)
            {
                MessageBox.Show("No browsing history.");
                return;
            }

            //MessageBox.Show(string.Join(Environment.NewLine, history), "Browsing History");
        }


        /*
         * Event Handler for the F5 key
         */
        private void BrowserForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)  // F5 for Refresh
            {
                btnGo.PerformClick();
                e.Handled = true;  // Mark event as handled
            }

        }

        /*
         * Event Handler for the Enter Key
         */
        private void TxtUrl_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)  // Enter key for Go
            {
                btnGo.PerformClick();
                e.Handled = true;  // Mark event as handled
            }
        }

        /*
         * Method to handle private browsing functionality
         */
        private void chkPrivateBrowsing_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPrivateBrowsing.Checked)
            {
                isPrivateBrowsingEnabled = true;
            }
            else
            {
                isPrivateBrowsingEnabled = false;
            }
        }

        /*
         * Method to extract the title
         */
        private string extractTitle(string htmlContent)
        {
            int titleStart = htmlContent.IndexOf("<title>", StringComparison.OrdinalIgnoreCase);
            int titleEnd = htmlContent.IndexOf("</title>", StringComparison.OrdinalIgnoreCase);

            if (titleStart >= 0 && titleEnd > titleStart)
            {
                return htmlContent.Substring(titleStart + 7, titleEnd - titleStart - 7).Trim();
            }

            return null;
        }
    }
}

