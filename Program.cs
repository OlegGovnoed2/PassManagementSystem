using System;
using System.Windows.Forms;

namespace PassManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // УБИРАЕМ ВСЕ MessageBox с отладкой!
            SimpleLoginForm loginForm = new SimpleLoginForm();

            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainForm());
            }
        }
    }
}