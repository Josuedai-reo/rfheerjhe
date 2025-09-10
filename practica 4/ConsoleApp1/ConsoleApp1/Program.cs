using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            //simple:
            Console.WriteLine("ingrese su edad: ");
            int edad = Convert.ToInt32(Console.ReadLine());

            if (edad >= 18)
            {
                Console.WriteLine("mayor de edad");

            }
            //doble:
            Console.Write("ingrese un numero: ");
            int numero = Convert.ToInt32(Console.ReadLine());
            if (numero % 2==0)
            {
                Console.WriteLine("el numero es par: ");
            }
            else
            {
                Console.WriteLine("el nnumero es impar");
            }
            Console.ReadKey();
        }

    }
}
