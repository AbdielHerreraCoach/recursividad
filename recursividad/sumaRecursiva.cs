using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace recursividad
{
    internal class sumaRecursiva
    {
        public static int Calcular(int n)
        {
            if (n == 0)
                return 0;

            return n + Calcular(n - 1);
        }
    }
}
