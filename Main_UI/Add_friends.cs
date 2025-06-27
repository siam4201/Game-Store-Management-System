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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Runtime.InteropServices;

namespace Main_UI
{
    public partial class Add_friends : Form
    {

       

        private Friends_List currentlySelectedControl = null;

        int user_ID;
        SqlConnection Con;
        public Add_friends(int user_ID)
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
                string query = @"SELECT U.Id, U.UserName, U.ProfilePicturePath FROM Users U
                                WHERE U.Id != @U_ID AND NOT EXISTS ( SELECT 1
    FROM Friends F
    WHERE 
      (F.U_ID = @U_ID AND F.F_ID = U.Id)
      OR 
      (F.F_ID = @U_ID AND F.U_ID = U.Id)
  );";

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

        public void searchfriends(string Username)
        {
            if (!string.IsNullOrEmpty(Username))
            {
                flowLayoutPanel1.Controls.Clear();
                using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                {
                    string query = @"SELECT U.Id, U.UserName, U.ProfilePicturePath FROM Users U
                                WHERE U.Id != @U_ID AND NOT EXISTS ( SELECT 1
                                FROM Friends F
                                WHERE 
                                (F.U_ID = @U_ID AND F.F_ID = U.Id)
                                OR 
                                 (F.F_ID = @U_ID AND F.U_ID = U.Id)
                                    ) AND U.UserName LIKE @SearchName;";
                    try
                    {
                        Con.Open();

                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            cmd.Parameters.AddWithValue("@U_ID", user_ID);
                            cmd.Parameters.AddWithValue("@SearchName", "%" + Username + "%");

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
                textBox1.Text = "\0";
            }

            else
            {
                loadfriends();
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

        public int fid;
        private void fl_ControlClicked(object sender, MouseEventArgs e)
        {
            Friends_List clickedControl = sender as Friends_List;
            string unsername = clickedControl?.Tag?.ToString();
            fid = userid(unsername);


            if (currentlySelectedControl != null)
            {
                currentlySelectedControl.BorderStyle = BorderStyle.None;
            }



            clickedControl.BorderStyle = BorderStyle.FixedSingle;
            currentlySelectedControl = clickedControl;

        }

        private void button1_Click(object sender, EventArgs e)
        {

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                string query = @"insert into Friends(F_ID,U_ID) Values(@FU_ID,@U_ID)";

                Con.Open();

                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    try
                    {
                        cmd.Parameters.AddWithValue("@U_ID", user_ID);
                        cmd.Parameters.AddWithValue("@FU_ID", Convert.ToInt32(fid));
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception E)
                    {
                        MessageBox.Show(E.Message);
                        return;
                    }
                }

                using (SqlCommand secondcmd = new SqlCommand(query, Con))
                {
                    try
                    {
                        secondcmd.Parameters.AddWithValue("@FU_ID", user_ID);
                        secondcmd.Parameters.AddWithValue("@U_ID", Convert.ToInt32(fid));
                        secondcmd.ExecuteNonQuery();
                    }
                    catch (Exception E)
                    {
                        MessageBox.Show(E.Message);
                        return;
                    }
                }
            }

            loadfriends();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            searchfriends(textBox1.Text.Trim());
        }
    }
}
