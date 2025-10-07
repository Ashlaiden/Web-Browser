using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EasyTabs;

namespace WebBrowserTest8
{
    public partial class FormMain : Form
    {

        // Important : Declare ParentTabs
        protected TitleBarTabs ParentTabs
        {
            get
            {
                return (ParentForm as TitleBarTabs);
            }
        }

        public FormMain()
        {
            InitializeComponent();
        }

        // method for load forms in panelmain
        public void loadform(object Form)
        {
            if (this.pnlmain.Controls.Count > 0)
                this.pnlmain.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.pnlmain.Controls.Add(f);
            this.pnlmain.Tag = f;
            f.Show();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            // This code for show the browser form in panel maon
            loadform(new FormBrowser());
        }
    }
}
