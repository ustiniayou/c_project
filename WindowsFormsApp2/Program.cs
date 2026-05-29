using System;
using System.Windows.Forms;

namespace AviaTechAnaliz
{
    /// <summary>
    /// Точка входа в приложение.
    /// Здесь создаётся форма, ChartManager, и всё запускается.
    /// </summary>
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var form = new MainForm();
            var manager = new ChartManager(form);   // менеджер подписывается на форму

            Application.Run(form);
        }
    }
}
