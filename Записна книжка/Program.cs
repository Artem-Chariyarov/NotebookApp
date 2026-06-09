using System;
using System.Windows.Forms;

namespace Записна_книжка
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            // Запускаем твою главную форму
            Application.Run(new MainForm()); 
        }
    }
}