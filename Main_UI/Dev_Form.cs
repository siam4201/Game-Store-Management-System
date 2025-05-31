using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Main_UI
{
    public partial class Dev_Form : Form
    {
        private string username;
        public Dev_Form(string username)
        {
            InitializeComponent();
            this.username = username;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            LoginForm LF = new LoginForm();
            LF.Show();
            this.Hide();
        }

        private void Dev_Form_Load(object sender, EventArgs e)
        {

        }
    }
}
