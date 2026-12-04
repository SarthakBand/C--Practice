using System;
using System.Collections.Generic;
using System.Text;

namespace Delegates
{
    internal class Classwork
    {
        delegate void Mathop(int a, int b);

        class Maths
        {
            public void Sum(int a, int b)
            {
                Console.WriteLine($"Sum of {a} and {b} is {a + b}");
            }
        }

        public static void Substract(int a, int b)
        {
            Console.WriteLine($"Substraction of {a} and {b} is {a - b}");
        }

        static void Main1(string[] args)
        {
            Mathop ptr1;
            ptr1 = new Mathop(Classwork.Substract);
            ptr1(10, 5); // Way 1 to call delegate

            Maths op = new Maths();
            Mathop ptr2 = new Mathop(op.Sum);
            ptr2(30, 40); // Way 2 to call delegate

            void Multiply(int a, int b)
            {
                Console.WriteLine($"Multiplication of {a} and {b} is {a * b}");
            }

            Mathop ptr3 = new Mathop(Multiply);
            ptr3(10, 20); // Way 3 to call delegate

            void Divide(int a, int b)
            {
                Console.WriteLine($"Division of {a} and {b} is {a / b}");
            }

            Mathop ptr4 = Divide;
            ptr4(10, 5); // Way 4 to call delegate

            Mathop ptr5 = delegate (int a, int b)
            {
                Console.WriteLine($"Multiplication of {a} and {b} is {a * b}");
            };
            ptr5(10, 20); // Way 5 to call delegate

            Mathop ptr6 = (a,b) => {  Console.WriteLine($"Division of {a} and {b} is {a / b}"); };
            ptr6(10,5); // Way 6 to call delegate

            Console.WriteLine("..................................................................................");

            Console.WriteLine("Multicast Delegate");

            Mathop ptr = ptr1;
            ptr += ptr2;
            ptr += ptr3;
            ptr += ptr4;
            ptr += ptr5;
            ptr += ptr6;
            ptr += (a,b) => { Console.WriteLine("This is a multicast delegate call."+a+" , "+b); };
            ptr(10, 5); // Way 7 to call delegate

        }

        delegate int MathRetOp(int a, int b);

        static void Main(string[] args)
        {
            MathRetOp retOp = (a, b) => (a + b);
            retOp += (a, b) => (a - b);
            retOp += (a, b) => (a * b);
            retOp += (a, b) => (a / b);

            //int res = retOp(40,20);
            //Console.WriteLine($"This is the result of the multicast delegate with return value : {res}");

            foreach(MathRetOp ele in retOp.GetInvocationList())
            {
                int result = retOp(50, 24);
                Console.WriteLine($"Result : {result}");

            }

        }
    }
}
