using recursividad;
using System;

class Program
{
    static void Main()
    {
        int opcion = 0;

        do
        {
            Console.Clear();
            Console.WriteLine("MENÚ DE PROGRAMAS RECURSIVOS");
            Console.WriteLine("1. Factorial");
            Console.WriteLine("2. Suma de los primeros n números");
            Console.WriteLine("3. Fibonacci");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");

            try
            {
                opcion = int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Ingresa un caracter valido");
            }

                switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese un número: ");
                    int n1 = int.Parse(Console.ReadLine());
                    Console.WriteLine("Resultado: " + factorialRecursivo.Calcular(n1));
                    break;

                case 2:
                    Console.Write("Ingrese un número: ");
                    int n2 = int.Parse(Console.ReadLine());
                    Console.WriteLine("Resultado: " + sumaRecursiva.Calcular(n2));
                    break;

                case 3:
                    Console.Write("Ingrese un número: ");
                    int n3 = int.Parse(Console.ReadLine());
                    Console.WriteLine("Resultado: " + fibonacciRecursivo.Calcular(n3));
                    break;

                case 4:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción no válida");
                    break;
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();

        } while (opcion != 4);
    }
}
