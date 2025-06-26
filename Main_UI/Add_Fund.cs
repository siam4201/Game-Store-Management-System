using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Main_UI
{
    public partial class Add_Fund : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;



        private int user_Id;
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");
        public Add_Fund(int user_Id)
        {
            this.MouseDown += DragArea_MouseDown;
            this.user_Id = user_Id;
            InitializeComponent();
        }

        private void DragArea_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            
                Con.Open();
                string query = "Update Users set wallet = wallet + 5 where Id=@User_Id";
                using(SqlCommand cmd = new SqlCommand(query,Con))
                {
                    cmd.Parameters.AddWithValue("@User_Id", user_Id);
                    cmd.ExecuteNonQuery();
                }
            
            Con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
                Con.Open();
                string query = "Update Users set wallet = wallet + 10 where Id=@User_Id";
                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    cmd.Parameters.AddWithValue("@User_Id", user_Id);
                    cmd.ExecuteNonQuery();
                }
            Con.Close() ;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
                Con.Open();
                string query = "Update Users set wallet = wallet + 20 where Id=@User_Id";
                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    cmd.Parameters.AddWithValue("@User_Id", user_Id);
                    cmd.ExecuteNonQuery();
                }

            
            Con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
                Con.Open();
                string query = "Update Users set wallet = wallet + 50 where Id=@User_Id";
                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    cmd.Parameters.AddWithValue("@User_Id", user_Id);
                    cmd.ExecuteNonQuery();
                }
           
            Con.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            
                Con.Open();
                string query = "Update Users set wallet = wallet + 100 where Id=@User_Id";
                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    cmd.Parameters.AddWithValue("@User_Id", user_Id);
                    cmd.ExecuteNonQuery();
                }
            
            Con.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
