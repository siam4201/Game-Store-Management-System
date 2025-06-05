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
    public partial class Users_List : UserControl
    {

        #region properties
        private string name;
        private string Ban_State;
        private Image icon;


        [Category("Custom Properties")]
        public String getname
        { get { return name; } set { name = value; label1.Text = value; } }

        [Category("Custom Properties")]
        public String gen_ban_state
        { get { return Ban_State; } set { Ban_State = value; label2.Text = value; } }

        [Category("Custom Prop")]
        public Image Icon
        { get { return icon; } set { icon = value; pictureBox1.Image = value; } }

        #endregion
        public Users_List()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
