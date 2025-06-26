using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data;
using Microsoft.Data.SqlClient;
using System.Runtime.InteropServices;

namespace Main_UI
{
    public partial class Sales : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;



        SqlConnection Con;
        private int dev_id;
        public Sales(int dev_id)
        {
            this.MouseDown += DragArea_MouseDown;
            InitializeComponent();
            this.dev_id = dev_id;
            loadgames();
        }

        private void DragArea_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        public Sales()
        {
            this.MouseDown += DragArea_MouseDown;
            InitializeComponent();
            loadgames();
        }

        public void loadgames()
        {
            if (dev_id != 0)
            {
                flowLayoutPanel1.Controls.Clear();
                string query = @"SELECT G_Title, Sales,Image 
                 FROM Games G 
                 where G.Id = @ID AND G_Flag = 'T'
                 order by Sales DESC"
                ;

                using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                {

                    using (SqlCommand cmd = new SqlCommand(query, Con))
                    {
                        Con.Open();
                        cmd.Parameters.AddWithValue("@ID", dev_id);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string Name = reader["G_Title"].ToString();
                                string Sale = reader["Sales"].ToString();
                                string image = reader["Image"].ToString();



                                Sales_Report sp = new Sales_Report();
                                sp.Game_Name = Name;
                                sp.Game_Sales = Sale;
                                sp.Game_Image = Image.FromFile(image);


                                flowLayoutPanel1.Controls.Add(sp);
                            }
                        }
                    }
                }
            }

            else 
            {
                flowLayoutPanel1.Controls.Clear();
                string query = @"SELECT G_Title, Sales,Image 
                 FROM Games G 
                 where G_Flag = 'T'
                 order by Sales DESC"
                ;

                using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                {

                    using (SqlCommand cmd = new SqlCommand(query, Con))
                    {
                        Con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string Name = reader["G_Title"].ToString();
                                string Sale = reader["Sales"].ToString();
                                string image = reader["Image"].ToString();



                                Sales_Report sp = new Sales_Report();
                                sp.Game_Name = Name;
                                sp.Game_Sales = Sale;
                                sp.Game_Image = Image.FromFile(image);


                                flowLayoutPanel1.Controls.Add(sp);
                            }
                        }
                    }
                }
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
