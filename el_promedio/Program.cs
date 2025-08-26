using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace el_promedio
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("ingrese el primer número");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("ingrese el segundo número");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("ingrese el tercer número");
            double num3 = Convert.ToDouble(Console.ReadLine());
            double promedio = (num1 + num2 + num3)/3;
            Console.WriteLine("$El promedio de los tres numeros promedios es :{promedio}");
            Console.ReadKey();

        }
    }
}
