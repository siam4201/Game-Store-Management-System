using Guna.UI2.WinForms.Suite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Runtime.InteropServices;
using Microsoft.IdentityModel.Tokens;





namespace Main_UI
{
    public partial class Add_Games : Form
    {
        private int dev_id;
        SqlConnection Con;
        int genre = 0;
        string Game_Id;
        private Dev_Game_List currentlySelectedControl = null;
        public Add_Games(int dev_id)
        {
            InitializeComponent();
            this.dev_id = dev_id;
            loadgames();
            

        }

        public Add_Games()
        {
            InitializeComponent();
            loadgames();
            register_btn.Enabled = false;
            register_btn.BackColor = Color.FromArgb(197, 195, 198);
            register_btn.ForeColor = Color.FromArgb(197, 195, 198);
            register_btn.Text = "\0";


        }



        public void loadgames()
        {
            if (dev_id != 0)
            {
                flowLayoutPanel1.Controls.Clear();
                string query = @"SELECT G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate,G.G_Size, 
                        GR.Genre1, GR.Genre2, GR.Genre3 
                 FROM Games G 
                 JOIN G_Genre GR ON GR.G_Id = G.G_Id
                 where G.Id = @ID AND G_Flag = 'T'"
                ;

                using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                {

                    using (SqlCommand cmd = new SqlCommand(query, Con))
                    {
                        try
                        {
                            Con.Open();
                            cmd.Parameters.AddWithValue("@ID", dev_id);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    string Name = reader["G_Title"].ToString();
                                    string price = reader["G_Price"].ToString();
                                    string image = reader["Image"].ToString();
                                    string Date = reader["G_ReleaseDate"].ToString();
                                    string Size = reader["G_Size"].ToString();
                                    string genre1 = reader["Genre1"].ToString();
                                    string genre2 = reader["Genre2"].ToString();
                                    string genre3 = reader["Genre3"].ToString();
                                    string G_Id = reader["G_Id"].ToString();

                                    Dev_Game_List dgl = new Dev_Game_List();
                                    dgl.GameName = Name;
                                    dgl.Price = "$" + price;
                                    dgl.Icon = Image.FromFile(image);
                                    dgl.ReleaseDate = Date;
                                    dgl.size = Size + "GB";
                                    dgl.Tag1 = genre1;
                                    dgl.Tag = G_Id;

                                    if (!string.IsNullOrEmpty(genre2))
                                    {
                                        dgl.Tag2 = genre2;
                                    }
                                    else
                                    {
                                        dgl.Tagcol2 = Color.FromArgb(29, 53, 69);
                                        dgl.Tag2 = "\0";
                                    }

                                    if (!string.IsNullOrEmpty(genre3))
                                    {
                                        dgl.Tag3 = genre3;
                                    }
                                    else
                                    {
                                        dgl.Tagcol3 = Color.FromArgb(29, 53, 69);
                                        dgl.Tag3 = "\0";
                                    }
                                    dgl.ControlClicked += DGL_ControlClicked;
                                    flowLayoutPanel1.Controls.Add(dgl);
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

            else 
            {
                flowLayoutPanel1.Controls.Clear();
                string query = @"SELECT G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate,G.G_Size, 
                        GR.Genre1, GR.Genre2, GR.Genre3 
                 FROM Games G 
                 JOIN G_Genre GR ON GR.G_Id = G.G_Id
                 where G_Flag = 'T'"
                ;

                using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                {

                    using (SqlCommand cmd = new SqlCommand(query, Con))
                    {
                        Con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string Name = reader["G_Title"].ToString();
                                string price = reader["G_Price"].ToString();
                                string image = reader["Image"].ToString();
                                string Date = reader["G_ReleaseDate"].ToString();
                                string Size = reader["G_Size"].ToString();
                                string genre1 = reader["Genre1"].ToString();
                                string genre2 = reader["Genre2"].ToString();
                                string genre3 = reader["Genre3"].ToString();
                                string G_Id = reader["G_Id"].ToString();

                                Dev_Game_List dgl = new Dev_Game_List();
                                dgl.GameName = Name;
                                dgl.Price = "$" + price;
                                dgl.Icon = Image.FromFile(image);
                                dgl.ReleaseDate = Date;
                                dgl.size = Size + "GB";
                                dgl.Tag1 = genre1;
                                dgl.Tag = G_Id;

                                if (!string.IsNullOrEmpty(genre2))
                                {
                                    dgl.Tag2 = genre2;
                                }
                                else
                                {
                                    dgl.Tagcol2 = Color.FromArgb(29, 53, 69);
                                    dgl.Tag2 = "\0";
                                }

                                if (!string.IsNullOrEmpty(genre3))
                                {
                                    dgl.Tag3 = genre3;
                                }
                                else
                                {
                                    dgl.Tagcol3 = Color.FromArgb(29, 53, 69);
                                    dgl.Tag3 = "\0";
                                }
                                dgl.ControlClicked += DGL_ControlClicked;
                                flowLayoutPanel1.Controls.Add(dgl);
                            }
                        }
                    }
                }
            }
        }


        public void search(string Game_name)
        {
            if (!string.IsNullOrEmpty(Game_name))
            {
                if (dev_id != 0)
                {
                    flowLayoutPanel1.Controls.Clear();
                    string query = @"SELECT G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate,G.G_Size, 
                        GR.Genre1, GR.Genre2, GR.Genre3 
                 FROM Games G 
                 JOIN G_Genre GR ON GR.G_Id = G.G_Id
                 where G.Id = @ID AND G_Flag = 'T' AND G.G_Title Like @Game_Name"
                    ;

                    using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                    {
                        try
                        {
                            using (SqlCommand cmd = new SqlCommand(query, Con))
                            {
                                Con.Open();
                                cmd.Parameters.AddWithValue("@ID", dev_id);
                                cmd.Parameters.AddWithValue("@Game_Name", "%" + Game_name + "%");
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string Name = reader["G_Title"].ToString();
                                        string price = reader["G_Price"].ToString();
                                        string image = reader["Image"].ToString();
                                        string Date = reader["G_ReleaseDate"].ToString();
                                        string Size = reader["G_Size"].ToString();
                                        string genre1 = reader["Genre1"].ToString();
                                        string genre2 = reader["Genre2"].ToString();
                                        string genre3 = reader["Genre3"].ToString();
                                        string G_Id = reader["G_Id"].ToString();

                                        Dev_Game_List dgl = new Dev_Game_List();
                                        dgl.GameName = Name;
                                        dgl.Price = "$" + price;
                                        dgl.Icon = Image.FromFile(image);
                                        dgl.ReleaseDate = Date;
                                        dgl.size = Size + "GB";
                                        dgl.Tag1 = genre1;
                                        dgl.Tag = G_Id;

                                        if (!string.IsNullOrEmpty(genre2))
                                        {
                                            dgl.Tag2 = genre2;
                                        }
                                        else
                                        {
                                            dgl.Tagcol2 = Color.FromArgb(29, 53, 69);
                                            dgl.Tag2 = "\0";
                                        }

                                        if (!string.IsNullOrEmpty(genre3))
                                        {
                                            dgl.Tag3 = genre3;
                                        }
                                        else
                                        {
                                            dgl.Tagcol3 = Color.FromArgb(29, 53, 69);
                                            dgl.Tag3 = "\0";
                                        }
                                        dgl.ControlClicked += DGL_ControlClicked;
                                        flowLayoutPanel1.Controls.Add(dgl);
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


                else
                {
                    flowLayoutPanel1.Controls.Clear();
                    string query = @"SELECT G.G_Id, G.G_Title, G.G_Price, G.Image, G.G_ReleaseDate,G.G_Size, 
                        GR.Genre1, GR.Genre2, GR.Genre3 
                 FROM Games G 
                 JOIN G_Genre GR ON GR.G_Id = G.G_Id
                 where G_Flag = 'T' AND G.G_Title Like @Game_Name"
                    ;

                    using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                    {
                        try
                        {
                            using (SqlCommand cmd = new SqlCommand(query, Con))
                            {

                                Con.Open();
                                cmd.Parameters.AddWithValue("@Game_Name", "%" + Game_name + "%");
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {

                                    while (reader.Read())
                                    {
                                        string Name = reader["G_Title"].ToString();
                                        string price = reader["G_Price"].ToString();
                                        string image = reader["Image"].ToString();
                                        string Date = reader["G_ReleaseDate"].ToString();
                                        string Size = reader["G_Size"].ToString();
                                        string genre1 = reader["Genre1"].ToString();
                                        string genre2 = reader["Genre2"].ToString();
                                        string genre3 = reader["Genre3"].ToString();
                                        string G_Id = reader["G_Id"].ToString();

                                        Dev_Game_List dgl = new Dev_Game_List();
                                        dgl.GameName = Name;
                                        dgl.Price = "$" + price;
                                        dgl.Icon = Image.FromFile(image);
                                        dgl.ReleaseDate = Date;
                                        dgl.size = Size + "GB";
                                        dgl.Tag1 = genre1;
                                        dgl.Tag = G_Id;

                                        if (!string.IsNullOrEmpty(genre2))
                                        {
                                            dgl.Tag2 = genre2;
                                        }
                                        else
                                        {
                                            dgl.Tagcol2 = Color.FromArgb(29, 53, 69);
                                            dgl.Tag2 = "\0";
                                        }

                                        if (!string.IsNullOrEmpty(genre3))
                                        {
                                            dgl.Tag3 = genre3;
                                        }
                                        else
                                        {
                                            dgl.Tagcol3 = Color.FromArgb(29, 53, 69);
                                            dgl.Tag3 = "\0";
                                        }
                                        dgl.ControlClicked += DGL_ControlClicked;
                                        flowLayoutPanel1.Controls.Add(dgl);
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

                textBox2.Text = "\0";
            }

            else 
            {
                loadgames();
            }
        }
        
        private void DGL_ControlClicked(object sender, MouseEventArgs e)
        {
            Dev_Game_List clickedControl = sender as Dev_Game_List;

            if (clickedControl == null)
                return;

            Game_Id = clickedControl.Tag?.ToString();
            Console.WriteLine("Selected Game ID: " + Game_Id);


            if (currentlySelectedControl != null)
            {
                currentlySelectedControl.BorderStyle = BorderStyle.None;
            }



            clickedControl.BorderStyle = BorderStyle.FixedSingle;
            currentlySelectedControl = clickedControl;
        }

        private bool GameNameExists(string gamename)
        {

            string query = "SELECT COUNT(*) FROM Games WHERE G_Title = @gamename";

            using (SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                try
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@gamename", gamename);

                        try
                        {
                            conn.Open();
                            int count = (int)cmd.ExecuteScalar();
                            return count > 0;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error checking username: " + ex.Message);
                            return true;
                        }
                    }
                }
                catch (Exception E)
                {
                    MessageBox.Show(E.Message);
                }
            }

            return false;
        
        }

        private void register_btn_Click(object sender, EventArgs e)
        {
            string G_Name = Game_Name.Text.Trim();
            if (string.IsNullOrWhiteSpace(G_Name))
            {
                MessageBox.Show("Game name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (GameNameExists(G_Name))
            {
                MessageBox.Show("Game name already exists. Please choose another.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate date
            DateTime G_Date;
            if (!DateTime.TryParseExact(Game_Date.Text.Trim(), "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out G_Date))
            {
                MessageBox.Show("Invalid date format. Use yyyy/MM/dd.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(G_Date < DateTime.Today)
            {
                MessageBox.Show("Release Date Needs to Start From Today Or Tommorow.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate size
            float G_Size;
            if (!float.TryParse(Game_Size.Text.Trim(), out G_Size) || G_Size <= 0)
            {
                MessageBox.Show("Invalid game size. Enter a positive number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate price
            float G_Price;
            if (!float.TryParse(Game_Price.Text.Trim(), out G_Price) || G_Price < 0)
            {
                MessageBox.Show("Invalid game price. Enter a valid number (0 or more).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate description
            string G_Description = textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(G_Description))
            {
                MessageBox.Show("Description is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if(G_Description.Length > 200)
            {
                MessageBox.Show("Max Allowed text is 200 character", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string _genre = Game_Genre.Text.TrimEnd(',');

            string[] genres = _genre.Split(',');

            
            for (int i = 0; i < genres.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(genres[i]))
                {
                    genres[i] = null; 
                }
            }
            int newGameId;
            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                string query = @"
                                INSERT INTO Games (G_Title, G_Price, G_ReleaseDate, G_Size, Image, Id,  Description)
                                OUTPUT INSERTED.G_Id
                                VALUES (@Title, @Price, @ReleaseDate, @Size, @Image, @UserId, @Description)";

                try
                {
                    using (SqlCommand cmd = new SqlCommand(query, Con))
                    {
                        cmd.Parameters.AddWithValue("@Title", G_Name);
                        cmd.Parameters.AddWithValue("@Price", G_Price);
                        cmd.Parameters.AddWithValue("@ReleaseDate", G_Date);
                        cmd.Parameters.AddWithValue("@Size", G_Size);
                        cmd.Parameters.AddWithValue("@Image", textBox3.Tag);
                        cmd.Parameters.AddWithValue("@UserId", dev_id);
                        cmd.Parameters.AddWithValue("@Description", G_Description);


                        Con.Open();
                        newGameId = (int)cmd.ExecuteScalar();
                    }
                }
                catch (Exception E)
                {
                    MessageBox.Show(E.Message);
                    return;
                }
            }

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                Con.Open();
                string query = @"Insert Into G_Genre(G_Id,Genre1,Genre2,Genre3) values(@G_Id,@Genre1,@Genre2,@Genre3)";


                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    try
                    {
                        cmd.Parameters.AddWithValue("@G_Id", newGameId);
                        cmd.Parameters.AddWithValue("@Genre1", genres[0]);
                        if (genres.Length > 1 && !string.IsNullOrEmpty(genres[1]))
                        {
                            cmd.Parameters.AddWithValue("@Genre2", genres[1]);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@Genre2", DBNull.Value);
                        }

                        // Genre3 (safe access)
                        if (genres.Length > 2 && !string.IsNullOrEmpty(genres[2]))
                        {
                            cmd.Parameters.AddWithValue("@Genre3", genres[2]);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@Genre3", DBNull.Value);
                        }

                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception E)
                    {
                        MessageBox.Show(E.Message);
                        return;
                    }
                }
            }
            Game_Name.Text = "\0";
            Game_Date.Text = "\0";
            Game_Size.Text = "\0";
            textBox1.Text = "\0";
            Game_Price.Text = "\0";
            textBox3.Text = "\0";
            textBox3.Tag = "\0";
            Game_Genre.Text = "\0";
            checkBox1.Checked = false;
            genre = 2;
            checkBox2.Checked = false;
            genre = 2;
            checkBox3.Checked = false;
            genre = 2;
            checkBox4.Checked = false;
            genre = 2;
            checkBox5.Checked = false;
            genre = 2;
            checkBox6.Checked = false;
            genre = 0;
            loadgames();
            Console.WriteLine(genre);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select an Image";
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string sourcePath = ofd.FileName;
                    Console.WriteLine(sourcePath);
                    string fileName = Path.GetFileName(sourcePath); 

                    Console.WriteLine(fileName);
                    
                    string destFolder = @"C:\Users\siams\Downloads\Gamestore\Main_UI\Resources\Game_Images"; //Laptop Change

                   
                    string destPath = Path.Combine(destFolder, fileName);

                   
                    if (!Directory.Exists(destFolder))
                    {
                        Directory.CreateDirectory(destFolder);
                    }

                  
                    try
                    {
                        
                        System.IO.File.Copy(sourcePath, destPath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Copy failed: " + ex.Message);
                    }
                    
                    string imageNameForDatabase = @"C:\Users\siams\Downloads\Gamestore\Main_UI\Resources\Game_Images\" + fileName;

                    textBox3.Text = fileName;
                    textBox3.Tag = imageNameForDatabase;




                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        public char checkifdeleted(string Game_Id)
        {
            char flag = 'F'; // Default value if not found

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                string query = "SELECT G_Flag FROM Games WHERE G_Id = @GameId";

                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    try
                    {

                        if (!int.TryParse(Game_Id, out int gameIdInt))
                        {
                            Console.WriteLine("Invalid Game_Id format.");
                            return flag;
                        }

                        cmd.Parameters.AddWithValue("@GameId", gameIdInt);

                        Con.Open();
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            flag = Convert.ToChar(result);
                        }
                    }
                    catch (Exception E)
                    {
                        MessageBox.Show(E.Message);
                    }
                }
            }

            return flag;
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                if (genre < 3) 
                {
                    if (!Game_Genre.Text.Contains("Action,"))
                    {
                        Game_Genre.Text += "Action,";
                        genre++;
                        
                    }
                }
                else
                {
                    MessageBox.Show("Max 3 Genres allowed.");
                    checkBox1.Checked = false; 
                }
            }
            else 
            {
                if (genre > 1) 
                {
                    Game_Genre.Text = Game_Genre.Text.Replace("Action,", "");
                    genre--;
                    
                }
                else
                {
                    MessageBox.Show("At least 1 Genre must be selected.");
                    checkBox1.Checked = true; 
                }
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                if (genre < 3)
                {
                    if (!Game_Genre.Text.Contains("Adventure,"))
                    {
                        Game_Genre.Text += "Adventure,";
                        genre++;

                    }
                }
                else
                {
                    MessageBox.Show("Max 3 Genres allowed.");
                    checkBox2.Checked = false;
                }
            }
            else
            {
                if (genre > 1)
                {
                    Game_Genre.Text = Game_Genre.Text.Replace("Adventure,", "");
                    genre--;

                }
                else
                {
                    MessageBox.Show("At least 1 Genre must be selected.");
                    checkBox2.Checked = true;
                }
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                if (genre < 3)
                {
                    if (!Game_Genre.Text.Contains("Horror,"))
                    {
                        Game_Genre.Text += "Horror,";
                        genre++;

                    }
                }
                else
                {
                    MessageBox.Show("Max 3 Genres allowed.");
                    checkBox3.Checked = false;
                }
            }
            else
            {
                if (genre > 1)
                {
                    Game_Genre.Text = Game_Genre.Text.Replace("Horror,", "");
                    genre--;

                }
                else
                {
                    MessageBox.Show("At least 1 Genre must be selected.");
                    checkBox3.Checked = true;
                }
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
            {
                if (genre < 3)
                {
                    if (!Game_Genre.Text.Contains("Sci-Fi,"))
                    {
                        Game_Genre.Text += "Sci-Fi,";
                        genre++;

                    }
                }
                else
                {
                    MessageBox.Show("Max 3 Genres allowed.");
                    checkBox4.Checked = false;
                }
            }
            else
            {
                if (genre > 1)
                {
                    Game_Genre.Text = Game_Genre.Text.Replace("Sci-Fi,", "");
                    genre--;

                }
                else
                {
                    MessageBox.Show("At least 1 Genre must be selected.");
                    checkBox4.Checked = true;
                }
            }
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox6.Checked)
            {
                if (genre < 3)
                {
                    if (!Game_Genre.Text.Contains("Puzzle,"))
                    {
                        Game_Genre.Text += "Puzzle,";
                        genre++;

                    }
                }
                else
                {
                    MessageBox.Show("Max 3 Genres allowed.");
                    checkBox6.Checked = false;
                }
            }
            else
            {
                if (genre > 1)
                {
                    Game_Genre.Text = Game_Genre.Text.Replace("Puzzle,", "");
                    genre--;

                }
                else
                {
                    MessageBox.Show("At least 1 Genre must be selected.");
                    checkBox6.Checked = true;
                }
            }
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked)
            {
                if (genre < 3)
                {
                    if (!Game_Genre.Text.Contains("FPS,"))
                    {
                        Game_Genre.Text += "FPS,";
                        genre++;

                    }
                }
                else
                {
                    MessageBox.Show("Max 3 Genres allowed.");
                    checkBox5.Checked = false;
                }
            }
            else
            {
                if (genre > 1)
                {
                    Game_Genre.Text = Game_Genre.Text.Replace("FPS,", "");
                    genre--;

                }
                else
                {
                    MessageBox.Show("At least 1 Genre must be selected.");
                    checkBox5.Checked = true;
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Game_Id))
            {
                if (!string.IsNullOrEmpty(Game_Name.Text.Trim()))
                {
                    string G_Name = Game_Name.Text.Trim();
                    if (string.IsNullOrWhiteSpace(G_Name))
                    {
                        MessageBox.Show("Game name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (GameNameExists(G_Name))
                    {
                        MessageBox.Show("Game name already exists. Please choose another.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string query = @"Update Games Set G_Title = @Title where G_Id = @ID";
                    using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                    {
                        Con.Open();
                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            try
                            {
                                cmd.Parameters.AddWithValue("@ID", Game_Id);
                                cmd.Parameters.AddWithValue("@Title", G_Name);
                                cmd.ExecuteNonQuery();
                            }
                            catch (Exception E)
                            {
                                MessageBox.Show(E.Message);
                                return;
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(Game_Date.Text.Trim()))
                {
                    DateTime G_Date;
                    if (!DateTime.TryParseExact(Game_Date.Text.Trim(), "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out G_Date))
                    {
                        MessageBox.Show("Invalid date format. Use yyyy/MM/dd.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (G_Date < DateTime.Today)
                    {
                        MessageBox.Show("Release Date Needs to Start From Today Or Tommorow.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string query = @"Update Games Set G_ReleaseDate = @G_ReleaseDate where G_Id = @ID";
                    using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                    {
                        Con.Open();
                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            try
                            {
                                cmd.Parameters.AddWithValue("@ID", Game_Id);
                                cmd.Parameters.AddWithValue("@G_ReleaseDate", G_Date);
                                cmd.ExecuteNonQuery();
                            }
                            catch (Exception E)
                            {
                                MessageBox.Show(E.Message);
                                return;
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(Game_Size.Text.Trim()))
                {
                    float G_Size;
                    if (!float.TryParse(Game_Size.Text.Trim(), out G_Size) || G_Size <= 0)
                    {
                        MessageBox.Show("Invalid game size. Enter a positive number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string query = @"Update Games Set G_Size = @G_Size where G_Id = @ID";
                    using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                    {
                        Con.Open();
                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            try
                            {
                                cmd.Parameters.AddWithValue("@ID", Game_Id);
                                cmd.Parameters.AddWithValue("@G_Size", G_Size);
                                cmd.ExecuteNonQuery();
                            }
                            catch (Exception E)
                            {
                                MessageBox.Show(E.Message);
                                return;
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(Game_Price.Text.Trim()))
                {
                    // Validate price
                    float G_Price;
                    if (!float.TryParse(Game_Price.Text.Trim(), out G_Price) || G_Price < 0)
                    {
                        MessageBox.Show("Invalid game price. Enter a valid number (0 or more).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string query = @"Update Games Set G_Price = @G_Price where G_Id = @ID";
                    using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                    {
                        Con.Open();
                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            try
                            {
                                cmd.Parameters.AddWithValue("@ID", Game_Id);
                                cmd.Parameters.AddWithValue("@G_Price", G_Price);
                                cmd.ExecuteNonQuery();
                            }
                            catch (Exception E)
                            {
                                MessageBox.Show(E.Message);
                                return;
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(textBox1.Text.Trim()))
                {
                    // Validate description
                    string G_Description = textBox1.Text.Trim();
                    if (string.IsNullOrWhiteSpace(G_Description))
                    {
                        MessageBox.Show("Description is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (G_Description.Length > 200)
                    {
                        MessageBox.Show("Max Allowed text is 200 character", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string query = @"Update Games Set Description = @Description where G_Id = @ID";
                    using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                    {
                        Con.Open();
                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            try
                            {
                                cmd.Parameters.AddWithValue("@ID", Game_Id);
                                cmd.Parameters.AddWithValue("@Description", G_Description);
                                cmd.ExecuteNonQuery();
                            }
                            catch (Exception E)
                            {
                                MessageBox.Show(E.Message);
                                return;
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(Game_Genre.Text.TrimEnd(',')))
                {
                    string _genre = Game_Genre.Text.TrimEnd(',');

                    string[] split = _genre.Split(',');

                    string[] genres = new string[3];

                    for (int i = 0; i < split.Length && i < 3; i++)
                    {
                        genres[i] = string.IsNullOrWhiteSpace(split[i]) ? null : split[i];
                    }

                    string query = @"Update G_Genre Set Genre1 = @Genre1, Genre2 = @Genre2, Genre3 = @Genre3 where G_Id = @ID";
                    using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                    {
                        Con.Open();
                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            try
                            {
                                cmd.Parameters.AddWithValue("@ID", Game_Id);
                                cmd.Parameters.AddWithValue("@Genre1", genres[0]);
                                cmd.Parameters.AddWithValue("@Genre2", string.IsNullOrWhiteSpace(genres[1]) ? DBNull.Value : (object)genres[1]);
                                cmd.Parameters.AddWithValue("@Genre3", string.IsNullOrWhiteSpace(genres[2]) ? DBNull.Value : (object)genres[2]);
                                cmd.ExecuteNonQuery();
                            }

                            catch (Exception E)
                            {
                                MessageBox.Show(E.Message);
                                return;
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(textBox3.Tag.ToString()))
                {
                    string query = @"Update Games Set Image = @Image where G_Id = @ID";
                    using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                    {
                        Con.Open();
                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            try
                            {
                                cmd.Parameters.AddWithValue("@ID", Game_Id);
                                cmd.Parameters.AddWithValue("@Image", textBox3.Tag);
                                cmd.ExecuteNonQuery();
                            }

                            catch (Exception E)
                            {
                                MessageBox.Show(E.Message);
                                return;
                            }
                        }
                    }
                }


                Game_Name.Text = "\0";
                Game_Date.Text = "\0";
                Game_Size.Text = "\0";
                textBox1.Text = "\0";
                Game_Price.Text = "\0";
                textBox3.Text = "\0";
                textBox3.Tag = "\0";
                Game_Genre.Text = "\0";
                checkBox1.Checked = false;
                genre = 2;
                checkBox2.Checked = false;
                genre = 2;
                checkBox3.Checked = false;
                genre = 2;
                checkBox4.Checked = false;
                genre = 2;
                checkBox5.Checked = false;
                genre = 2;
                checkBox6.Checked = false;
                genre = 0;
                loadgames();
            }

            else
            {
                MessageBox.Show("Select a Game.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this game?","Confirmation",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string query = @"Update Games set G_Flag = 'F' where G_Id=@ID";
                using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                {
                    Con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, Con))
                    {
                        cmd.Parameters.AddWithValue("@ID", Game_Id);
                        cmd.ExecuteNonQuery();

                    }
                }

                
                MessageBox.Show("Game deleted.");
                loadgames();
                
            }
            else
            {
                return;
            }

           
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dev_id != 0)
            {
                Dev_Form DV = new Dev_Form(dev_id);
                DV.Show();
                this.Hide();
            }
            else 
            {
                Admin_Form af = new Admin_Form();
                af.Show();
                this.Hide();
            }
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            search(textBox2.Text.Trim());
        }
    }
}
