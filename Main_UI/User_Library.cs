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
    
    public partial class User_Library : Form
    {
        SqlConnection Con;
        private string username;
        public User_Library(string username)
        {
            InitializeComponent();
            this.username = username;
        }

        private void LoadGames()
        {
            flowLayoutPanel1.Controls.Clear(); // Clear existing controls


            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True"))
            {
                Con.Open();
                string query = "SELECT G_Title, G_Price, Image, G_ReleaseDate FROM Games";
                SqlCommand cmd = new SqlCommand(query, Con);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string title = reader["G_Title"].ToString();
                        string price = reader["G_Price"].ToString();
                        string imagePath = reader["Image"].ToString();
                        string Release_Date = reader["G_ReleaseDate"].ToString();



                        Games_List gameslist2 = new Games_List();
                        gameslist2.Icon = Image.FromFile(@imagePath);
                        gameslist2.GameName = title;
                        gameslist2.Price = price;
                        gameslist2.ReleaseDate = Release_Date;

                        flowLayoutPanel1.Controls.Add(gameslist2);
                    }
                }
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            Form1 F1 = new Form1(username);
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
    }
}
