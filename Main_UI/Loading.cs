using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Main_UI
{
    public partial class Loading : Form
    {
        public Loading()
        {
            InitializeComponent();
            this.Load += Loading_Load;

        }
        private async void Loading_Load(object sender, EventArgs e)
        {
            

            
            await Task.Delay(3000);

            
            LoginForm form2 = new LoginForm();
            form2.Show();

            
            this.Hide(); 
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
