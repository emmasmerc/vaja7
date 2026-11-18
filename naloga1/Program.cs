using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace naloga1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Krog krog1 = new Krog(5);
            Krog krog2 = new Krog(6);

            Console.WriteLine("Ploscina prvega kroga: " + krog1.Ploscina());
            Console.WriteLine("Ploscina drugega kroga: " + krog2.Ploscina());
        }
    }
}
