using System;
using System.Windows.Forms;
using CarRentalManagementSystem.Forms;
using CarRentalManagementSystem.Helpers;

namespace CarRentalManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Enable visual styles and text rendering
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Load data on startup
            DataHelper.Load();

            // Start with HomeForm instead of AdminDashboard directly for testing
            Application.Run(new HomeForm());
        }
    }
}