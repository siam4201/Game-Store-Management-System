using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data;
using Microsoft.Data.SqlClient;

namespace Main_UI
{
    public partial class Dev_Registration : Form
    {
        SqlConnection Con;
        public Dev_Registration()
        {
            InitializeComponent();
        }

        private bool UsernameExists(string username)
        {

            string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username";

            using (SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True"))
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

            string email = dev_register_email.Text.Trim();
            string username = dev_register_username.Text.Trim();
            string password = dev_register_password.Text;
            string confirmPassword = dev_register_cPassword.Text;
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

            if (!register_notRobot.Checked)
            {
                MessageBox.Show("Complete the captcha");
                return;
            }


            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True"))
            {
                string insertUserQuery = @"
                INSERT INTO Users (Username, Email, Password, Hint, Flag)
                VALUES (@Username, @Email, @Password, @Hint, @Flag);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";  

                using (SqlCommand cmd = new SqlCommand(insertUserQuery, Con))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password); 
                    cmd.Parameters.AddWithValue("@Hint", hint);
                    cmd.Parameters.AddWithValue("@Flag", 'T');

                    try
                    {
                        Con.Open();
                        int newD_Id = (int)cmd.ExecuteScalar();

                        string insertLibraryQuery = "INSERT INTO G_Library DEFAULT VALUES; SELECT CAST(SCOPE_IDENTITY() AS INT);";
                        int newL_Id;
                        using (SqlCommand libCmd = new SqlCommand(insertLibraryQuery, Con))
                        {
                            newL_Id = (int)libCmd.ExecuteScalar();
                        }

                        string insertRegularQuery = "INSERT INTO Dev_Users (D_Id, L_Id) VALUES (@D_Id, @L_Id)";
                        using (SqlCommand regularCmd = new SqlCommand(insertRegularQuery, Con))
                        {
                            regularCmd.Parameters.AddWithValue("@D_Id", newD_Id);
                            regularCmd.Parameters.AddWithValue("@L_Id", newL_Id);
                            regularCmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Registration successful.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }

        }

        private void close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void register_loginBtn_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void Dev_Registration_Load(object sender, EventArgs e)
        {

        }

        private void dev_register_showpass_CheckedChanged(object sender, EventArgs e)
        {
            if (!dev_register_showpass.Checked)
            {
                dev_register_password.PasswordChar = '*';
            }

            else
            {
                dev_register_password.PasswordChar = '\0';
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBox2.Checked)
            {
                dev_register_cPassword.PasswordChar = '*';
            }

            else
            {
                dev_register_cPassword.PasswordChar = '\0';
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
