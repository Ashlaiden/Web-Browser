using EasyTabs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WebBrowserTest8
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);


            AppContainer Container = new AppContainer();



            // Add the initial Tab
            Container.Tabs.Add(
                // Our first Tab created by defualt in the application will have as content the FormMain
                new EasyTabs.TitleBarTab(Container)
                {
                    Content = new FormMain
                    {
                        Text = "New Tab"
                    }
                }
                );
            // set initial Tab the first one
            Container.SelectedTabIndex = 0;


            // Create Tab and start Application
            TitleBarTabsApplicationContext applicationContext = new TitleBarTabsApplicationContext();
            applicationContext.Start(Container);
            Application.Run(applicationContext);
        }
    }
}
