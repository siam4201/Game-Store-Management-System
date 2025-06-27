using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using System.Windows.Forms;
using Microsoft.Data;
using Microsoft.Data.SqlClient;
using System.Web.Hosting;







namespace Main_UI
{
    
    public partial class User_Library : Form
    {

        private Library_List currentlySelectedControl = null;
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");
        private int userid;
        public User_Library(int userid)
        {
            InitializeComponent();
            this.userid = userid;
            LoadGames();
            loaduser();
        }

        

        public void loaduser()
        {
            string query = @"SELECT Wallet, ProfilePicturePath FROM Users WHERE Id = @Id";
            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                Con.Open();
                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    try
                    {
                        cmd.Parameters.AddWithValue("@Id", userid);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                label4.Text = "$" + reader["Wallet"].ToString();

                                pictureBox3.Image = Image.FromFile(reader["ProfilePicturePath"].ToString());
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

        private void LoadGames()
        {
            flowLayoutPanel1.Controls.Clear(); // Clear existing controls


            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                List<int> gameIds = new List<int>();
                try
                {
                    Con.Open();
                    string query = "SELECT GL.G_Id from Games_Library GL where GL.Id = @UserID";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.Parameters.AddWithValue("@UserID", userid);
                    

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string id = reader["G_Id"].ToString();
                            gameIds.Add(Int32.Parse(id));
                        }
                    }
                }
                catch (Exception E)
                {
                    MessageBox.Show(E.Message);
                    return;
                }
                try
                {
                    string query2 = "SELECT G_Title,Image from Games where G_Id = @GamesID AND G_Flag = 'T'";
                    SqlCommand secondcmd = new SqlCommand(query2, Con);

                    foreach (int gameId in gameIds)
                    {
                        secondcmd.Parameters.Clear();
                        secondcmd.Parameters.AddWithValue("@GamesID", gameId);
                        using (SqlDataReader reader = secondcmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string title = reader["G_Title"].ToString();
                                string image = reader["Image"].ToString();


                                Library_List ll = new Library_List();
                                ll.GameName = title;
                                ll.Icon = Image.FromFile(image);
                                ll.Tag = gameId.ToString();
                                ll.ControlClicked += ll_ControlClicked;
                                flowLayoutPanel1.Controls.Add(ll);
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

        private void ll_ControlClicked(object sender, MouseEventArgs e)
        {
            Library_List clickedControl = sender as Library_List;
            string tag = clickedControl?.Tag?.ToString();


            button1.Text = "Play";
            button1.BackColor = Color.FromArgb(254, 119, 67);
            play = false;


            if (currentlySelectedControl != null)
            {
                currentlySelectedControl.BorderStyle = BorderStyle.None;
            }



            clickedControl.BorderStyle = BorderStyle.FixedSingle;
            currentlySelectedControl = clickedControl;

            string image;
            string date;
            string description;
            string genre1;
            string genre2;
            string genre3;
            string size;

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                try
                {
                    Con.Open();
                    string query = "SELECT G.Image, G.G_Releasedate, G.Description,G.G_Size, GG.Genre1, GG.Genre2, GG.Genre3 FROM Games G join G_Genre GG ON GG.G_Id = @G_Id where G.G_Id = @G_Id";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.Parameters.AddWithValue("@G_Id", Convert.ToInt32(tag));
                    List<int> gameIds = new List<int>();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            image = reader["Image"].ToString();
                            pictureBox1.Image = Image.FromFile(image);
                            date = reader["G_Releasedate"].ToString();
                            label3.Text = date;
                            description = reader["Description"].ToString();
                            textBox1.Text = description;
                            genre1 = reader["Genre1"].ToString();
                            lbl_tag3.Text = genre1;
                            size = reader["G_Size"].ToString();
                            label5.Text = size + "GB";

                            if (!string.IsNullOrEmpty(reader["Genre2"].ToString()))
                            {
                                genre2 = reader["Genre2"].ToString();
                                label1.Text = genre2;
                                label1.BackColor = Color.FromArgb(76, 92, 104);
                                label1.ForeColor = Color.FromArgb(197, 195, 198);
                            }
                            else
                            {
                                genre2 = null;
                                label1.BackColor = Color.FromArgb(29, 53, 69);
                                label1.ForeColor = Color.FromArgb(29, 53, 69);
                            }

                            if (!string.IsNullOrEmpty(reader["Genre3"].ToString()))
                            {
                                genre3 = reader["Genre3"].ToString();
                                label2.Text = genre3;
                                label2.BackColor = Color.FromArgb(76, 92, 104);
                                label2.ForeColor = Color.FromArgb(197, 195, 198);
                            }
                            else
                            {
                                genre3 = null;
                                label2.BackColor = Color.FromArgb(29, 53, 69);
                                label2.ForeColor = Color.FromArgb(29, 53, 69);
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
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            Form1 F1 = new Form1(userid);
            F1.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Add_Fund af = new Add_Fund(userid);
            af.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            loaduser();
            LoadGames();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();  
            loginForm.Show();
            this.Hide();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Friends_Tab ft = new Friends_Tab(userid);
            ft.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        bool play = false;
        private void button1_Click(object sender, EventArgs e)
        {
            if (!play)
            {
                button1.Text = "Playing";
                button1.BackColor = Color.DeepSkyBlue;
                play = true;
            }
            else 
            {
                button1.Text = "Play";
                button1.BackColor = Color.FromArgb(254, 119, 67);
                play = false;
            }
        }
    }
}
