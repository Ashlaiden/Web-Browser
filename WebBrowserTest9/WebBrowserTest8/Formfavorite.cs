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
    public partial class Formfavorite : Form
    {
        public Formfavorite()
        {
            InitializeComponent();
        }
        private void Formfavorite_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'dataSet1.data_favorite' table. You can move, or remove it, as needed.
            this.data_favoriteTableAdapter.Fill(this.dataSet1.data_favorite);


            // Theme
            theme();


            pnladdfavorite.Visible = false;
        }

        // property for images location
        string apppath = Application.StartupPath;
        string darkfolder = @"\Images\darkmode\";
        string lightmode = @"\Images\lightmode\";



        // Theme method
        public void theme()
        {
            INIFile inifile = new INIFile("setting.ini");
            var darktheme = inifile.Read("darkmode", "THEME");
            if (darktheme == "True")
            {
                pbfavorite.Image = System.Drawing.Image.FromFile(apppath + darkfolder + "BookMarks.png");
                dataGridView1.BackgroundColor = Color.FromArgb(70, 70, 70);
                dataGridView1.ForeColor = Color.FromArgb(100, 100, 100);
                dataGridView1.BackColor = Color.FromArgb(70, 70, 70);
                lblfavorite.ForeColor = Color.White;
                pnlmain.BackColor = Color.FromArgb(40, 40, 40);
            }
            else if (darktheme == "False")
            {
                pbfavorite.Image = System.Drawing.Image.FromFile(apppath + lightmode + "BookMarks.png");
                lblfavorite.ForeColor = Color.Black;
                dataGridView1.BackgroundColor = Color.White;
                dataGridView1.ForeColor = Color.FromArgb(50, 50, 50);
                dataGridView1.BackColor = Color.White;
                pnlmain.BackColor = Color.White;
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            pnladdfavorite.Visible = true;
        }

        private void btncanceladdition_Click(object sender, EventArgs e)
        {
            txtname.Text = "";
            txturl.Text = "";
            pnladdfavorite.Visible = false;
        }

        private void btnclearfavorite_Click(object sender, EventArgs e)
        {
            string con = "SERVER=localhost; user id=root; password=Ramtin6834672; database=browserdata";

            try
            {
                MySqlConnection connect = new MySqlConnection(con);
                connect.Open();
                string strquery = "DELETE FROM data_favorite";
                MySqlCommand cmd = new MySqlCommand(strquery, connect);
                cmd.ExecuteNonQuery();
                connect.Close();

            }
            catch (Exception)
            {

            }

            dataGridView1.Refresh();
        }

        private void btnclearfavorite_MouseDown(object sender, MouseEventArgs e)
        {
            btnclearfavorite.ForeColor = Color.FromArgb(255, 130, 130);
        }

        private void btnclearfavorite_MouseUp(object sender, MouseEventArgs e)
        {
            btnclearfavorite.ForeColor = Color.FromArgb(74, 78, 255);
        }

        private void btnclearfavorite_MouseEnter(object sender, EventArgs e)
        {
            btnclearfavorite.ForeColor = Color.FromArgb(130, 130, 130);
        }

        private void btnclearfavorite_MouseLeave(object sender, EventArgs e)
        {
            btnclearfavorite.ForeColor = Color.FromArgb(74, 78, 255);
        }

        private void btnaddition_Click(object sender, EventArgs e)
        {
            string con = "SERVER=localhost; user id=root; password=Ramtin6834672; database=browserdata";
            if(txturl.Text != "")
            {
                try
                {
                    MySqlConnection connect = new MySqlConnection(con);
                    connect.Open();
                    string strquery = "INSERT INTO data_favorite (site_name, site_link) VALUE ('" + txtname.Text.ToString() + "','" + txturl.Text.ToString() + "')";
                    MySqlCommand cmd = new MySqlCommand(strquery, connect);
                    cmd.ExecuteNonQuery();
                    connect.Close();

                }
                catch (Exception)
                {

                }

                pnladdfavorite.Visible = false;
            }
        }
    }
}
