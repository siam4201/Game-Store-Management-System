using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Text.RegularExpressions;
using System.IO;
using System.Runtime.InteropServices;

namespace Main_UI
{
    public partial class RegisterForm : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;



        SqlConnection Con;
        public RegisterForm()
        {
            this.MouseDown += DragArea_MouseDown;
            InitializeComponent();
           
        }
        private void DragArea_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }


        private void Register_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void register_email_Click(object sender, EventArgs e)
        {

        }

        private void register_password_Click(object sender, EventArgs e)
        {

        }

        private void register_cPassword_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void register_loginBtn_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();

            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private bool UsernameExists(string username)
        {
            
            string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username";

            using (SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);

                try
                {
                    conn.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error checking username: " + ex.Message);
                    return true; // Assume exists to be safe
                }
            }
        }

        private void register_btn_Click(object sender, EventArgs e)
        {
            
            string email = register_email.Text.Trim();
            string username = register_username.Text.Trim();
            string password = register_password.Text;
            string confirmPassword = register_cPassword.Text;
            string hint = textBox1.Text.Trim();
            

            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"))
            {
                MessageBox.Show("Invalid email format.");
                return;
            }

            if (UsernameExists(username))
            {
                MessageBox.Show("Username already exists. Please choose another.");
                return;
            }

            if (password.Length < 8 || !password.Any(char.IsUpper))
            {
                MessageBox.Show("Password must be at least 8 characters long and contain at least one uppercase letter.");
                return;
            }

            
            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            if(!register_notRobot.Checked)
            {
                MessageBox.Show("Complete the captcha");
                return;
            }


            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                string insertUserQuery = @"
                INSERT INTO Users (Username, Email, Password, Hint,Flag,userType, ProfilePicturePath)
                VALUES (@Username, @Email, @Password, @Hint,@Flag,'User',@ProfilePicturePath);";
                using (SqlCommand cmd = new SqlCommand(insertUserQuery, Con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password); 
                    cmd.Parameters.AddWithValue("@Hint", hint);
                    cmd.Parameters.AddWithValue("@Flag", 'T');
                    cmd.Parameters.AddWithValue("@ProfilePicturePath", textBox3.Tag);


                    try
                    {
                        Con.Open();

                        cmd.ExecuteNonQuery();
                        
                        MessageBox.Show("Registration successful.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void register_notRobot_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void register_showPass_CheckedChanged(object sender, EventArgs e)
        {
            if(!register_showPass.Checked)
            {
                register_password.PasswordChar = '*';
            }

            else
            {
                register_password.PasswordChar = '\0';
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox1.Checked)
            {
                register_cPassword.PasswordChar = '*';
            }

            else
            {
                register_cPassword.PasswordChar = '\0';
            }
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
                    string fileName = Path.GetFileName(sourcePath); // e.g. "avatar1.png"

                    Console.WriteLine(fileName);
                    // Destination folder (relative to bin\Debug or bin\Release)
                    string destFolder = @"C:\Users\siams\Downloads\Gamestore\Main_UI\Resources\Profile_Picture"; //Laptop Change

                    // Full path to the destination file
                    string destPath = Path.Combine(destFolder, fileName);

                    // Ensure the destination folder exists
                    if (!Directory.Exists(destFolder))
                    {
                        Directory.CreateDirectory(destFolder);
                    }

                    // Final destination path
                    try
                    {
                        // Copy the image (overwrite if exists)
                        System.IO.File.Copy(sourcePath, destPath);
                        MessageBox.Show(destPath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Copy failed: " + ex.Message);
                    }
                    // Save just the file name (e.g. "avatar1.png") to DB
                    string imageNameForDatabase = @"C:\Users\siams\Downloads\Gamestore\Main_UI\Resources\Profile_Picture\" + fileName;
                     
                    textBox3.Text = fileName;
                    textBox3.Tag = imageNameForDatabase;




                }
            }
        }
    }
}
