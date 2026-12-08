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
            foreach (char ch in str)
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
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        public override bool Equals(object? obj)
        {
            if(obj is Vector ohter)
            {
                return this == ohter;
            }
            return false;
        }

        public static Vector Add(Vector arg1, Vector arg2)
        {
            Vector res = new Vector();
            res.X = arg1.X + arg2.X;
            res.Y = arg1.Y + arg2.Y;
            res.Z = arg1.Z + arg2.Z;
            return res;
        }

        public static Vector operator +(Vector arg1, Vector arg2)
        {
            Vector other = new Vector();
            other.X = arg1.X + arg2.X;
            other.Y = arg1.Y + arg2.Y;
            other.Z = arg1.Z + arg2.Z;
            return other;
        }

        public static bool operator ==(Vector arg1, Vector arg2)
        {
            return arg1.X == arg2.X && arg1.Y == arg2.Y && arg1.Z == arg2.Z;
        }

        public static bool operator !=(Vector arg1, Vector arg2)
        {
            return !(arg1 == arg2);
        }

        public override string ToString()
        {
            return $"Vector : X = {X}, Y = {Y}, Z = {Z}";
        }
    }

    internal class Program
    {
        #region static imports 
        static void Main1(string[] args)
        {
            WriteLine("This is without Console.WriteLine()");
            // LogiClass static constructors 
            LogiClass.Display();
        }
        #endregion


        #region LogiClass & String Extensions
        static void Main2(string[] args)
        {
            LogiClass obj = new LogiClass();
            obj.ExtDisplay(); // extension method of LogiClass
            // internally calls -- LogiClassExtension.ExtDisplay(obj);

            string str = "LOGITECH";
            string res = str.SwapCase(); // extension method of string class
            WriteLine($"SwapCase() of {str} is {res}"); 
        }
        #endregion


        #region Static Abstract Methods and Operators 
        static void Main3(string[] args)
        {
            Vector v1 = new Vector() { X = 1, Y = 3, Z = 5 };
            Vector v2 = new Vector() { X = 2, Y = 4, Z = 6 };
            Vector v3 = Vector.Add(v1, v2); 
            WriteLine($"Vector v3 is {v3} ");

            Vector v4 = v1 + v2; // Operator overloading -- more readable 
                                 // internally v4 = Vector.operator+(v1, v2);
            WriteLine($" Vector v4 is {v4}");
            WriteLine($" V3 == V4 : { v3 == v4} ");
            WriteLine($" V3.Equals(V4) : { v3.Equals(v4)} "); 
        }
        #endregion


        #region Singleton Class
        class FileLogger
        {
            // fields
            private string _path = @"F:\\CLASSWORK\\C--Practice\\Day05\\ClassworkFive\\Static-Demo";

            // methods 
            public void Log(string msg)
            {
                string m = DateTime.Now.ToString() + " -> " + msg + "\n";
                File.AppendAllText(_path, m);
            }

            // To make this class singleton
            // 1. Private Constructor
            private FileLogger()
            {
               // Default field initialization -- can be added here
            }

            // 2. Initialize a static instance of the class -- one time initialize
            public static readonly FileLogger Instance;
            static FileLogger() // Static Constructor
            {
                Instance = new FileLogger();
            }
        }

        static void Main(string[] args)
        {
            FileLogger.Instance.Log("This is a log message");
            FileLogger.Instance.Log("Bye, everyone has a great time");
        }
        #endregion




    }
}