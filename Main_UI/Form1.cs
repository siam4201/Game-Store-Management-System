using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System.Runtime.InteropServices;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static TheArtOfDevHtmlRenderer.Adapters.RGraphicsPath;

namespace Main_UI
{
    public partial class Form1 : Form
    { 
        private int userID;

        public int _userID
        {
            get { return userID; }
            set { userID = value; }
        }

        SqlConnection Con ; //Laptop Change
        public Form1(int userID)
        {
            
            InitializeComponent();
            this.userID = userID;
            loaduser();
            LoadGames();
            button();
            best_seller();



        }

        

        public void loaduser()
        {
            string query = @"SELECT Wallet, ProfilePicturePath FROM Users WHERE Id = @Id";
            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                try
                {
                    Con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, Con))
                    {
                        cmd.Parameters.AddWithValue("@Id", userID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                label8.Text = "$" + reader["Wallet"].ToString();

                                pictureBox3.Image = Image.FromFile(reader["ProfilePicturePath"].ToString());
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

       

        

        private void button6_Click(object sender, EventArgs e)
        {
            loadwithgenre("ACTION");
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void button1_Click(object sender, EventArgs e)
        {

            loadwithgenre("ACTION");
        }

        public void button()
        {


            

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


            


            button14.MouseEnter += (s, e) => button14.ForeColor = Color.FromArgb(197, 195, 198);
            button14.MouseLeave += (s, e) => button14.ForeColor = Color.FromArgb(105, 129, 145);
            //


            button15.MouseEnter += (s, e) => button15.ForeColor = Color.FromArgb(197, 195, 198);
            button15.MouseLeave += (s, e) => button15.ForeColor = Color.FromArgb(105, 129, 145);

        }
        private void button4_Click(object sender, EventArgs e)
        {
            loadwithgenre("ADVENTURE");
        }

        public void loadwithgenre(string loadgenre)
        {
            flowLayoutPanel1.Controls.Clear();
            var games = new List<(int G_Id, string Title, string Price, string Image, string ReleaseDate, string Genre1, string Genre2, string Genre3)>();

            string query = @"SELECT G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate, 
                        GR.Genre1, GR.Genre2, GR.Genre3 
                 FROM Games G 
                 JOIN G_Genre GR ON GR.G_Id = G.G_Id
                  where (Upper(GR.Genre1) = @loadgenre or Upper(GR.Genre2) = @loadgenre OR Upper(GR.Genre3) = @loadgenre) AND G_Flag = 'T'";

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                Con.Open();

                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    try
                    {
                        cmd.Parameters.AddWithValue("@loadgenre", loadgenre);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                games.Add((
                                    Convert.ToInt32(reader["G_Id"]),
                                    reader["G_Title"].ToString(),
                                    reader["G_Price"].ToString(),
                                    reader["Image"].ToString(),
                                    reader["G_ReleaseDate"].ToString(),
                                    reader["Genre1"].ToString(),
                                    reader["Genre2"].ToString(),
                                    reader["Genre3"].ToString()
                                ));
                            }
                        }
                    }
                    catch (Exception E)
                    {
                        MessageBox.Show(E.Message);
                        return;
                    }
                }

                foreach (var game in games)
                {
                    try
                    {
                        bool inLibrary = false;

                        string libQuery = @"SELECT 1 
                            FROM Users U 
                            JOIN Games_Library GL ON GL.Id = U.Id 
                            WHERE U.Id = @userID AND GL.G_Id = @GL_Id";

                        using (SqlCommand checkCmd = new SqlCommand(libQuery, Con))
                        {
                            checkCmd.Parameters.AddWithValue("@userID", userID);
                            checkCmd.Parameters.AddWithValue("@GL_Id", game.G_Id);

                            using (SqlDataReader checkReader = checkCmd.ExecuteReader())
                            {
                                inLibrary = checkReader.HasRows;
                            }
                        }

                        // Create and configure Games_List control
                        Games_List gameslist = new Games_List(userID);
                        gameslist.Icon = Image.FromFile(game.Image);
                        gameslist.GameName = game.Title;
                        gameslist.Price = game.Price;
                        gameslist.ReleaseDate = game.ReleaseDate;

                        if (!string.IsNullOrEmpty(game.Genre1)) gameslist.Tag1 = game.Genre1;
                        if (!string.IsNullOrEmpty(game.Genre2)) gameslist.Tag2 = game.Genre2;
                        else gameslist.Tagcol2 = Color.FromArgb(29, 53, 69);

                        if (!string.IsNullOrEmpty(game.Genre3)) gameslist.Tag3 = game.Genre3;
                        else gameslist.Tagcol3 = Color.FromArgb(29, 53, 69);

                        if (inLibrary)
                        {
                            gameslist.Button1 = "Owned";
                            gameslist.Button1Col = Color.DeepSkyBlue;
                        }

                        flowLayoutPanel1.Controls.Add(gameslist);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading game '{game.Title}' (ID: {game.G_Id}):\n{ex.Message}", "Game Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        // Optionally, log the error to the console or a file
                        Console.WriteLine($"Error loading game '{game.Title}' (ID: {game.G_Id}): {ex.Message}");
                    }
                }
            }
        }

        public void laodwithcategory(int price)
        {
            flowLayoutPanel1.Controls.Clear();
            var games = new List<(int G_Id, string Title, string Price, string Image, string ReleaseDate, string Genre1, string Genre2, string Genre3)>();

            string query = @"SELECT G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate, 
                        GR.Genre1, GR.Genre2, GR.Genre3 
                 FROM Games G 
                 JOIN G_Genre GR ON GR.G_Id = G.G_Id
                  where G_Price <= @price AND G_Flag = 'T'";

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                Con.Open();

                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    try
                    {
                        cmd.Parameters.AddWithValue("@price", price);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                games.Add((
                                    Convert.ToInt32(reader["G_Id"]),
                                    reader["G_Title"].ToString(),
                                    reader["G_Price"].ToString(),
                                    reader["Image"].ToString(),
                                    reader["G_ReleaseDate"].ToString(),
                                    reader["Genre1"].ToString(),
                                    reader["Genre2"].ToString(),
                                    reader["Genre3"].ToString()
                                ));
                            }
                        }
                    }
                    catch (Exception E)
                    {
                        MessageBox.Show(E.Message);
                        return;
                    }
                }

                foreach (var game in games)
                {
                    try
                    {
                        bool inLibrary = false;

                        string libQuery = @"SELECT 1 
                            FROM Users U 
                            JOIN Games_Library GL ON GL.Id = U.Id 
                            WHERE U.Id = @userID AND GL.G_Id = @GL_Id";

                        using (SqlCommand checkCmd = new SqlCommand(libQuery, Con))
                        {
                            checkCmd.Parameters.AddWithValue("@userID", userID);
                            checkCmd.Parameters.AddWithValue("@GL_Id", game.G_Id);

                            using (SqlDataReader checkReader = checkCmd.ExecuteReader())
                            {
                                inLibrary = checkReader.HasRows;
                            }
                        }

                        // Create and configure Games_List control
                        Games_List gameslist = new Games_List(userID);
                        gameslist.Icon = Image.FromFile(game.Image);
                        gameslist.GameName = game.Title;
                        gameslist.Price = game.Price;
                        gameslist.ReleaseDate = game.ReleaseDate;

                        if (!string.IsNullOrEmpty(game.Genre1)) gameslist.Tag1 = game.Genre1;
                        if (!string.IsNullOrEmpty(game.Genre2)) gameslist.Tag2 = game.Genre2;
                        else gameslist.Tagcol2 = Color.FromArgb(29, 53, 69);

                        if (!string.IsNullOrEmpty(game.Genre3)) gameslist.Tag3 = game.Genre3;
                        else gameslist.Tagcol3 = Color.FromArgb(29, 53, 69);

                        if (inLibrary)
                        {
                            gameslist.Button1 = "Owned";
                            gameslist.Button1Col = Color.DeepSkyBlue;
                        }

                        flowLayoutPanel1.Controls.Add(gameslist);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading game '{game.Title}' (ID: {game.G_Id}):\n{ex.Message}", "Game Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        // Optionally, log the error to the console or a file
                        Console.WriteLine($"Error loading game '{game.Title}' (ID: {game.G_Id}): {ex.Message}");
                    }
                }
            }
        }

        public void best_seller()
        {
            string query = @"SELECT TOP 1 G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate, 
             GR.Genre1, GR.Genre2, GR.Genre3
FROM Games G
JOIN G_Genre GR ON GR.G_Id = G.G_Id
WHERE G.G_Flag = 'T'
ORDER BY G.Sales DESC, G.G_Id ASC; ";

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                try
                {
                    Con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, Con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {


                            label3.Text = reader["G_Title"].ToString();

                            pictureBox1.Image = Image.FromFile(reader["Image"].ToString());
                            Console.WriteLine("Genre1: " + reader["Genre1"]);
                            Console.WriteLine("Genre2: " + reader["Genre2"]);
                            Console.WriteLine("Genre3: " + reader["Genre3"]);


                            if (!string.IsNullOrEmpty(reader["Genre1"].ToString()))
                            {
                                label4.Text = reader["Genre1"].ToString();
                            }

                            if (!string.IsNullOrWhiteSpace(reader["Genre2"].ToString()))
                            {
                                label5.Text = reader["Genre2"].ToString();
                            }
                            else
                            {
                                label5.Text = "\0";
                                label5.BackColor = Color.FromArgb(70, 73, 76);
                                label5.ForeColor = Color.FromArgb(70, 73, 76);
                            }
                            if (!string.IsNullOrWhiteSpace(reader["Genre3"].ToString()))
                            {
                                label6.Text = reader["Genre3"].ToString();
                            }
                            else
                            {
                                label6.Text = "\0";
                                label6.BackColor = Color.FromArgb(70, 73, 76);
                                label6.ForeColor = Color.FromArgb(70, 73, 76);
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

        private void button7_Click(object sender, EventArgs e)
        {
            loadwithgenre("SCI-FI");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            loadwithgenre("FPS");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            loadwithgenre("HORROR");
        }

        private void button10_Click(object sender, EventArgs e)
        {
            loadwithgenre("Puzzle");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            laodwithcategory(0);
        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {
            laodwithcategory(30);
        }

        private void button15_Click(object sender, EventArgs e)
        {
            laodwithcategory(10);
        }

        private void games_List1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        
        private void button5_Click(object sender, EventArgs e)
        {
            string Search = textBox1.Text.Trim();
            search(Search);
        }

        
        public void LoadGames()
        {
            flowLayoutPanel1.Controls.Clear();
            var games = new List<(int G_Id, string Title, string Price, string Image, string ReleaseDate, string Genre1, string Genre2, string Genre3)>();

            string query = @"SELECT G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate, 
                        GR.Genre1, GR.Genre2, GR.Genre3 
                 FROM Games G 
                 JOIN G_Genre GR ON GR.G_Id = G.G_Id
                 where G_Flag = 'T'";

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                try
                {
                    Con.Open();

                    using (SqlCommand cmd = new SqlCommand(query, Con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            games.Add((
                                Convert.ToInt32(reader["G_Id"]),
                                reader["G_Title"].ToString(),
                                reader["G_Price"].ToString(),
                                reader["Image"].ToString(),
                                reader["G_ReleaseDate"].ToString(),
                                reader["Genre1"].ToString(),
                                reader["Genre2"].ToString(),
                                reader["Genre3"].ToString()
                            ));
                        }
                    }
                }
                catch (Exception E)
                {
                    MessageBox.Show(E.Message);
                    return;
                }

                // Step 2: Query each game's library status
                foreach (var game in games)
                {
                    try
                    {
                        bool inLibrary = false;

                        string libQuery = @"SELECT 1 
                            FROM Users U 
                            JOIN Games_Library GL ON GL.Id = U.Id 
                            WHERE U.ID = @userID AND GL.G_Id = @GL_Id";

                        using (SqlCommand checkCmd = new SqlCommand(libQuery, Con))
                        {
                            checkCmd.Parameters.AddWithValue("@userID", userID);
                            checkCmd.Parameters.AddWithValue("@GL_Id", game.G_Id);

                            using (SqlDataReader checkReader = checkCmd.ExecuteReader())
                            {
                                inLibrary = checkReader.HasRows;
                            }
                        }

                        // Create and configure Games_List control
                        Games_List gameslist = new Games_List(userID);
                        gameslist.Icon = Image.FromFile(game.Image);
                        gameslist.GameName = game.Title;
                        gameslist.Price = game.Price;
                        gameslist.ReleaseDate = game.ReleaseDate;

                        if (!string.IsNullOrEmpty(game.Genre1)) gameslist.Tag1 = game.Genre1;
                        if (!string.IsNullOrEmpty(game.Genre2)) gameslist.Tag2 = game.Genre2;
                        else gameslist.Tagcol2 = Color.FromArgb(29, 53, 69);

                        if (!string.IsNullOrEmpty(game.Genre3)) gameslist.Tag3 = game.Genre3;
                        else gameslist.Tagcol3 = Color.FromArgb(29, 53, 69);

                        if (inLibrary)
                        {
                            gameslist.Button1 = "Owned";
                            gameslist.Button1Col = Color.DeepSkyBlue;
                        }

                        flowLayoutPanel1.Controls.Add(gameslist);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading game '{game.Title}' (ID: {game.G_Id}):\n{ex.Message}", "Game Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        // Optionally, log the error to the console or a file
                        Console.WriteLine($"Error loading game '{game.Title}' (ID: {game.G_Id}): {ex.Message}");
                    }
                }
            }
            loaduser();
        }


        public void search(string Game_Name)
        {
            if (!string.IsNullOrEmpty(Game_Name))
            {
                flowLayoutPanel1.Controls.Clear();
                var games = new List<(int G_Id, string Title, string Price, string Image, string ReleaseDate, string Genre1, string Genre2, string Genre3)>();

                string query = @"SELECT G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate, 
                        GR.Genre1, GR.Genre2, GR.Genre3 
                 FROM Games G 
                 JOIN G_Genre GR ON GR.G_Id = G.G_Id
                 where G_Title LIKE @Game_Name AND G_Flag = 'T'";

                using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                {
                    try
                    {
                        Con.Open();

                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            cmd.Parameters.AddWithValue("@Game_Name", "%" + Game_Name + "%");
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    games.Add((
                                        Convert.ToInt32(reader["G_Id"]),
                                        reader["G_Title"].ToString(),
                                        reader["G_Price"].ToString(),
                                        reader["Image"].ToString(),
                                        reader["G_ReleaseDate"].ToString(),
                                        reader["Genre1"].ToString(),
                                        reader["Genre2"].ToString(),
                                        reader["Genre3"].ToString()
                                    ));
                                }
                            }
                        }
                    }
                    catch (Exception E)
                    {
                        MessageBox.Show(E.Message);
                        return;
                    }

                    // Step 2: Query each game's library status
                    foreach (var game in games)
                    {
                        try
                        {
                            bool inLibrary = false;

                            string libQuery = @"SELECT 1 
                            FROM Users U 
                            JOIN Games_Library GL ON GL.Id = U.Id 
                            WHERE U.ID = @userID AND GL.G_Id = @GL_Id";

                            using (SqlCommand checkCmd = new SqlCommand(libQuery, Con))
                            {
                                checkCmd.Parameters.AddWithValue("@userID", userID);
                                checkCmd.Parameters.AddWithValue("@GL_Id", game.G_Id);

                                using (SqlDataReader checkReader = checkCmd.ExecuteReader())
                                {
                                    inLibrary = checkReader.HasRows;
                                }
                            }

                            // Create and configure Games_List control
                            Games_List gameslist = new Games_List(userID);
                            gameslist.Icon = Image.FromFile(game.Image);
                            gameslist.GameName = game.Title;
                            gameslist.Price = game.Price;
                            gameslist.ReleaseDate = game.ReleaseDate;

                            if (!string.IsNullOrEmpty(game.Genre1)) gameslist.Tag1 = game.Genre1;
                            if (!string.IsNullOrEmpty(game.Genre2)) gameslist.Tag2 = game.Genre2;
                            else gameslist.Tagcol2 = Color.FromArgb(29, 53, 69);

                            if (!string.IsNullOrEmpty(game.Genre3)) gameslist.Tag3 = game.Genre3;
                            else gameslist.Tagcol3 = Color.FromArgb(29, 53, 69);

                            if (inLibrary)
                            {
                                gameslist.Button1 = "Owned";
                                gameslist.Button1Col = Color.DeepSkyBlue;
                            }

                            flowLayoutPanel1.Controls.Add(gameslist);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error loading game '{game.Title}' (ID: {game.G_Id}):\n{ex.Message}", "Game Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            // Optionally, log the error to the console or a file
                            Console.WriteLine($"Error loading game '{game.Title}' (ID: {game.G_Id}): {ex.Message}");
                        }
                    }
                }
                loaduser();
                textBox1.Text = "\0";
            }

            else 
            {
                LoadGames();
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
            User_Library UL = new User_Library(userID);
            UL.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button18_Click(object sender, EventArgs e)
        {
            Add_Fund af = new Add_Fund(userID);
            af.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            loaduser();
            LoadGames();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Friends_Tab ft = new Friends_Tab(userID);
            ft.Show();
        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            LoginForm lf = new LoginForm();
            lf.Show();
            this.Hide();
        }
    }
}
