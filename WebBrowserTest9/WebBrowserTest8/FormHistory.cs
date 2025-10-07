using Devart.Data.MySql;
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
    public partial class FormHistory : Form
    {
        public FormHistory()
        {
            InitializeComponent();
        }

        private void FormHistory_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataSet1.data_history' table. You can move, or remove it, as needed.
            this.data_historyTableAdapter.Fill(this.dataSet1.data_history);

            theme();
        }

        // property for images location
        string apppath = Application.StartupPath;
        string darkfolder = @"\Images\darkmode\";
        string lightmode = @"\Images\lightmode\";

        // Theme method
        public void theme()
        {
            INIFile inifile = new INIFile("setting.ini");
            var darkmode = inifile.Read("darkmode", "THEME");
            if (darkmode == "True")
            {
                pbhistory.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "History.png");
                lblhistory.ForeColor = Color.White;
                dataGridView1.BackgroundColor = Color.FromArgb(70, 70, 70);
                dataGridView1.ForeColor = Color.FromArgb(100, 100, 100);
                dataGridView1.BackColor = Color.FromArgb(70, 70, 70);
                this.BackColor = Color.FromArgb(40, 40, 40);
            }
            else if (darkmode == "False")
            {
                pbhistory.Image = System.Drawing.Image.FromFile(apppath + lightmode + "History.png");
                lblhistory.ForeColor = Color.Black;
                dataGridView1.BackgroundColor = Color.White;
                dataGridView1.ForeColor = Color.FromArgb(50, 50, 50);
                dataGridView1.BackColor = Color.White;
                this.BackColor = Color.White;
            }
        }

        private void btnclearhistory_MouseDown(object sender, MouseEventArgs e)
        {
            btnclearhistory.ForeColor = Color.FromArgb(255, 130, 130);
        }

        private void btnclearhistory_Click(object sender, EventArgs e)
        {
            string con = "SERVER=localhost; user id=root; password=Ramtin6834672; database=browserdata";

            try
            {
                MySqlConnection connect = new MySqlConnection(con);
                connect.Open();
                string strquery = "DELETE FROM data_history";
                MySqlCommand cmd = new MySqlCommand(strquery, connect);
                cmd.ExecuteNonQuery();
                connect.Close();

            }
            catch (Exception)
            {

            }

            dataGridView1.Refresh();

        }

        private void btnclearhistory_MouseHover(object sender, EventArgs e)
        {
        }

        private void btnclearhistory_MouseUp(object sender, MouseEventArgs e)
        {
            btnclearhistory.ForeColor = Color.FromArgb(74, 78, 255);

        }

        private void btnclearhistory_MouseEnter(object sender, EventArgs e)
        {
            btnclearhistory.ForeColor = Color.FromArgb(130, 130, 130);
        }

        private void btnclearhistory_MouseLeave(object sender, EventArgs e)
        {
            btnclearhistory.ForeColor = Color.FromArgb(74, 78, 255);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
