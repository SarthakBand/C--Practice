using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Boxing_UnBoxing
{
    /*   
     Java AutoBoxing Feature
        In Java, primitive types are not objects.
        To treat primitive types as objects , Java has wrapper classes for each primitive type.
        Till Java 1.4  -- Programmer need explicit casting/code to convert primitive types to wrapper class objects and vice versa.
     Java 5.0 -- Auto-Boxing Feature
    Implicit conversion from primitve to wrapper and reverse.
     */
    internal class Classwork
    {
        static void Main1(string[] args)
        {
            int a = 10;

            Object obj = a; // Boxing
            //Upcasting 
            // int(value) ==> object (reference type)

            int b = (int)obj; // UnBoxing
            // Downcasting
            // obj(refernece) ==> int (value type)
        }

        static void Main2(string[] args)
        {
            // Arraylist is internallly list of "Objects"
            ArrayList al = new ArrayList();
            al.Add(10); // Boxing
            al.Add(20); // Boxing
            al.Add(30); // Boxing
            al.Add("40"); // Boxing

            foreach (Object o in al)
            {
                Console.WriteLine(o);
            }
        }

        static void Main(string[] args)
        {
            // C# 2.0 Generic collections allows value types 
            // NO boxing/unboxing needed to use collections with primitive types
            // very fast
            List<int> l = new List<int>();
            l.Add(10);
            l.Add(20);
            l.Add(30);

            foreach(int e in l)
            {
                Console.WriteLine(e);
            }
        }
    }
}
