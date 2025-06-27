using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Main_UI
{
    public partial class Admin_Form : Form
    {

        public Admin_Form()
        {
            InitializeComponent();
        }

       

        private void button6_Click(object sender, EventArgs e)
        {
            LoginForm LF = new LoginForm();
            LF.Show();
            this.Hide();
        }

        private void Games_Click(object sender, EventArgs e)
        {
            Add_Games ag = new Add_Games();
            ag.Show();
            this.Hide();
        }

        private void Sales_Click(object sender, EventArgs e)
        {
            Sales s = new Sales();
            s.Show();
        }

        private void Users_Click(object sender, EventArgs e)
        {
            Manage_Users manage_Users = new Manage_Users();
            manage_Users.Show();
        }
    }
}
