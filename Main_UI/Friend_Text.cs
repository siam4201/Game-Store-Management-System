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

namespace Main_UI
{
    public partial class Friend_Text : Form
    {

        int U_ID;
        int F_ID;
        SqlConnection Con;
        public Friend_Text(int U_ID, int F_ID)
        {

            InitializeComponent();
            this.U_ID = U_ID;
            this .F_ID = F_ID;
            loadtexts();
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
                    try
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

                                textBox2.Text = friendlastMessage;
                                textBox3.Text = userlastMessage;
                                label3.Text = UserName;
                                label2.Text = friendUserName;
                                pictureBox3.Image = Image.FromFile(UserProfile);
                                pictureBox2.Image = Image.FromFile(friendUserProfile);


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
                    try
                    {
                        cmd.Parameters.AddWithValue("@text", textBox4.Text);
                        cmd.Parameters.AddWithValue("@F_ID", F_ID);
                        cmd.Parameters.AddWithValue("@U_ID", U_ID);

                        Con.Open();
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception E)
                    {
                        MessageBox.Show(E.Message);
                        return;
                    }
                }
            }

            string query2 = @"UPDATE Friends 
                 SET M_Last_Text = @text 
                 WHERE F_ID = @F_ID AND U_ID = @U_ID";

            using (SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                using (SqlCommand cmd = new SqlCommand(query2, Con))
                {
                    try
                    {
                        cmd.Parameters.AddWithValue("@text", textBox4.Text);
                        cmd.Parameters.AddWithValue("@U_ID", F_ID);
                        cmd.Parameters.AddWithValue("@F_ID", U_ID);

                        Con.Open();
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception E)
                    {
                        MessageBox.Show(E.Message);
                        return;
                    }
                }
            }

            loadtexts();


        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
