using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace recursividad
{
    internal class fibonacciRecursivo
    {
        public static int Calcular(int n)
        {
            if (n <= 1)
                return n;

            return Calcular(n - 1) + Calcular(n - 2);
        }
    }
}
