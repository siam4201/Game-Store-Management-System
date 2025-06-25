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
using Microsoft.IdentityModel.Tokens;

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
            
        }

        public void loaduser()
        {
            string query = @"SELECT Wallet, ProfilePicturePath FROM Users WHERE Id = @Id";
            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True"))
            {
                Con.Open();
                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    cmd.Parameters.AddWithValue("@Id", userID);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            label8.Text ="$" + reader["Wallet"].ToString();

                            pictureBox3.Image = Image.FromFile(reader["ProfilePicturePath"].ToString());
                        }
                    }
                }

            }
        }

       

        private void button2_Click(object sender, EventArgs e)
        {

            flowLayoutPanel1.Controls.Clear();
            var games = new List<(int G_Id, string Title, string Price, string Image, string ReleaseDate, string Genre1, string Genre2, string Genre3)>();

            string query = @"SELECT G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate, 
                        GR.Genre1, GR.Genre2, GR.Genre3 
                 FROM Games G 
                 JOIN G_Genre GR ON GR.G_Id = G.G_Id
                  where Upper(GR.Genre1) = 'ADVENTURE' OR Upper(GR.Genre2) = 'ADVENTURE' OR Upper(GR.Genre3) = 'ADVENTURE'";

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True"))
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

                // Step 2: Query each game's library status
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
                        else gameslist.Tagcol2 = Color.FromArgb(39, 63, 79);

                        if (!string.IsNullOrEmpty(game.Genre3)) gameslist.Tag3 = game.Genre3;
                        else gameslist.Tagcol3 = Color.FromArgb(39, 63, 79);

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

        private void button6_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            var games = new List<(int G_Id, string Title, string Price, string Image, string ReleaseDate, string Genre1, string Genre2, string Genre3)>();

            string query = @"SELECT G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate, 
                        GR.Genre1, GR.Genre2, GR.Genre3 
                 FROM Games G 
                 JOIN G_Genre GR ON GR.G_Id = G.G_Id
                  where Upper(GR.Genre1) = 'ACTION' OR Upper(GR.Genre2) = 'ACTION' OR Upper(GR.Genre3) = 'ACTION'";

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True"))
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
                        else gameslist.Tagcol2 = Color.FromArgb(39, 63, 79);

                        if (!string.IsNullOrEmpty(game.Genre3)) gameslist.Tag3 = game.Genre3;
                        else gameslist.Tagcol3 = Color.FromArgb(39, 63, 79);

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

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            var games = new List<(int G_Id, string Title, string Price, string Image, string ReleaseDate, string Genre1, string Genre2, string Genre3)>();

            string query = @"SELECT G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate, 
                        GR.Genre1, GR.Genre2, GR.Genre3 
                 FROM Games G 
                 JOIN G_Genre GR ON GR.G_Id = G.G_Id
                  where Upper(GR.Genre1) = 'ACTION' OR Upper(GR.Genre2) = 'ACTION' OR Upper(GR.Genre3) = 'ACTION'";

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True"))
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
                        else gameslist.Tagcol2 = Color.FromArgb(39, 63, 79);

                        if (!string.IsNullOrEmpty(game.Genre3)) gameslist.Tag3 = game.Genre3;
                        else gameslist.Tagcol3 = Color.FromArgb(39, 63, 79);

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
        private void button4_Click(object sender, EventArgs e)
        {

            flowLayoutPanel1.Controls.Clear();
            var games = new List<(int G_Id, string Title, string Price, string Image, string ReleaseDate, string Genre1, string Genre2, string Genre3)>();

            string query = @"SELECT G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate, 
                        GR.Genre1, GR.Genre2, GR.Genre3 
                 FROM Games G 
                 JOIN G_Genre GR ON GR.G_Id = G.G_Id
                  where Upper(GR.Genre1) = 'ADVENTURE' OR Upper(GR.Genre2) = 'ADVENTURE' OR Upper(GR.Genre3) = 'ADVENTURE'";

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True"))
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

                // Step 2: Query each game's library status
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
                        else gameslist.Tagcol2 = Color.FromArgb(39, 63, 79);

                        if (!string.IsNullOrEmpty(game.Genre3)) gameslist.Tag3 = game.Genre3;
                        else gameslist.Tagcol3 = Color.FromArgb(39, 63, 79);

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

        private void button7_Click(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();
            var games = new List<(int G_Id, string Title, string Price, string Image, string ReleaseDate, string Genre1, string Genre2, string Genre3)>();

            string query = @"SELECT G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate, 
                        GR.Genre1, GR.Genre2, GR.Genre3 
                 FROM Games G 
                 JOIN G_Genre GR ON GR.G_Id = G.G_Id
                  where Upper(GR.Genre1) = 'SCI-FI' or Upper(GR.Genre2) = 'SCI-FI' OR Upper(GR.Genre3) = 'SCI-FI'";

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True"))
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
                        else gameslist.Tagcol2 = Color.FromArgb(39, 63, 79);

                        if (!string.IsNullOrEmpty(game.Genre3)) gameslist.Tag3 = game.Genre3;
                        else gameslist.Tagcol3 = Color.FromArgb(39, 63, 79);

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
           
        }

        
        public void LoadGames()
        {
            flowLayoutPanel1.Controls.Clear();
            var games = new List<(int G_Id, string Title, string Price, string Image, string ReleaseDate, string Genre1, string Genre2, string Genre3)>();

            string query = @"SELECT G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate, 
                        GR.Genre1, GR.Genre2, GR.Genre3 
                 FROM Games G 
                 JOIN G_Genre GR ON GR.G_Id = G.G_Id";

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True"))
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
                        else gameslist.Tagcol2 = Color.FromArgb(39, 63, 79);

                        if (!string.IsNullOrEmpty(game.Genre3)) gameslist.Tag3 = game.Genre3;
                        else gameslist.Tagcol3 = Color.FromArgb(39, 63, 79);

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
            this.Show();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
