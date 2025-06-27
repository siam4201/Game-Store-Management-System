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
using System.Runtime.InteropServices;

namespace Main_UI
{
    public partial class Dev_Form : Form
    {
          
         private int userid;
        public Dev_Form(int userid)
        {
            InitializeComponent();
            this.userid = userid;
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

        private void Games_Click(object sender, EventArgs e)
        {
            Add_Games ag = new Add_Games(userid);
            ag.Show();
            this.Hide();
        }

        private void Sales_Click(object sender, EventArgs e)
        {
            Sales sr = new Sales(userid);
            sr.Show();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Friends_Tab ft = new Friends_Tab(userid);
            ft.Show();
        }
    }
}
