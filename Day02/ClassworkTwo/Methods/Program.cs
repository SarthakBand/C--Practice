using System;
using System.Collections.Generic;
using System.Text;

namespace Methods
{
    class LetsInt
    {
        public int X
        {
            get;
            set;
        }
        public void Diplay()
        {
            Console.WriteLine("X = " + X);
        }
    }
    internal class Program
    {
        public static void swap(int a, int b)
        {
            int temp = a;
            a = b;
            b = temp;
            Console.WriteLine("Inside Swap Method : a = " + a + " b = " + b);
        }

        public static void swap2(LetsInt a, LetsInt b)
        {
            int temp = a.X;
            a.X = b.X;
            b.X = temp;
            Console.WriteLine("Inside Swap Method : a.X = " + a.X + " b.X = " + b.X);
        }

        public static void swap3(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
            Console.WriteLine("Inside Swap Method : a = " + a + " b = " + b);
        }

        static void Main1(string[] args)
        {
            // By Default, Primitive (value) types are passed by value -- args are  "copied"
            // any changes in formal args are not reflected in actual args

            int n1 = 10, n2 = 20;
            Console.WriteLine($"Before Swap : n1 = {n1} n2 = {n2}");
            swap(n1,n2);
            Console.WriteLine($"After Swap : n1 = {n1} n2 = {n2}");

            // By Default, class (referecne) types are passed by ref
            // args address is sent
            // Any changes in formal args are reflected in actual args
            LetsInt n3 = new LetsInt() { X = 10 };
            LetsInt n4 = new LetsInt() { X = 20 };
            Console.WriteLine($"Before Swap : n3.X = {n3.X} n4.X = {n4.X}");
            swap2(n3, n4);
            Console.WriteLine($"After Swap : n3.X = {n3.X} n4.X = {n4.X}");

            // Primitive (value) types can be pssed by reference using ref keyword
            // Any change in formal args are reflected in actual args
            int n5 = 22, n6 = 33;
            Console.WriteLine($"Before Swap : n5 = {n5} n6 = {n6}");
            swap3(ref n5, ref n6);
            Console.WriteLine($"After Swap : n5 = {n5} n6 = {n6}");

        }

        static void Main2(string[] args)
        {
            int num1 = 22, num2 = 0;
            double res;
            if(Divide(num1, num2, out res))
            {
                Console.WriteLine($"Division of {num1} and {num2} = {res}");
            }
            else
            {
                Console.WriteLine("Division by zero is not allowed.");
            }
        }

        public static Boolean Divide(int numerator, int denominator , out double res)
        {
            res = 0;
            if( denominator == 0)
            {
                return false;
            }
            res = numerator / denominator;
            return true;
        }

        static void Main(string[] args)
        {

            //Default argument
            void PrintInfo( string name, int age, string email = "unknown@yahoo.com", string address = "Anywhere")
            {
                Console.WriteLine($"Name : {name} Age : {age} Email : {email} Address : {address}");
            }
            // Calling PrintInfo() using positional arguments -- as per argument order
            PrintInfo("Anil", 24, "anil@onedrive.com", "Mumbai");

            // Calling PrintInfo() using named arguments -- any order
            PrintInfo(name: "Anil", age: 34, email: "anil@yahoo.com", address: "Nagpur");

            // First two arguments are positional and last two are named arguments
            // Next two arguments are default arguments
            PrintInfo(age: 45, name: "Anil");

            PrintInfo(age:31, name: "Anil", address: "Pune", email:"anil@gmail.com");
        }
    }
}
