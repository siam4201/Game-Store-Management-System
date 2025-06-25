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

    public partial class Dev_Game_List : UserControl
    {
        public event MouseEventHandler ControlClicked;
        #region Properties
        private String _name;
        private String _price;
        private String _releasedate;
        private String _tag2;
        private String _tag3;
        private String _tag1;
        private String _size;
        private Color _tag1col;
        private Color _tag2col;
        private Color _tag3col;
        private Image _icon;

        [Category("Custom Prop")]
        public String GameName
        { get { return _name; } set { _name = value; lbl_name.Text = value; } }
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
        [Category("Custom Prop")]
        public Color Tagcol1
        { get { return _tag1col; } set { _tag1col = value; lbl_tag.BackColor = value; } }
        [Category("Custom Prop")]
        public Color Tagcol2
        { get { return _tag2col; } set { _tag2col = value; lbl_tag2.BackColor = value; } }
        [Category("Custom Prop")]
        public Color Tagcol3
        { get { return _tag3col; } set { _tag3col = value; lbl_tag3.BackColor = value; } }
        [Category("Custom Prop")]
        public String size
        { get { return _size; } set { _size = value; button1.Text = value; } }
        #endregion
        public Dev_Game_List()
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
            // Fire your custom event
            ControlClicked?.Invoke(this, e);
        }
    }
}
