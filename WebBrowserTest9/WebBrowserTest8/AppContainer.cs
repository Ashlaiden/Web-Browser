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
    public partial class AppContainer : TitleBarTabs
    {
        public AppContainer()
        {
            InitializeComponent();


            AeroPeekEnabled = true;
            TabRenderer = new ChromeTabRenderer(this);
        }

        // Handle the merhod create Tab that allows the user to create a new Tab
        //on your app when Clicking
        public override TitleBarTab CreateTab()
        {
            return new TitleBarTab(this)
            {

                // The content will be an instance of another Form
                // we will create a new instance of the FormMain
                Content = new FormMain
                {
                    Text = "New Tab"
                }
            };
        }
    }
}
