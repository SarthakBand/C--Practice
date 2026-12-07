using System;
using System.Collections.Generic;
using System.Text;

using static System.Console;
// static members of Console class are accessible directly e.g. WriteLine(), ReadLine(), .......

namespace Static_Demo
{
    sealed public class LogiClass
    {
        // const fields must be initialized at declaration 
        // const field cannot be static
        // const increase readibility of the code (like C macros)
        public const double PI = 3.14159;

        // readonly fields are one-time initializable (at declaration or in constructor)
        // readonly fields can be static or non-static
        public static readonly int num; // = 123;
        
        // Static Constructor 
        // No access specifier - for static constructor
        // No overloading -- static constructor

        static LogiClass()
        {
            double test = PI * 2;
            num = 123;
            WriteLine(" LogiClass static constructor called ");
        }

        // static methods can access static fields 
        public static void Display()
        {
            WriteLine("public static void Display() : num " + num);
        }
    }

    // Extension methods of LogiClass
    // Rule 1 : The first arg must be object of LogiClass with "this" keyword
    // Rule 2 : Must be static method of the method class (top-level)

    static public class LogiClassExtension
    {
        static public void ExtDisplay(this LogiClass lc)
        {
            WriteLine("LogiClass ExtDisplay() extension method called : num " + LogiClass.num);
        }
    }

    // Extension methods of string class e.g. SwapCase()
    public static class StringExtension
    {
        public static string SwapCase(this string str)
        {
            StringBuilder sb = new StringBuilder();
            foreach(char ch in sb)
            {
                if (char.IsLower(ch))
                {
                    sb.Append(char.ToUpper(ch));
                }
                else if (char.IsUpper(ch))
                {
                    sb.Append(char.ToLower(ch));
                }
                else
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString();
        }

        // Interface with abstract static methods ensure that sub-class 
        // must have static method - specially useful to have generic algo

        public interface IAdd<T>
        {
            abstract static T Add(T arg1, T arg2);
        }
        // Operator Overloading in C# class/struct
        // - must be static method named as opertor (sign)
        // - number of args must be as per the operator requirement i.e unary, binary.
        // - not all operators can be overloaded e.g. assignment operator =, member access operator ., conditional operator ?:

        public class Vector : IAdd<Vector>
        {

        }
    }

    internal class Program
    {
    }
}
