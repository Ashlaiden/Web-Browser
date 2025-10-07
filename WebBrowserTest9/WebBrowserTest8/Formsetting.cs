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
    public partial class Formsetting : Form
    {
        public Formsetting()
        {
            InitializeComponent();
        }
        private void Formsetting_Load(object sender, EventArgs e)
        {
            // Theme
            theme();

            // Load frmsettinggeneral when Sormsetting was opened
            loadform(frmsettinggeneral);

        }


        // meethod for change Theme
        public void theme()
        {
            INIFile inifile = new INIFile("setting.ini");
            var theme = inifile.Read("darkmode", "THEME");
            if (theme == "True")
            {
                pbback.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "Back.png");
                pbsetting.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "Settings.png");
                btngeneral.ForeColor = Color.White;
                btnhistory.ForeColor = Color.White;
                btnbookmarks.ForeColor = Color.White;
                btnexit.ForeColor = Color.White;
                pnlsettigmenu.BackColor = Color.FromArgb(55, 55, 55);
                pnltitlebarsetting.BackColor = Color.FromArgb(55, 55, 55);
                btngeneral.BackColor = pnlsettigmenu.BackColor;
                btnhistory.BackColor = pnlsettigmenu.BackColor;
                btnbookmarks.BackColor = pnlsettigmenu.BackColor;
                btnexit.BackColor = pnlsettigmenu.BackColor;
            }
            else if (theme == "False")
            {
                pbback.Image = System.Drawing.Image.FromFile(apppath + lightmode + "Back.png");
                pbsetting.Image = System.Drawing.Image.FromFile(apppath + lightmode + "Settings.png");
                btngeneral.ForeColor = Color.Black;
                btnhistory.ForeColor = Color.Black;
                btnbookmarks.ForeColor = Color.Black;
                btnexit.ForeColor = Color.Black;
                pnlsettigmenu.BackColor = Color.FromArgb(230, 230, 230);
                pnltitlebarsetting.BackColor = Color.FromArgb(230, 230, 230);
                btngeneral.BackColor = pnlsettigmenu.BackColor;
                btnhistory.BackColor = pnlsettigmenu.BackColor;
                btnbookmarks.BackColor = pnlsettigmenu.BackColor;
                btnexit.BackColor = pnlsettigmenu.BackColor;
            }
        }


        //method for keys
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F1:
                    theme();
                    return true;
                 default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        // Create Forms
        Formsettinggeneral frmsettinggeneral = new Formsettinggeneral();

        // method for show settings form in panel mainsettings
        public void loadform(object Form)
        {
            if (this.pnlmainsetting.Controls.Count > 0)
                this.pnlmainsetting.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.pnlmainsetting.Controls.Add(f);
            this.pnlmainsetting.Tag = f;
            f.Show();
        }

        string apppath = Application.StartupPath;
        string darkfolder = @"\Images\darkmode\";
        string lightmode = @"\Images\lightmode\";

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btngeneral_Click(object sender, EventArgs e)
        {
            loadform(frmsettinggeneral);
            theme();

            
        }

        private void btngeneral_MouseClick(object sender, MouseEventArgs e)
        {
            btngeneral.BackColor = Color.FromArgb(74, 58, 255);
        }

        private void btngeneral_Leave(object sender, EventArgs e)
        {
            btngeneral.BackColor = pnlsettigmenu.BackColor;
        }

        private void btnhistory_MouseClick(object sender, MouseEventArgs e)
        {
            btnhistory.BackColor = Color.FromArgb(74, 58, 255);
        }

        private void btnhistory_Leave(object sender, EventArgs e)
        {
            btnhistory.BackColor = pnlsettigmenu.BackColor;
        }

        private void btnbookmarks_MouseClick(object sender, MouseEventArgs e)
        {
            btnbookmarks.BackColor = Color.FromArgb(74, 58, 255);
        }

        private void btnbookmarks_Leave(object sender, EventArgs e)
        {
            btnbookmarks.BackColor = pnlsettigmenu.BackColor;
        }

        private void btnhistory_Click(object sender, EventArgs e)
        {
            FormHistory frmhistory = new FormHistory();
            loadform(frmhistory);
            theme();
            frmhistory.Refresh();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnbookmarks_Click(object sender, EventArgs e)
        {
            Formfavorite frmfavorite = new Formfavorite();
            loadform(frmfavorite);
        }
    }
}
