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
    public partial class Sales : Form
    {
        
        SqlConnection Con;
        private int dev_id;
        public Sales(int dev_id)
        {
            InitializeComponent();
            this.dev_id = dev_id;
            loadgames();
        }

        

        public Sales()
        {
            InitializeComponent();
            loadgames();
        }

        public void loadgames()
        {
            if (dev_id != 0)
            {
                flowLayoutPanel1.Controls.Clear();
                string query = @"SELECT G_Title, Sales,Image 
                 FROM Games G 
                 where G.Id = @ID AND G_Flag = 'T'
                 order by Sales DESC"
                ;

                using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            Con.Open();
                            cmd.Parameters.AddWithValue("@ID", dev_id);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    string Name = reader["G_Title"].ToString();
                                    string Sale = reader["Sales"].ToString();
                                    string image = reader["Image"].ToString();



                                    Sales_Report sp = new Sales_Report();
                                    sp.Game_Name = Name;
                                    sp.Game_Sales = Sale;
                                    sp.Game_Image = Image.FromFile(image);


                                    flowLayoutPanel1.Controls.Add(sp);
                                }
                            }
                        }
                    }
                    catch (Exception E)
                    {
                        MessageBox.Show(E.Message);
                        return;
                    }
                }
            }

            else 
            {
                flowLayoutPanel1.Controls.Clear();
                string query = @"SELECT G_Title, Sales,Image 
                 FROM Games G 
                 where G_Flag = 'T'
                 order by Sales DESC"
                ;

                using (Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\siams\Documents\Game-Store-Management.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=False"))
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand(query, Con))
                        {
                            Con.Open();
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    string Name = reader["G_Title"].ToString();
                                    string Sale = reader["Sales"].ToString();
                                    string image = reader["Image"].ToString();



                                    Sales_Report sp = new Sales_Report();
                                    sp.Game_Name = Name;
                                    sp.Game_Sales = Sale;
                                    sp.Game_Image = Image.FromFile(image);


                                    flowLayoutPanel1.Controls.Add(sp);
                                }
                            }
                        }
                    }
                    catch (Exception E)
                    {
                        MessageBox.Show(E.Message);
                        return;
                    }
                }
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
