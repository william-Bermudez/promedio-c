using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace promedio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double nota1, nota2, nota3, promedio;
            Console.WriteLine("Ingrese la primera nota:");
            nota1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese la segunda nota:");
            nota2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Ingrese la tercera nota:");
            nota3 = Convert.ToDouble(Console.ReadLine());
            promedio = (nota1 + nota2 + nota3) / 3;
            Console.WriteLine("El promedio es: " + promedio.ToString("F2"));
        }
    }
}
