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
using Microsoft.Data;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Main_UI
{
    public partial class Games_List : UserControl
    {
        private int userID;
        SqlConnection Con;
        public Games_List(int userID)
        {
            this.userID = userID;
            InitializeComponent();
        }
        #region Properties
        private String _name;
        private String _price;
        private String _releasedate;
        private String _tag2;
        private String _tag3;
        private String _tag1;
        private String _button1;
        private Color  _button1col;
        private Color  _tag1col;
        private Color  _tag2col;
        private Color  _tag3col;
        private Image  _icon;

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
        [Category("Custom Prop")]
        public Color Tagcol1
        { get { return _tag1col; } set { _tag1col = value; lbl_tag.BackColor = value; } }
        [Category("Custom Prop")]
        public Color Tagcol2
        { get { return _tag2col; } set { _tag2col = value; lbl_tag2.BackColor = value; } }
        public Color Tagcol3
        { get { return _tag3col; } set { _tag3col = value; lbl_tag3.BackColor = value; } }
        [Category("Custom Prop")]
        public String Button1
        { get { return _button1; } set { _button1 = value; button1.Text = value; } }
        [Category("Custom Prop")]
        public Color Button1Col
        { get { return _button1col; } set { _button1col = value; button1.BackColor = value; } }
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

        private void button1_Click(object sender, EventArgs e)
        {
            int User = 0;
            int Game_ID = 0;
            float game_cost = 0;
            float user_wallet = 0;
            using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
            {
                Con.Open();
                string query = "SELECT G.G_ID as Game_ID, G.G_Price, U.Id as U_ID, U.Wallet  FROM Games G JOIN Users U on U.Id = @userID where G.G_Title = @G_Title";

                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.Parameters.AddWithValue("@G_Title", GameName);
                cmd.Parameters.AddWithValue("@userID", userID);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    
                    while (reader.Read())
                    {
                        User = Int32.Parse(reader["U_ID"].ToString());
                        Game_ID = Int32.Parse(reader["Game_ID"].ToString());
                        game_cost = float.Parse(reader["G_Price"].ToString());
                        user_wallet = float.Parse(reader["Wallet"].ToString());
                    }
                }

                if (user_wallet >= game_cost)
                {
                    user_wallet = user_wallet - game_cost;
                    if (Game_ID != 0 && User != 0)
                    {
                        string insertQuery = "INSERT INTO games_library (G_Id, Id) VALUES (@G_ID, @UserID);" +
                            "UPDATE Games SET Sales = Sales + 1 WHERE G_Id = @G_ID;";
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, Con))
                        {
                            insertCmd.Parameters.AddWithValue("@G_ID", Game_ID);
                            insertCmd.Parameters.AddWithValue("@UserID", userID);

                            insertCmd.ExecuteNonQuery();
                            Console.WriteLine("Game added to user's library.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Game or user not found.");
                    }
                }

                else 
                {
                    MessageBox.Show("Not Enough Fund");
                }

                string query2 = "update users set wallet = @wallet where Id = @Id";

                SqlCommand secondcmd = new SqlCommand(query2, Con);
                secondcmd.Parameters.AddWithValue("@wallet", user_wallet);
                secondcmd.Parameters.AddWithValue("@Id", userID);
                secondcmd.ExecuteNonQuery();
            }

            ((Form1)this.FindForm()).LoadGames();


        }

        private void lbl_tag_Click(object sender, EventArgs e)
        {

        }
    }
}
