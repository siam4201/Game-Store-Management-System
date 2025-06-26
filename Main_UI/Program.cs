using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Main_UI
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new User_Library(3));
            //Application.Run(new Form1(3));
            //Application.Run(new RegisterForm());
            //Application.Run(new Add_Fund(3));
            //Application.Run(new Add_Games(2));
            //Application.Run(new Sales(5));
            //Application.Run(new LoginForm());
            //Application.Run(new Loading());
            //Application.Run(new Manage_Users());
            //Application.Run(new Admin_Form());
            //Application.Run(new Friend_Text(3,4));
            //Application.Run(new Add_friends(3));
            Application.Run(new Loading());







        }
    }
}
