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
        public event MouseEventHandler ControlClicked;

        #region properties
        private string name;
        private string Ban_State;
        private string Del_State;
        private Image icon;


        [Category("Custom Properties")]
        public String getname
        { get { return name; } set { name = value; label1.Text = value; } }

        [Category("Custom Properties")]
        public String get_ban_state
        { get { return Ban_State; } set { Ban_State = value; label2.Text = value; } }
        [Category("Custom Properties")]
        public String get_del_state
        { get { return Del_State; } set { Del_State = value; label3.Text = value; } }

        [Category("Custom Prop")]
        public Image Icon
        { get { return icon; } set { icon = value; pictureBox1.Image = value; } }

        #endregion
        public Users_List()
        {
            InitializeComponent();

            this.MouseClick += MyUserControl_MouseClick;


            foreach (Control child in this.Controls)
            {
                child.MouseClick += MyUserControl_MouseClick;
            }
        }

        private void MyUserControl_MouseClick(object sender, MouseEventArgs e)
        {

            ControlClicked?.Invoke(this, e);
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
