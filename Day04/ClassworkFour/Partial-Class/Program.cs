using System;
using System.Collections.Generic;
using System.Text;

namespace Partial_Class
{
    public partial class Logi
    {
        int x = 10;
        public partial void Display();
    }

    public partial class Logi
    {
        public void LogiMethod()
        {
            Console.WriteLine($" This is accessed from the partial class method and the value of x is {x}");
            this.Display();
        }

        public partial void Display()
        {
            Console.WriteLine("This is accessed from the partial class method");
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Logi jogi = new Logi();
            jogi.Display();
            jogi.LogiMethod();
        }
    }
}
