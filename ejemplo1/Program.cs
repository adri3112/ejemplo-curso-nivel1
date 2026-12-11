using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ejemplo1
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Perro perro = new Perro();
            //comentariomon
            
            int cantidad;

            perro.cantPerros(5);

            Console.WriteLine("hay " + perro.cantPerros() + "perros");

            
        }
    }
}
