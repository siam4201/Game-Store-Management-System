using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Runtime.InteropServices;


namespace Main_UI
{
    public partial class LoginForm : Form
    {
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;




        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False");
        public LoginForm()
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

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (!login_showPass.Checked)
            {
                login_password.PasswordChar = '*';
            }

            else
            {
                login_password.PasswordChar = '\0';
            }
        }

        private void login_registerBtn_Click(object sender, EventArgs e)
        {
            RegisterForm regForm = new RegisterForm();
            regForm.Show();

            this.Hide();
        }

        private bool ValidateLogin(string username, string password)
        {

            string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password";

            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            using (SqlCommand cmd = new SqlCommand(query, Con))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                try
                {
                    Con.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count == 1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Login error: " + ex.Message);
                    return false;
                }


            }
        }


        public int findid(string username)
        {
            string query = "SELECT Id FROM Users WHERE Username = @Username";
            string Id = "0";
            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                Con.Open();
                using (SqlCommand cmd = new SqlCommand(query, Con))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {

                            Id = reader["Id"].ToString();


                        }
                    }


                }
            }

            return Int32.Parse(Id);
        }
       
        public string checkflag(string username)
        {
            char flag = 'F'; 
            char ban = 'T'; 

            using (SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                string query = "SELECT Flag, Ban FROM Users WHERE UserName = @UserName";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserName", username);

                    con.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            if (reader["Flag"] != DBNull.Value)
                                flag = Convert.ToChar(reader["Flag"]);

                            if (reader["Ban"] != DBNull.Value)
                                ban = Convert.ToChar(reader["Ban"]);
                        }
                    }
                }
            }

            if(flag == 'F')
            {
                return "Deleted";
            }
            else if(ban == 'T')
            {
                return "Banned";
            }
            else 
            {
                return "Allowd";
            }

        }

        private void login_btn_Click(object sender, EventArgs e)
        {
            string username = login_username.Text.Trim();
            string password = login_password.Text;
            string check = checkflag(username);
            

            if (!username.ToUpper().Equals("ADMIN"))
            {
                if (check == "Deleted")
                {
                    MessageBox.Show("Your account has been deleted.");
                    return;
                }

                if (check == "Banned")
                {
                    MessageBox.Show("Your account has been Banned.");
                    return;
                }

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please enter both username and password.");
                    return;
                }
                if (ValidateLogin(username, password))
                {
                    if (!checkBox1.Checked)
                    {
                        User_Library UL = new User_Library(findid(username));
                        UL.Show();
                        this.Hide();
                    }

                    else 
                    {
                        Dev_Form DF = new Dev_Form(findid(username));
                        DF.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid username or password.");
                }
            }

            else
            {
                Admin_Form admin = new Admin_Form();
                admin.Show();
                this.Hide();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dev_Registration DR = new Dev_Registration();
            DR.Show();
            this.Hide();
        }
    }
}
