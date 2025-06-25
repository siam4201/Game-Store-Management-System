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
            Application.Run(new Add_Games(2));


        }
    }
}
