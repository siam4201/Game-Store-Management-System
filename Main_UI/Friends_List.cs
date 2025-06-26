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
    public partial class Friends_List : UserControl
    {
        public event MouseEventHandler ControlClicked;
        #region Properties
        String _name;
        Image _image;
        public String Game_Name
        {
            get { return _name; } set { _name = value; label1.Text = value; }
        }

        public Image image
        {
            get { return _image; }
            set { _image = value; pictureBox1.Image = value; }
        }
        #endregion
        public Friends_List()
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
    }
}
