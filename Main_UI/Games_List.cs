using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Main_UI
{
    public partial class Games_List : UserControl
    {
        public Games_List()
        {
            InitializeComponent();
        }
        #region Properties
        private String _name;
        private String _price;
        private String _releasedate;
        private String _tag2;
        private String _tag3;
        private String _tag1;
        private Image _icon;

        [Category("Custom Prop")]
        public String GameName
        { get { return _name; } set { _name = value;lbl_name.Text = value; } }
        [Category("Custom Prop")]
        public String Price
        { get { return _price; } set { _price = value; lbl_price.Text = value; } }
        [Category("Custom Prop")]
        public String ReleaseDate
        { get { return _releasedate; } set { _releasedate = value; lbl_releasedate.Text = value; } }
        [Category("Custom Prop")]
        public String Tag1
        { get { return _tag1; } set { _tag1 = value; lbl_tag.Text = value; } }
        [Category("Custom Prop")]
        public String Tag2
        { get { return _tag2; } set { _tag2 = value; lbl_tag2.Text = value; } }
        [Category("Custom Prop")]
        public String Tag3
        { get { return _tag3; } set { _tag3 = value; lbl_tag3.Text = value; } }
        [Category("Custom Prop")]
        public Image Icon
        { get { return _icon; } set { _icon = value; pictureBox1.Image = value; } }
        #endregion
        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void lbl_name_Click(object sender, EventArgs e)
        {

        }

        private void Games_List_Load(object sender, EventArgs e)
        {

        }
    }
}
