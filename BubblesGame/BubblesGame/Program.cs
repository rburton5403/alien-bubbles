using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BubblesGame
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            BubblesWindow form = new BubblesWindow(); // Create the form
            if (form.InitializeDirect3D() == false) // Check if D3D could be initialized
            {
                MessageBox.Show("Could not initialize Direct3D.", "Error");
                return;
            }
            form.Show(); // When everything is initialized, show the form
            while (form.Created) // This is our message loop
            {
                form.Render(); // Keep rendering until the program terminates
                Application.DoEvents(); // Process the events, like keyboard and mouse input
            }

            //Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new BubblesWindow());
        }
    }
}
