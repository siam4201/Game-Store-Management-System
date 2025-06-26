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
    public partial class Friend_Text : Form
    {

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;



        int U_ID;
        int F_ID;
        SqlConnection Con;
        public Friend_Text(int U_ID, int F_ID)
        {
            this.MouseDown += DragArea_MouseDown;

            InitializeComponent();
            this.U_ID = U_ID;
            this .F_ID = F_ID;
            textBox3.Visible = false;
            label3.Visible = false;
            pictureBox3.Visible = false;
            loadtexts();
        }

        private void DragArea_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        public void loadtexts()
        {
           
            string query = @"SELECT  F.M_Last_Text,  F.U_Last_Text, FU.UserName AS FriendUserName, FU.ProfilePicturePath AS FriendProfilePicture,
                            U.UserName AS MainUserName,  U.ProfilePicturePath AS MainUserProfile FROM Friends F 
                            JOIN Users FU ON FU.Id = F.F_ID
                            JOIN Users U ON U.Id = F.U_ID
                            WHERE F.F_ID = @F_ID AND F.U_ID = @U_ID;";
            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    cmd.Parameters.AddWithValue("@F_ID", F_ID);
                    cmd.Parameters.AddWithValue("@U_ID", U_ID);

                    Con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string friendlastMessage = reader["M_Last_Text"].ToString();
                            string userlastMessage = reader["U_Last_Text"].ToString();
                            string friendUserName = reader["FriendUserName"].ToString();
                            string friendUserProfile = reader["FriendProfilePicture"].ToString();
                            string UserName = reader["MainUserName"].ToString();
                            string UserProfile = reader["MainUserProfile"].ToString();

                            textBox1.Text = userlastMessage;
                            textBox2.Text = friendlastMessage;
                            label1.Text = UserName;
                            label3.Text = UserName;
                            label2.Text = friendUserName;
                            pictureBox1.Image = Image.FromFile(UserProfile);
                            pictureBox3.Image = Image.FromFile(UserProfile);
                            pictureBox2.Image = Image.FromFile(friendUserProfile);

                           
                        }
                    }
                }
            }

            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string query = @"UPDATE Friends 
                 SET U_Last_Text = @text 
                 WHERE F_ID = @F_ID AND U_ID = @U_ID";

            using (SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    cmd.Parameters.AddWithValue("@text", textBox4.Text);
                    cmd.Parameters.AddWithValue("@F_ID", F_ID);
                    cmd.Parameters.AddWithValue("@U_ID", U_ID);

                    Con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            
            textBox3.Visible = true;
            textBox3.Text = textBox4.Text;
            label3.Visible = true;
            pictureBox3.Visible = true;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
