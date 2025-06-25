using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data;
using Microsoft.Data.SqlClient;

namespace Main_UI
{
    public partial class Library_List : UserControl
    {
        public event MouseEventHandler ControlClicked;
        public Library_List()
        {
            InitializeComponent();

            this.MouseClick += MyUserControl_MouseClick;

            
            foreach (Control child in this.Controls)
            {
                child.MouseClick += MyUserControl_MouseClick;
            }
        }
        #region Properties
        private Image _icon;
        private String _name;

        

        [Category("Custom Prop")]
        public String GameName
        { get { return _name; } set { _name = value; lbl_tag3.Text = value; } }

        [Category("Custom Prop")]
        public Image Icon
        { get { return _icon; } set { _icon = value; pictureBox1.Image = value; } }
        #endregion
        private void lbl_tag3_Click(object sender, EventArgs e)
        {

        }

        private void MyUserControl_MouseClick(object sender, MouseEventArgs e)
        {

            ControlClicked?.Invoke(this, e);
        }

      
       
    }
}
