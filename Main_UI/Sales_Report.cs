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
    public partial class Sales_Report : UserControl
    {


        #region Properties
        private string _name;
        private string _sales;
        private Image _image;
        [Category("Custom Prop")]
        public String Game_Name
        { get { return _name; } set { _name = value; G_Name.Text = value; } }
        [Category("Custom Prop")]
        public String Game_Sales
        { get { return _sales; } set { _sales = value; Sales.Text = value; } }
        [Category("Custom Prop")]
        public Image Game_Image
        { get { return _image; } set { _image = value; pictureBox2.Image = value; } }

        #endregion
        public Sales_Report()
        {
            InitializeComponent();
        }
    }
}
