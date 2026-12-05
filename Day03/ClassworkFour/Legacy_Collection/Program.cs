using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Legacy_Collection
{
    internal class Program
    {

        static void Main1(string[] args)
        {
            //ArrayList
            // Flexible -- can store any type of data -- object
            // can grow and shrink at runtime 
            // internally -- dynamically growing array 
            // Fast Index-based access

            ArrayList list = new ArrayList();
            list.Add(10);
            list.Add(true);
            list.Add("30");
            list.Add(40.324);
            list.Add(DateTime.Now);

            foreach (object obj in list)
            {
                Console.WriteLine(obj);
            }
            Console.WriteLine();

            list.Insert(4, 234.543);

            foreach (object ibj in list)
            {
                Console.WriteLine(ibj);
            }

            list.Remove("30");
            Console.WriteLine();

            // Random Access -- Using indexer syntax
            // using indexes with objects

            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list[i]);
            }


        }
        static void Main(string[] args)
        {
            // Hashtable -- map -- key-value pair -- Fast Searching by Key
            // Roll, name
            Hashtable ht = new Hashtable();
            ht.Add(1,"Yooo");
            ht.Add(2,"HEyy");
            ht.Add(3,"Wowww");
            ht.Add(4,"Aiyoo");
            ht.Add(5,"Damn");
            ht.Add(6,"baboooo");

            //ht.Add(3, "Hehehe"); // ArgumentException -- DuplicateKey -- Item has already been added.

            Console.WriteLine(" Enter your Roll number to search : ");
            int roll = Convert.ToInt32(Console.ReadLine());
            string name = (string) ht[roll]; // 

            Console.WriteLine($"Name: {name}");


        }
    }
}
