using MathLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MathClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Maths obje = new Maths();
            int res = obje.Add(10, 20);
            Console.WriteLine("Result " + res);

            res = obje.Subtract(30, 10);
            Console.WriteLine($" Result {res}");

            res = obje.Multiply(10, 23);
            Console.WriteLine($" Result {res}");

            double result = obje.Divide(23, 5);
            Console.WriteLine($" Result {result}");


        }
    }
}
