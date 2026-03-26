using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ServicesLiqui
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            bool nuevaInstancia;
            using (Mutex mutex = new Mutex(true, "MiAppUnica", out nuevaInstancia))
            {
                if (nuevaInstancia)
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new Form1());
                }
                else
                {
                    // Ya existe una instancia, aquí puedes enviarle un mensaje para que se muestre
                    MessageBox.Show("La aplicación ya está en ejecución.");

                }
            }
        }
    }
}
