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
    public partial class Manage_Users : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;




        SqlConnection Con;
        string username;
        public Manage_Users()
        {
            this.MouseDown += DragArea_MouseDown;
            InitializeComponent();
            loadusers();
        }


        private void DragArea_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        public void loadusers()
        {
            flowLayoutPanel1.Controls.Clear();
            string query = @"Select UserName, Flag, Ban,ProfilePicturePath from Users";

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                Con.Open();
                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string name = reader["UserName"].ToString();
                            string Flag = reader["Flag"].ToString();
                            string Ban = reader["Ban"].ToString();
                            string image = reader["ProfilePicturePath"].ToString();

                            Users_List ul = new Users_List();
                            ul.Tag = name;
                            ul.getname = name;
                            ul.Icon = Image.FromFile(image);
                            if (Ban == "T")
                            {
                                ul.get_ban_state = "Banned";
                            }
                            else
                            {
                                ul.get_ban_state = "UnBanned";
                            }

                            if (Flag == "F")
                            {
                                ul.get_del_state  = "Deleted";
                            }
                            else
                            {
                                ul.get_del_state  = "Not Deleted";
                            }
                            ul.ControlClicked += ul_ControlClicked;
                            flowLayoutPanel1.Controls.Add(ul);
                        }
                    }
                }
            }
        }

        public void search(string username)
        {
            if (!string.IsNullOrEmpty(username))
            {
                flowLayoutPanel1.Controls.Clear();
                string query = @"Select UserName, Flag, Ban,ProfilePicturePath from Users where UserName LIKE @UserName";

                using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                {
                    Con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, Con))
                    {
                        cmd.Parameters.AddWithValue("@UserName", username);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string name = reader["UserName"].ToString();
                                string Flag = reader["Flag"].ToString();
                                string Ban = reader["Ban"].ToString();
                                string image = reader["ProfilePicturePath"].ToString();

                                Users_List ul = new Users_List();
                                ul.Tag = name;
                                ul.getname = name;
                                ul.Icon = Image.FromFile(image);
                                if (Ban == "T")
                                {
                                    ul.get_ban_state = "Banned";
                                }
                                else
                                {
                                    ul.get_ban_state = "UnBanned";
                                }

                                if (Flag == "F")
                                {
                                    ul.get_del_state = "Deleted";
                                }
                                else
                                {
                                    ul.get_del_state = "Not Deleted";
                                }
                                ul.ControlClicked += ul_ControlClicked;
                                flowLayoutPanel1.Controls.Add(ul);
                            }
                        }
                    }
                }
                textBox1.Text = "\0";
            }
            else 
            {
                loadusers();
            }
        }

        private void ul_ControlClicked(object sender, MouseEventArgs e)
        {
            Users_List clickedControl = sender as Users_List;
            username = clickedControl?.Tag?.ToString();
            Console.WriteLine(username);

        }

        public string checkBan(string username)
        {
            char flag = 'F';
            char ban = 'T';

            using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                string query = "SELECT Flag, Ban FROM Users WHERE UserName = @UserName";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    
                    cmd.Parameters.AddWithValue("@UserName", username);
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (reader["Flag"] != DBNull.Value)
                                flag = Convert.ToChar(reader["Flag"]);

                            if (reader["Ban"] != DBNull.Value)
                                ban = Convert.ToChar(reader["Ban"]);
                        }
                    }
                }
            }

            if (ban == 'T')
            {
                return "Banned";
            }
            else
            {
                return "Allowd";
            }

        }

        public string checkflag(string username)
        {
            char flag = 'F';
            char ban = 'T';

            using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                string query = "SELECT Flag, Ban FROM Users WHERE UserName = @UserName";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserName", username);

                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (reader["Flag"] != DBNull.Value)
                                flag = Convert.ToChar(reader["Flag"]);

                            if (reader["Ban"] != DBNull.Value)
                                ban = Convert.ToChar(reader["Ban"]);
                        }
                    }
                }
            }

            if (flag == 'F')
            {
                return "Deleted";
            }
            else
            {
                return "Allowd";
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to Ban/Unban the user","Confirmation",MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string check = checkBan(username);
                using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                {
                    Con.Open();
                    if (check == "Banned")
                    {
                        string query = @"update users set ban = 'F' where Username = @Username";
                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            cmd.Parameters.AddWithValue("@Username", username);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    else
                    {
                        string query = @"update users set ban = 'T' where Username = @Username";
                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            cmd.Parameters.AddWithValue("@Username", username);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                loadusers();
            }
            else
            {
                return;
            }

            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to Delete/Restore the user", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string check = checkflag(username);
                using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                {
                    Con.Open();
                    if (check == "Deleted")
                    {
                        string query = @"update users set flag = 'T' where Username = @Username";
                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            cmd.Parameters.AddWithValue("@Username", username);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    else
                    {
                        string query = @"update users set flag = 'F' where Username = @Username";
                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            cmd.Parameters.AddWithValue("@Username", username);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                loadusers();
            }
            else
            {
                return;
            }
            
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            search(textBox1.Text.Trim());
        }
    }
}
