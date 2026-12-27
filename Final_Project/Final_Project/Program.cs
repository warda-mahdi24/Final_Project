using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_Project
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
            using (LogForm loginForm = new LogForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK && loginForm.IsAuthenticated)
                {
                   
                        Application.Run(new MainForm());
                    
                    
                }
            }
        }
    }
}

