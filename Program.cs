using System;
using System.Windows.Forms;
using GestionEmpleados.Forms;

namespace GestionEmpleados
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            try { Application.Run(new MainForm()); }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fatal:\n{ex}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
