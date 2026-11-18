using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace naloga1
{
    internal class Krog
    {
        private double r;

        public Krog()
        {
            r = 1;
        }

        public Krog(double polmer)
        {
            r = polmer;
        }
        public void NastaviPolmer(double polmer)
        {
            r = polmer;
        }
        public double Obseg()
        {
            return 2 * Math.PI * r;
        }

        public double Ploscina()
        {
            return Math.PI * r * r;
        }
    }
}
