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
    public partial class Friends_Tab : Form
    {
        SqlConnection Con;
        int user_ID;
        private Friends_List currentlySelectedControl = null;
        public Friends_Tab(int user_ID)
        {
            InitializeComponent();
            this.user_ID = user_ID;
            loadfriends();
        }

        

        public void loadfriends()
        {
            flowLayoutPanel1.Controls.Clear();
            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                string query = @"SELECT U.UserName, U.ProfilePicturePath FROM Friends F JOIN Users U ON F.F_ID = U.Id WHERE F.U_ID = @U_ID";

                try
                {
                    Con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, Con))
                    {
                        cmd.Parameters.AddWithValue("@U_ID", user_ID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Friends_List fl = new Friends_List();
                                fl.Game_Name = reader["UserName"].ToString();
                                fl.image = Image.FromFile(reader["ProfilePicturePath"].ToString());
                                fl.Tag = reader["UserName"].ToString();
                                fl.ControlClicked += fl_ControlClicked;
                                flowLayoutPanel1.Controls.Add(fl);
                            }
                        }
                    }
                }
                catch (Exception E)
                {
                    MessageBox.Show(E.Message);
                    return;
                }
            }


        }

        public int userid(string unsername)
        {
            string userId = "";

            using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                string query = "SELECT Id FROM Users WHERE UserName = @username";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        cmd.Parameters.AddWithValue("@username", unsername); // assume userName is defined

                        con.Open();
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            userId = result.ToString();
                        }
                    }
                    catch (Exception E)
                    {
                        MessageBox.Show(E.Message);
                    }
                }
            }

            return Convert.ToInt32(userId);
        }
        private void fl_ControlClicked(object sender, MouseEventArgs e)
        {
            Friends_List clickedControl = sender as Friends_List;
            string tag = clickedControl?.Tag?.ToString();
            Friend_Text ft = new Friend_Text(user_ID, userid(tag));
            ft.Show();
            
            if (currentlySelectedControl != null)
            {
                currentlySelectedControl.BorderStyle = BorderStyle.None;
            }



            clickedControl.BorderStyle = BorderStyle.FixedSingle;
            currentlySelectedControl = clickedControl;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add_friends af = new Add_friends(user_ID);
            af.Show();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }

    
}
