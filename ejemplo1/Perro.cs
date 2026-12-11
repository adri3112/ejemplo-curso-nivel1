using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejemplo1
{
    internal class Perro
    {
        private int perro;
        private string color;
        private string origen;

        public void cantPerros(int n)
        {
            perro = n;
        }

        public int getperro()
        {
            return perro;
        }
    }
}
