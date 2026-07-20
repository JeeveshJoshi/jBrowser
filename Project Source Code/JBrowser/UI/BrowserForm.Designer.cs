using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace JBrowser.UI
{
    partial class BrowserForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.Button btnGo;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnForward;
        //private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnSetHomePage;
        private System.Windows.Forms.Button btnAddToFavorites;
        private System.Windows.Forms.Button btnViewFavorites;
        //private System.Windows.Forms.Button btnDownloadHistory;
        private System.Windows.Forms.TextBox webContentTextBox;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel; // Layout for navigation buttons
        //private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel; // Layout for URL input
        //Dropdown History 
        private System.Windows.Forms.ToolStrip historyToolStrip;
        private System.Windows.Forms.ToolStripDropDownButton historyDropdownButton;
        private System.Windows.Forms.ToolStripMenuItem viewHistoryMenuItem;
        private System.Windows.Forms.ToolStripMenuItem downloadHistoryMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearHistoryMenuItem;
        //Dropdown Favourites
        private System.Windows.Forms.ToolStrip favouriteToolStrip;
        private System.Windows.Forms.ToolStripDropDownButton favouritesDropdownButton;
        private System.Windows.Forms.ToolStripMenuItem viewFavouritesMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addToFavoritesMenuItem;

        private System.Windows.Forms.CheckBox chkPrivateBrowsing;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtUrl = new System.Windows.Forms.TextBox();
            this.btnGo = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnForward = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnSetHomePage = new System.Windows.Forms.Button();
            this.btnAddToFavorites = new System.Windows.Forms.Button();
            this.btnViewFavorites = new System.Windows.Forms.Button();
            this.webContentTextBox = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.favouriteToolStrip = new System.Windows.Forms.ToolStrip();
            this.favouritesDropdownButton = new System.Windows.Forms.ToolStripDropDownButton();
            this.viewFavouritesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addToFavoritesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chkPrivateBrowsing = new System.Windows.Forms.CheckBox();
            this.historyToolStrip = new System.Windows.Forms.ToolStrip();
            this.historyDropdownButton = new System.Windows.Forms.ToolStripDropDownButton();
            this.viewHistoryMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.downloadHistoryMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearHistoryMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel.SuspendLayout();
            this.favouriteToolStrip.SuspendLayout();
            this.historyToolStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtUrl
            // 
            this.txtUrl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUrl.Location = new System.Drawing.Point(153, 7);
            this.txtUrl.Name = "txtUrl";
            this.txtUrl.Size = new System.Drawing.Size(854, 26);
            this.txtUrl.TabIndex = 0;
            // 
            // btnGo
            // 
            this.btnGo.Location = new System.Drawing.Point(1013, 3);
            this.btnGo.Name = "btnGo";
            this.btnGo.Size = new System.Drawing.Size(54, 23);
            this.btnGo.TabIndex = 2;
            this.btnGo.Text = "Go";
            this.btnGo.Click += new System.EventHandler(this.btnGo_Click);
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(3, 3);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(64, 23);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "Back";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnForward
            // 
            this.btnForward.Location = new System.Drawing.Point(73, 3);
            this.btnForward.Name = "btnForward";
            this.btnForward.Size = new System.Drawing.Size(74, 23);
            this.btnForward.TabIndex = 1;
            this.btnForward.Text = "Forward";
            this.btnForward.Click += new System.EventHandler(this.btnForward_Click);
            // 
            // btnHome
            // 
            this.btnHome.Location = new System.Drawing.Point(3, 43);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(64, 23);
            this.btnHome.TabIndex = 4;
            this.btnHome.Text = "Home";
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnSetHomePage
            // 
            this.btnSetHomePage.Location = new System.Drawing.Point(73, 43);
            this.btnSetHomePage.Name = "btnSetHomePage";
            this.btnSetHomePage.Size = new System.Drawing.Size(74, 23);
            this.btnSetHomePage.TabIndex = 5;
            this.btnSetHomePage.Text = "Set Home";
            this.btnSetHomePage.Click += new System.EventHandler(this.btnSetHomePage_Click);
            // 
            // btnAddToFavorites
            // 
            this.btnAddToFavorites.Location = new System.Drawing.Point(0, 0);
            this.btnAddToFavorites.Name = "btnAddToFavorites";
            this.btnAddToFavorites.Size = new System.Drawing.Size(75, 23);
            this.btnAddToFavorites.TabIndex = 0;
            // 
            // btnViewFavorites
            // 
            this.btnViewFavorites.Location = new System.Drawing.Point(0, 0);
            this.btnViewFavorites.Name = "btnViewFavorites";
            this.btnViewFavorites.Size = new System.Drawing.Size(75, 23);
            this.btnViewFavorites.TabIndex = 0;
            // 
            // webContentTextBox
            // 
            this.webContentTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webContentTextBox.Location = new System.Drawing.Point(0, 80);
            this.webContentTextBox.Multiline = true;
            this.webContentTextBox.Name = "webContentTextBox";
            this.webContentTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.webContentTextBox.Size = new System.Drawing.Size(1200, 720);
            this.webContentTextBox.TabIndex = 0;
            // 
            // tableLayoutPanel
            // 
            this.tableLayoutPanel.ColumnCount = 5;
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tableLayoutPanel.Controls.Add(this.btnBack, 0, 0);
            this.tableLayoutPanel.Controls.Add(this.btnForward, 1, 0);
            this.tableLayoutPanel.Controls.Add(this.txtUrl, 2, 0);
            this.tableLayoutPanel.Controls.Add(this.btnGo, 3, 0);
            this.tableLayoutPanel.Controls.Add(this.favouriteToolStrip, 4, 0);
            this.tableLayoutPanel.Controls.Add(this.btnHome, 0, 1);
            this.tableLayoutPanel.Controls.Add(this.btnSetHomePage, 1, 1);
            this.tableLayoutPanel.Controls.Add(this.chkPrivateBrowsing, 3, 1);
            this.tableLayoutPanel.Controls.Add(this.historyToolStrip, 4, 1);
            this.tableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel.Name = "tableLayoutPanel";
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel.Size = new System.Drawing.Size(1200, 80);
            this.tableLayoutPanel.TabIndex = 1;
            // 
            // favouriteToolStrip
            // 
            this.favouriteToolStrip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.favouriteToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.favouriteToolStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.favouriteToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.favouritesDropdownButton});
            this.favouriteToolStrip.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.favouriteToolStrip.Location = new System.Drawing.Point(1070, 0);
            this.favouriteToolStrip.Name = "favouriteToolStrip";
            this.favouriteToolStrip.Size = new System.Drawing.Size(130, 40);
            this.favouriteToolStrip.TabIndex = 3;
            // 
            // favouritesDropdownButton
            // 
            this.favouritesDropdownButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.favouritesDropdownButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewFavouritesMenuItem,
            this.addToFavoritesMenuItem});
            this.favouritesDropdownButton.Name = "favouritesDropdownButton";
            this.favouritesDropdownButton.Size = new System.Drawing.Size(110, 35);
            this.favouritesDropdownButton.Text = "Favourites";
            // 
            // viewFavouritesMenuItem
            // 
            this.viewFavouritesMenuItem.Name = "viewFavouritesMenuItem";
            this.viewFavouritesMenuItem.Size = new System.Drawing.Size(32, 19);
            this.viewFavouritesMenuItem.Text = "View Favourites";
            this.viewFavouritesMenuItem.Click += new System.EventHandler(this.btnViewFavorites_Click);
            // 
            // addToFavoritesMenuItem
            // 
            this.addToFavoritesMenuItem.Name = "addToFavoritesMenuItem";
            this.addToFavoritesMenuItem.Size = new System.Drawing.Size(32, 19);
            this.addToFavoritesMenuItem.Text = "Add to Favourites";
            this.addToFavoritesMenuItem.Click += new System.EventHandler(this.btnAddToFavorites_Click);
            // 
            // chkPrivateBrowsing
            // 
            this.chkPrivateBrowsing.Location = new System.Drawing.Point(1013, 43);
            this.chkPrivateBrowsing.Name = "chkPrivateBrowsing";
            this.chkPrivateBrowsing.Size = new System.Drawing.Size(54, 24);
            this.chkPrivateBrowsing.TabIndex = 6;
            this.chkPrivateBrowsing.Text = "Private";
            this.chkPrivateBrowsing.CheckedChanged += new System.EventHandler(this.chkPrivateBrowsing_CheckedChanged);
            // 
            // historyToolStrip
            // 
            this.historyToolStrip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.historyToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.historyToolStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.historyToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.historyDropdownButton});
            this.historyToolStrip.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.historyToolStrip.Location = new System.Drawing.Point(1070, 40);
            this.historyToolStrip.Name = "historyToolStrip";
            this.historyToolStrip.Size = new System.Drawing.Size(130, 40);
            this.historyToolStrip.TabIndex = 7;
            // 
            // historyDropdownButton
            // 
            this.historyDropdownButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.historyDropdownButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewHistoryMenuItem,
            this.downloadHistoryMenuItem,
            this.clearHistoryMenuItem});
            this.historyDropdownButton.Name = "historyDropdownButton";
            this.historyDropdownButton.Size = new System.Drawing.Size(87, 35);
            this.historyDropdownButton.Text = "History";
            // 
            // viewHistoryMenuItem
            // 
            this.viewHistoryMenuItem.Name = "viewHistoryMenuItem";
            this.viewHistoryMenuItem.Size = new System.Drawing.Size(32, 19);
            this.viewHistoryMenuItem.Text = "View History";
            this.viewHistoryMenuItem.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // downloadHistoryMenuItem
            // 
            this.downloadHistoryMenuItem.Name = "downloadHistoryMenuItem";
            this.downloadHistoryMenuItem.Size = new System.Drawing.Size(32, 19);
            this.downloadHistoryMenuItem.Text = "Download History";
            this.downloadHistoryMenuItem.Click += new System.EventHandler(this.btnDownloadHistory_Click);
            // 
            // downloadHistoryMenuItem
            // 
            this.clearHistoryMenuItem.Name = "clearHistoryMenuItem";
            this.clearHistoryMenuItem.Size = new System.Drawing.Size(32, 19);
            this.clearHistoryMenuItem.Text = "Clear History";
            this.clearHistoryMenuItem.Click += new System.EventHandler(this.btnClearHistory_Click);
            // 
            // BrowserForm
            // 
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.webContentTextBox);
            this.Controls.Add(this.tableLayoutPanel);
            this.Name = "BrowserForm";
            this.Text = "J Browser";
            this.tableLayoutPanel.ResumeLayout(false);
            this.tableLayoutPanel.PerformLayout();
            this.favouriteToolStrip.ResumeLayout(false);
            this.favouriteToolStrip.PerformLayout();
            this.historyToolStrip.ResumeLayout(false);
            this.historyToolStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

    }
}
