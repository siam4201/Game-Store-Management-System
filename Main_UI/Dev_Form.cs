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
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;



        private int userid;
        public Dev_Form(int userid)
        {
            this.MouseDown += DragArea_MouseDown;
            InitializeComponent();
            this.userid = userid;
        }

        private void DragArea_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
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
            Sales.Show();
        }
    }
}
