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
    public partial class Form1 : Form
    {
        private String username;
        SqlConnection Con;
        public Form1(String username)
        {
            InitializeComponent();
            this.username = username;
            LoadGames();
            button();
        }

        public void button()
        {
            

            button1.MouseEnter += (s, e) => button1.ForeColor = Color.FromArgb(197, 195, 198);
            button1.MouseLeave += (s, e) => button1.ForeColor = Color.FromArgb(105, 129, 145);
            //
            
            
            button2.MouseEnter += (s, e) => button2.ForeColor = Color.FromArgb(197, 195, 198);
            button2.MouseLeave += (s, e) => button2.ForeColor = Color.FromArgb(105, 129, 145);
            //
            

            button4.MouseEnter += (s, e) => button4.ForeColor = Color.FromArgb(197, 195, 198);
            button4.MouseLeave += (s, e) => button4.ForeColor = Color.FromArgb(105, 129, 145);
            //
            

            button6.MouseEnter += (s, e) => button6.ForeColor = Color.FromArgb(197, 195, 198);
            button6.MouseLeave += (s, e) => button6.ForeColor = Color.FromArgb(105, 129, 145);
            //
            

            button7.MouseEnter += (s, e) => button7.ForeColor = Color.FromArgb(197, 195, 198);
            button7.MouseLeave += (s, e) => button7.ForeColor = Color.FromArgb(105, 129, 145);
            //
            

            button8.MouseEnter += (s, e) => button8.ForeColor = Color.FromArgb(197, 195, 198);
            button8.MouseLeave += (s, e) => button8.ForeColor = Color.FromArgb(105, 129, 145);
            //
            

            button9.MouseEnter += (s, e) => button9.ForeColor = Color.FromArgb(197, 195, 198);
            button9.MouseLeave += (s, e) => button9.ForeColor = Color.FromArgb(105, 129, 145);
            //
            

            button10.MouseEnter += (s, e) => button10.ForeColor = Color.FromArgb(197, 195, 198);
            button10.MouseLeave += (s, e) => button10.ForeColor = Color.FromArgb(105, 129, 145);
            //
            

            button12.MouseEnter += (s, e) => button12.ForeColor = Color.FromArgb(197, 195, 198);
            button12.MouseLeave += (s, e) => button12.ForeColor = Color.FromArgb(105, 129, 145);
            //
            

            button13.MouseEnter += (s, e) => button13.ForeColor = Color.FromArgb(197, 195, 198);
            button13.MouseLeave += (s, e) => button13.ForeColor = Color.FromArgb(105, 129, 145);
            //
            

            button14.MouseEnter += (s, e) => button14.ForeColor = Color.FromArgb(197, 195, 198);
            button14.MouseLeave += (s, e) => button14.ForeColor = Color.FromArgb(105, 129, 145);
            //
            

            button15.MouseEnter += (s, e) => button15.ForeColor = Color.FromArgb(197, 195, 198);
            button15.MouseLeave += (s, e) => button15.ForeColor = Color.FromArgb(105, 129, 145);
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Games_List gameslist1 = new Games_List();
            //gameslist1.Icon = Image.FromFile(@"C:\Users\siams\Downloads\CSharp Project\Cover Art\tu-bui-titanfall-box-cover-02.jpg");
            gameslist1.GameName = "TitanFall 2";
            gameslist1.Price = "$50";
            gameslist1.ReleaseDate = "28/10/2016";
            gameslist1.Tag1 = "Action";
            gameslist1.Tag2 = "Adventure";

            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.Controls.Add(gameslist1);
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            Games_List gameslist1 = new Games_List();
            //gameslist1.Icon = Image.FromFile(@"C:\Users\siams\Downloads\CSharp Project\Cover Art\tu-bui-titanfall-box-cover-02.jpg");
            gameslist1.GameName = "TitanFall 2";
            gameslist1.Price = "$50";
            gameslist1.ReleaseDate = "28/10/2016";
            gameslist1.Tag1 = "Action";
            gameslist1.Tag2 = "Adventure";

            Games_List gameslist2 = new Games_List();
            //gameslist2.Icon = Image.FromFile(@"C:\Users\siams\Downloads\CSharp Project\Cover Art\hero_1562700397.png");
            gameslist2.GameName = "Mortal Kombat";
            gameslist2.Price = "$40";
            gameslist2.ReleaseDate = "7/4/2015";
            gameslist2.Tag1 = "Action";


            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.Controls.Add(gameslist1);
            flowLayoutPanel1.Controls.Add(gameslist2);

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {

        }

        private void games_List1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        
        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.ToUpper() == "TITANFALL 2")
            {
                Games_List gameslist1 = new Games_List();
                //gameslist1.Icon = Image.FromFile(@"C:\Users\siams\Downloads\CSharp Project\Cover Art\tu-bui-titanfall-box-cover-02.jpg");
                gameslist1.GameName = "TitanFall 2";
                gameslist1.Price = "$50";
                gameslist1.ReleaseDate = "28/10/2016";
                gameslist1.Tag1 = "Action";
                gameslist1.Tag2 = "Adventure";

                flowLayoutPanel1.Controls.Clear();
                flowLayoutPanel1.Controls.Add(gameslist1);
            }

            else if (textBox1.Text.ToUpper() == "MORTAL KOMBAT X")
            {
                Games_List gameslist2 = new Games_List();
                //gameslist2.Icon = Image.FromFile(@"C:\Users\siams\Downloads\CSharp Project\Cover Art\hero_1562700397.png");
                gameslist2.GameName = "Mortal Kombat";
                gameslist2.Price = "$40";
                gameslist2.ReleaseDate = "7/4/2015";
                gameslist2.Tag1 = "Action";


                flowLayoutPanel1.Controls.Clear();
                flowLayoutPanel1.Controls.Add(gameslist2);
            }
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
        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {
            User_Library UL = new User_Library(username);
            UL.Show();
            this.Show();
        }
    }
}
