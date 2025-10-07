using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Xml.Linq;
using Devart.Data.MySql;
using EasyTabs;
using Microsoft.Win32;
using Win32Interop.Structs;

namespace WebBrowserTest8
{
    public partial class FormBrowser : Form
    {
        public FormBrowser()
        {
            InitializeComponent();
        }


        


        // Images Foles Address String
        string apppath = Application.StartupPath;
        string darkfolder = @"\Images\darkmode\";
        string lightmode = @"\Images\lightmode\";

        private void FormBrowser_Load(object sender, EventArgs e)
        {
            readthemeini();

            webBrowser1.ScriptErrorsSuppressed = true;

            searchengine();
        }


        // Search Engine
        public void searchengine()
        {
            INIFile inifile = new INIFile("setting.ini");
            var searchengine = inifile.Read("searchengine", "SEARCH");
            if (searchengine == "google")
            {
                webBrowser1.Navigate("www.Google.com");
            }
            else if (searchengine == "bing")
            {
                webBrowser1.Navigate("www.Bing.com");
            }
        }


        // THEME
        public void readthemeini()
        {
            INIFile inifile = new INIFile("setting.ini");
            var darkmode = inifile.Read("darkmode", "THEME");
            if (darkmode == "True")
            {
                pbgoback.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "GoBack.png");
                pbgoforward.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "GoForward.png");
                pbrefresh.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "Refresh.png");
                pbhome.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "Home.png");
                pbfavorite.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "Star.png");
                pbsearch.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "Search.png");
                pbmenu.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "Menu.png");
                txturl.BackColor = Color.FromArgb(75, 75, 75);
                txturl.ForeColor = Color.FromArgb(223, 223, 223);
                panelbrowser.BackColor = Color.FromArgb(40, 40, 40);
            }
            else if (darkmode == "False")
            {
                pbgoback.Image = System.Drawing.Image.FromFile(apppath + lightmode + "GoBack.png");
                pbgoforward.Image = System.Drawing.Image.FromFile(apppath + lightmode + "GoForward.png");
                pbrefresh.Image = System.Drawing.Image.FromFile(apppath + lightmode + "Refresh.png");
                pbhome.Image = System.Drawing.Image.FromFile(apppath + lightmode + "Home.png");
                pbsearch.Image = System.Drawing.Image.FromFile(apppath + lightmode + "Search.png");
                pbmenu.Image = System.Drawing.Image.FromFile(apppath + lightmode + "Menu.png");
                pbfavorite.Image = System.Drawing.Image.FromFile(apppath + lightmode + "Star.png");
                txturl.ForeColor = Color.FromArgb(75, 75, 75);
                txturl.BackColor = Color.FromArgb(223, 223, 223);
                panelbrowser.BackColor = Color.White;
            }
        }


        //method for keys
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Enter:
                    pbsearch_Click(null,null);
                    return true;
                case Keys.F5:
                    pbrefresh_Click(null,null);
                    return true;
                case Keys.F1:
                    readthemeini();
                    return true;
                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }
        }


        public void loadform(object Form)
        {
            if (this.pnlwebbrowser.Controls.Count > 0)
                this.pnlwebbrowser.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.pnlwebbrowser.Controls.Add(f);
            this.pnlwebbrowser.Tag = f;
            f.Show();
        }

        private void pbgoback_Click(object sender, EventArgs e)
        {
            if (webBrowser1.CanGoBack)
            {
                webBrowser1.GoBack();
            }
        }

        private void pbgoforward_Click(object sender, EventArgs e)
        {
            if (webBrowser1.CanGoForward)
            {
                webBrowser1.GoForward();
            }
        }

        private void pbrefresh_Click(object sender, EventArgs e)
        {
            if (webBrowser1Navigating == false || webBrowser1Stoped == true)
            {
                webBrowser1.Refresh();
                webBrowser1Stoped = false;
            }
            else if (webBrowser1Navigating == true)
            {
                webBrowser1.Stop();
                webBrowser1Stoped = true;
                INIFile inifile = new INIFile("setting.ini");
                var theme = inifile.Read("darkmode", "THEME");
                if (theme == "True")
                {
                    pbrefresh.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "Refresh.png");
                }
                else if (theme == "False")
                {
                    pbrefresh.Image = System.Drawing.Image.FromFile(apppath + lightmode + "Refresh.png");
                }

            }
        }

        bool webBrowser1Stoped = false;

        private void pbhome_Click(object sender, EventArgs e)
        {
            webBrowser1.GoHome();
            searchengine();
        }

        private void pbsearch_Click(object sender, EventArgs e)
        {
            webBrowser1.Navigate(txturl.Text.Trim());
        }

        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            string url = webBrowser1.Url.ToString();
            if (!(webBrowser1.Url.ToString() == txturl.Text))
            {
                txturl.Text = webBrowser1.Url.ToString();
            }

            
        }

        private void pbmenu_Click(object sender, EventArgs e)
        {
            AppContainer tabbedApp = new AppContainer();
            tabbedApp.Tabs.Add(new TitleBarTab(tabbedApp)
            {
                Content = new Formsetting
                {
                    Text = "Setting"
                }
            });
            tabbedApp.SelectedTabIndex = tabbedApp.SelectedTabIndex + 1;

            TitleBarTabsApplicationContext applicationContext = new TitleBarTabsApplicationContext();
            applicationContext.Start(tabbedApp);
        }

        private void webBrowser1_Navigating(object sender, WebBrowserNavigatingEventArgs e)
        {
            INIFile inifile = new INIFile("setting.ini");
            var theme = inifile.Read("darkmode", "THEME");
            if (theme == "True")
            {
                pbrefresh.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "Stop.png");
            }
            else if (theme == "False")
            {
                pbrefresh.Image = System.Drawing.Image.FromFile(apppath + lightmode + "Stop.png");
            }

            webBrowser1Navigating = true;
        }

        bool webBrowser1Navigating = false;

        private void webBrowser1_Navigated(object sender, WebBrowserNavigatedEventArgs e)
        {
            INIFile inifile = new INIFile("setting.ini");
            var theme = inifile.Read("darkmode", "THEME");
            if (theme == "True")
            {
                pbrefresh.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "Refresh.png");
            }
            else if (theme == "False")
            {
                pbrefresh.Image = System.Drawing.Image.FromFile(apppath + lightmode + "Refresh.png");
            }

            webBrowser1Navigating = false;


            // get System DateTime for Insert to Kistory Datasource
            string timenow = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // Insert sites link to datasource
            try
            {
                if (webBrowser1.Url.ToString() != "http://www.bing.com/")
                {
                string con = "SERVER=localhost; user id=root; password=Ramtin6834672; database=browserdata";
                MySqlConnection connect = new MySqlConnection(con);
                connect.Open();
                string strquery = "INSERT INTO data_history (site_name, site_link, site_datetime) VALUE ('" + webBrowser1.Url.ToString() + "','" + webBrowser1.Url.ToString() + "',(CURRENT_TIMESTAMP()))";
                MySqlCommand cmd = new MySqlCommand(strquery, connect);
                cmd.ExecuteNonQuery();
                connect.Close();
                }
                else if (webBrowser1.Url.ToString() != "https://www.google.com/?gws_rd=ssl")
                {
                    string con = "SERVER=localhost; user id=root; password=Ramtin6834672; database=browserdata";
                    MySqlConnection connect = new MySqlConnection(con);
                    connect.Open();
                    string strquery = "INSERT INTO data_history (site_name, site_link, site_datetime) VALUE ('" + webBrowser1.Url.ToString() + "','" + webBrowser1.Url.ToString() + "',(CURRENT_TIMESTAMP()))";
                    MySqlCommand cmd = new MySqlCommand(strquery, connect);
                    cmd.ExecuteNonQuery();
                    connect.Close();
                }
            }
            catch (Exception)
            {

            }

            if (theme == "True")
            {
                pbfavorite.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "Star.png");
            }
            else if (theme == "False")
            {
                pbfavorite.Image = System.Drawing.Image.FromFile(apppath + lightmode + "Star.png");
            }
        }

        private void txturl_MouseClick(object sender, MouseEventArgs e)
        {
            if (txturl.Text == "http://www.bing.com/")
            {
                txturl.Text = "";
            }
            else if (txturl.Text == "https://www.google.com/?gws_rd=ssl")
            {
                txturl.Text = "";
            }
        }

        private void txturl_Leave(object sender, EventArgs e)
        {
            if (txturl.Text == "")
            {
                txturl.Text = webBrowser1.Url.ToString();
            }
        }

        private void pbfavorite_Click(object sender, EventArgs e)
        {
            string con = "SERVER=localhost; user id=root; password=Ramtin6834672; database=browserdata";
            if (txturl.Text != "")
            {
                try
                {
                    MySqlConnection connect = new MySqlConnection(con);
                    connect.Open();
                    string strquery = "INSERT INTO data_favorite (site_name, site_link) VALUE ('" + txturl.Text.ToString() + "','" + txturl.Text.ToString() + "')";
                    MySqlCommand cmd = new MySqlCommand(strquery, connect);
                    cmd.ExecuteNonQuery();
                    connect.Close();

                }
                catch (Exception)
                {

                }

                INIFile inifile = new INIFile("setting.ini");
                var theme = inifile.Read("darkmode", "THEME");
                if (theme == "True")
                {
                    pbfavorite.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "StarClick2.png");
                }
                else if (theme == "False")
                {
                    pbfavorite.Image = System.Drawing.Image.FromFile(apppath + lightmode + "StarClick2.png");
                }

            }
        }
    }
}
