using System;
using System.Windows.Forms;
using Buoi04_WinFormBasic2.Forms;

namespace Buoi04_WinFormBasic2
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }    
    }
}