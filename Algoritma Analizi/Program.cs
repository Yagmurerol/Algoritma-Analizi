using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Algoritma_Analizi
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Giriş formu gizlense de program açık kalır; son görünür pencere kapanınca program da kapanır
            new Form1().Show();
            Application.Idle += (s, e) =>
            {
                foreach (Form form in Application.OpenForms)
                    if (form.Visible) return;
                Application.Exit();
            };
            Application.Run();
        }
    }
}
