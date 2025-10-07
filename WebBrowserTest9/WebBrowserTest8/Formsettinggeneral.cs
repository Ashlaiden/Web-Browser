using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WebBrowserTest8
{
    public partial class Formsettinggeneral : Form
    {
        public Formsettinggeneral()
        {
            InitializeComponent();
        }

        private void Formsettinggeneral_Load(object sender, EventArgs e)
        {
            readthemeini();
            readsearchengineini();
        }

        // Images Foles Address String
        string apppath = Application.StartupPath;
        string darkfolder = @"\Images\darkmode\";
        string lightmode = @"\Images\lightmode\";

        public void readthemeini()
        {
            INIFile inifile = new INIFile("setting.ini");
            var thememode = inifile.Read("darkmode", "THEME");
            if (thememode == "True")
            {
                radiobtndarkmode.Checked = true;
                pnlmainsetting.BackColor = Color.FromArgb(40, 40, 40);
                lbltheme.ForeColor = Color.White ;
                lblsearchengine.ForeColor = Color.White;
                radiobtndarkmode.ForeColor = Color.White ;
                radiobtnlightmode.ForeColor = Color.White ;
                radiobtnbingengine.ForeColor = Color.White ;
                radiobtngoogleengine.ForeColor = Color.White ;
                pbtheme.Image = Image.FromFile(apppath + darkfolder + "Theme.png");
                pbsearchengine.Image = Image.FromFile(apppath + darkfolder + "searchengine2.png");
                pbgoogleengine.Image = Image.FromFile(apppath + darkfolder + "Google.png");
                pbbingengine.Image = Image.FromFile(apppath + darkfolder + "Bing.png");

            }
            else if (thememode == "False")
            {
                radiobtnlightmode.Checked = true;
                pnlmainsetting.BackColor = Color.White;
                lbltheme.ForeColor = Color.Black;
                lblsearchengine.ForeColor = Color.Black;
                radiobtndarkmode.ForeColor = Color.Black;
                radiobtnlightmode.ForeColor = Color.Black;
                radiobtnbingengine.ForeColor = Color.Black;
                radiobtngoogleengine.ForeColor = Color.Black;
                pbtheme.Image = Image.FromFile(apppath + lightmode + "Theme.png");
                pbsearchengine.Image = Image.FromFile(apppath + lightmode + "searchengine2.png");
                pbgoogleengine.Image = Image.FromFile(apppath + lightmode + "Google.png");
                pbbingengine.Image = Image.FromFile(apppath + lightmode + "Bing.png");

            }

        }

        public void readsearchengineini()
        {
            INIFile inifile = new INIFile("setting.ini");
            var searchengine = inifile.Read("searchengine", "SEARCH");
            if (searchengine == "google")
            {
                radiobtngoogleengine.Checked = true;
            }
            else if (searchengine == "bing")
            {
                radiobtnbingengine.Checked = true;
            }
        }

        private void radiobtnlightmode_CheckedChanged(object sender, EventArgs e)
        {
            INIFile inifile = new INIFile("setting.ini");
            if (radiobtnlightmode.Checked == true)
            {
                inifile.Write("darkmode", "False", "THEME");
                pnlmainsetting.BackColor = Color.White;
                lbltheme.ForeColor = Color.Black;
                lblsearchengine.ForeColor = Color.Black;
                radiobtndarkmode.ForeColor = Color.Black;
                radiobtnlightmode.ForeColor = Color.Black;
                radiobtnbingengine.ForeColor = Color.Black;
                radiobtngoogleengine.ForeColor = Color.Black;
                pbtheme.Image = Image.FromFile(apppath + lightmode + "Theme.png");
                pbsearchengine.Image = Image.FromFile(apppath + lightmode + "searchengine2.png");
                pbgoogleengine.Image = Image.FromFile(apppath + lightmode + "Google.png");
                pbbingengine.Image = Image.FromFile(apppath + lightmode + "Bing.png");
            }
        }

        private void radiobtndarkmode_CheckedChanged(object sender, EventArgs e)
        {
            INIFile inifile = new INIFile("setting.ini");
            if (radiobtndarkmode.Checked == true)
            {
                inifile.Write("darkmode", "True", "THEME");
                pnlmainsetting.BackColor = Color.FromArgb(40, 40, 40);
                lbltheme.ForeColor = Color.White;
                lblsearchengine.ForeColor = Color.White;
                radiobtndarkmode.ForeColor = Color.White;
                radiobtnlightmode.ForeColor = Color.White;
                radiobtnbingengine.ForeColor = Color.White;
                radiobtngoogleengine.ForeColor = Color.White;
                pbtheme.Image = Image.FromFile(apppath + darkfolder + "Theme.png");
                pbsearchengine.Image = Image.FromFile(apppath + darkfolder + "searchengine2.png");
                pbgoogleengine.Image = Image.FromFile(apppath + darkfolder + "Google.png");
                pbbingengine.Image = Image.FromFile(apppath + darkfolder + "Bing.png");
            }
        }

        private void radiobtngoogleengine_CheckedChanged(object sender, EventArgs e)
        {
            INIFile inifile = new INIFile("setting.ini");
            if (radiobtngoogleengine.Checked == true)
                inifile.Write("searchengine", "google", "SEARCH");
        }

        private void radiobtnbingengine_CheckedChanged(object sender, EventArgs e)
        {
            INIFile inifile = new INIFile("setting.ini");
            if (radiobtnbingengine.Checked == true)
                inifile.Write("searchengine", "bing", "SEARCH");
        }
    }
}
