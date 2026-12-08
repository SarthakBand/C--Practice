using System;
using System.Collections.Generic;
using System.Text;

namespace Nullables
{
    internal class Program
    {
        class Emp
        {
            int empno;
            string ename;
            string job;
            int? mgr; // mgr value maybe null
            DateTime hire;
            double sal;
            double? comm; // comm value maybe null
            int deptno;
        }

        #region Nullable Value Types
        static void Main1(string[] args)
        {
            // Nullable "value types" safe access -- HasValue 
            // Nullable<type> or type?
            int num1 = 123;
            //int num2 = null; // Primitive types cannot be null 
            Nullable<int> num3 = 456; // Nullable<> type can have value or null;
            if (num3.HasValue)
                Console.WriteLine($" Num3 : {num3}");
            else
                Console.WriteLine(" Num3 is null");

            int? num4 = null; // Nullable<> type can have value or null;
            if(num4.HasValue)
                Console.WriteLine($" Num4 : {num4}"); 
            else
                Console.WriteLine(" Num4 is null");

            Console.WriteLine($" Num4 (value or default) : {num4.GetValueOrDefault()}");
        }
        #endregion

        #region Nullable Reference Types
        // Nullable Reference Types
        // - Reference types can be null (by default).
        // - Compiler checks (safety measures) -- The reference may be null.
        // - If such nullable reference type is used directly , compiler will raise warning
        // Safe method calls -- ?.
        static void Main2(string[] args)
        {
            string s1 = "Lenovo";
            Console.WriteLine($" s1 in all CAPS : {s1.ToUpper()}"); // LENOVO

            string s2 = null;
            //Console.WriteLine($" s2 in all CAPS : {s2.ToUpper()}"); // NullReferenceExeption

            string? s3 = null;
            //Console.WriteLine(" s3 in all CAPS : " + s3.ToUpper());
            // Compiler warns -- s3 may be null. 

            string? s4 = null;
            Console.WriteLine($" s4 in all CAPS : {s4?.ToUpper()}");
            // ?. operator -- First check if reference is null, and if not null, then only call the method
            // -- if reference is found to be null, ignores the method call and returns null.

        }
        #endregion

        #region Nullable Coalesce Operator -- ??
        static void Main(string[] args)
        {
            string addr = null;  //"Mumbai";
            string def_addr = "Pune";

            // If address is present, assign it; otherwise assign def_addr
            string personAddr1 = addr;
            if (personAddr1 == null)
            {
                personAddr1 = def_addr;
            }
            Console.WriteLine($" Person Address 1 : {personAddr1}");


            // If address is present, assign it; otherwise assign def_addr
            string personAddr2 = addr == null ? def_addr : addr;
            Console.WriteLine($" Person Address 2 : {personAddr2}");


            // If address is present, assign it; otherwise assign def_addr
            string personAddr3 = addr ?? def_addr;
            Console.WriteLine($" Person Address 3 : {personAddr3}");
        }
        #endregion
    }
}
