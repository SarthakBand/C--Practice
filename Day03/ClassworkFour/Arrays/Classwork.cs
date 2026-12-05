using System;
using System.Collections.Generic;
using System.Text;

namespace Arrays
{
    internal class Classwork
    {
        static void Main1(string[] args)
        {
            // 1D Array 
            int[] arr = new int[3] { 11, 22, 33 };
            Console.WriteLine("Length : " + arr.Length);

            foreach(int item in arr)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("------------------------------------------------------------------------------------------------------------------");
            //Writing new is optional 
            int[] arr2 = { 99, 88, 77, 66, 55 };

            foreach (int item in arr2)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("------------------------------------------------------------------------------------------------------------------");

            // If not initialized, default values will be assigned to the array elements
            int[] arr3 = new int[3];

            foreach (int item in arr3)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("------------------------------------------------------------------------------------------------------------------");

            int[] arr4 = { 3, 2, 1, 4, 6 };
            Array.Sort(arr4, (x,y)=> y-x);
            foreach (int item in arr4)
            {
                Console.WriteLine(item);
            }
        }

        static void Main2(string[] args)
        {
            // 1D Array of reference type ( Unintialized references are null )
            // eg : string
            string[] arr = new string[3];

            // Default of respective value type eg. 0, 0.0, false, null,...
            //default of reference type -- null 
        }

        static void Main(string[] args)
        {
            // 2D Array in C#
            // Each row must have same number of columns

            int[,] arr = new int[3, 3];
            {
                {10,20,30 },
                { 12,13,14},
                { 44,55,66}
            };

            for(int i = 0; i< arr.Length; i++)
            {
                for (int j=0l j<arr.Length; j++)
                {
                    Console.Write(arr[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
    }
}
