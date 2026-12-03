using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Generics
{
    // Non-Generic Class
    class ObjBox
    {
        private object obj;
        public void SetObj(object obj)
        {
            this.obj = obj;
        }
        public object GetObj()
        {
            return this.obj;
        }
    }

    //Generic Class
    class Box<T>
    {
        private T obj;
        public void Set(T obj)
        {
            this.obj = obj;
        }
        public T Get()
        {
            return this.obj;
        }
        // Generic class can contain non-generic methods
        public void Display()
        {
            Console.WriteLine($" Object : {obj}");
        }

    }
    internal class Program
    {
        static void Main1(string[] args)
        {
            ObjBox b1 = new ObjBox();
            b1.SetObj(123);
            int i = (int)b1.GetObj();

            ObjBox b2 = new ObjBox();
            b2.SetObj("Logitech");
            String str = (string)b2.GetObj();

            ObjBox b3 = new ObjBox();
            b3.SetObj("Hello");
            //int j = (int)b3.GetObj(); // InvalidCastException

            // Type-Checcking is done at runtime -- not a type safe code
            //Console.WriteLine($"b3 : {b3.GetObj()}");

            ArrayList arrList = new ArrayList();
            arrList.Add(123);
            arrList.Add(234);
            arrList.Add(345);
            arrList.Add("567"); //Type checking is done at runtime -- not a type safe code

            foreach (object ele in arrList)
            {
                int e = (int)ele;
                Console.WriteLine(ele);
            }

        }

        static void Main2(string[] args)
        {
            Box<int> b1 = new Box<int>();
            b1.Set(123);
            b1.Set(234);
            int r1 = b1.Get();
            Console.WriteLine(" R1 : " + r1);

            Box<string> b2 = new Box<string>();
            b2.Set("Yooo");
            string r2 = b2.Get();
            Console.WriteLine(" R2 : " + r2);

            Box<int> b3 = new Box<int>();
            //b3.Set("eww"); //Compile time error -- Type checking is done at compile time -- type safe code

            List<int> list = new List<int>();
            list.Add(123);
            list.Add(234);
            // list.Add("123"); // Compile time error -- Type checking is done at compile time -- type safe code

            foreach (int ele in list)
            {
                Console.WriteLine(ele);
            }
        }

        // Generic static method
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        static void Main3(string[] args)
        {
            // int, double, string
            int a = 10, b = 20;
            Console.WriteLine($"Before Swap a = {a} b = {b}");
            Program.Swap<int>(ref a, ref b); // T: int
            Console.WriteLine($"After Swap a = {a} b = {b}");

            double d1 = 12.34, d2 = 56.78;
            Console.WriteLine($"Before Swap d1 = {d1} d2 = {d2}");
            Program.Swap<double>(ref d1, ref d2); // T: double
            Console.WriteLine($"After Swap d1 = {d1} d2 = {d2}");

            string s1 = "ABC", s2 = "XYZ";
            Console.WriteLine($"Before Swap s1 = {s1} s2 = {s2}");
            Program.Swap<string>(ref s1, ref s2); // T: string
            Console.WriteLine($"After Swap s1 : {s1} s2 = {s2}");

        }

        class Util
        {
            // Class containing generic method
            public void Swap<T>(ref T a, ref T b)
            {
                T temp = a;
                a = b;
                b = temp;
            }
        }

        static void Main4(string[ ] args)
        {
            Util util = new Util();
            int a = 10, b = 20;
            Console.WriteLine($" Before Swap a = {a} b = {b}");
            util.Swap<int>(ref a, ref b); // T: int
            Console.WriteLine($" After Swap a = {a} b = {b}");

            double d1 = 12.34, d2 = 56.78;
            Console.WriteLine($" Before Swap d1 = {d1} d2 = {d2}");
            util.Swap<double>(ref d1, ref d2); // T: double
            Console.WriteLine($" After Swap d1 = {d1} d2 = {d2}");

        }

        // Emp class :  Id, Name, Salary, Equals, ToString(), IComparable<Emp>
        class Emp : IComparable<Emp>
        {
            public int Id { get; set }
            public string Name { get; set; }
            public double Salary { get; set; }

            public int ComparTo(Emp other)
            {
                // if this is same as other, return 0;
                // if this is greater than other, return +ve value
                // if this is less than other, return -ve value
                // int diff = this.Id - other.Id;
                // return diff;
                return this.Id.CompareTo(other.Id);
            }

            public override bool Equals(object obj)
            {
                if(obj != null)
                {
                    Emp e = (Emp)obj;
                }
            }
        }
    }
}
