using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Text;

namespace Generic_Collections
{
    internal class Program
    {
        static void Main1(string[] args)
        {
            //List <T> -- Generic Collection
            // Internally Dynamic Array - Grow/Shrink at Runtime
            // Indexed-based -- Fast Access
            // Sequential Traversal -- IEnumeration (foreach loop)
            // Record filtering -- Where()

            List<int> list = new List<int>();
            list.Add(10);
            list.Add(20);
            list.Add(30);
            list.Add(40);
            list.Add(50);
            list.Add(59);

            //for (int i = 0; i < list.Count; i++)
            //{
            //    Console.WriteLine(list[i]);
            //}

            // ForEach loop internally use Enumerator 
            // while using Enumerator, if any element is modified,
            // it will cause exception : InvalidOperationException

            //foreach (int ele in list)
            //    if (ele == 59)
            //        list.Remove(ele);


            //Option 1 : Delete while traversal -- traverse over a snapshot
            // list.ToList() creates a copy/snapshot of the list -- for-each
            foreach (int ele in list.ToList())
            {
                Console.WriteLine(ele);
                if (ele == 59)
                    list.Remove(ele);
            }

            Console.WriteLine("After Deletion");

            //foreach (int ele in list)
            //{
            //    Console.WriteLine(ele);
            //}


            // Traversal using Enumerator -- internals of foreach loop -- Ienumerator

            // IEnumerator<T> Interface
            // Supports a simple iteration over a generic collection

            IEnumerator<int> enumerate = list.GetEnumerator();
            while (enumerate.MoveNext())
            {
                int ele = enumerate.Current;
                Console.WriteLine(ele);
            }

            // Record Filtering
            IEnumerable<int> evenList = list.Where(e => e % 20 == 0);

            foreach(int ele in evenList)
            {
                Console.WriteLine(ele);

            }
        }

        // Person class (Age, Name, Address, ToString())
        class Person : IEquatable<Person>
        {
            public int Age { get; set; }
            public string Name { get; set; }
            public string Address { get; set; }

            // Equals() of IEquatable allows to compare two objects of same type,
            // rather than conventional that compares with type Object
            public bool Equals(Person other)
            {
                if(other != null)
                {
                    return this.Name.Equals(other.Name);
                }
                return false;
            }

            public override string ToString()
            {
                return $"Name : {Name}, Age : {Age}, Address : {Address}";
            }
        }

        static void Main2(string[] args)
        {
            List<Person> list = new List<Person>()
            {
                new Person() { Name = "John", Age = 30, Address = "New York" },
                new Person() { Name = "Alice", Age = 25, Address = "Los Angeles" },
                new Person() { Name = "Bob", Age = 35, Address = "Chicago" },
                new Person() { Age = 65, Name="James", Address="London" },
                new Person() { Age = 87, Name="Superman", Address="Crypton" },
                new Person() { Age = 45, Name="Batman", Address="Gothom" },
            };

            list.Add(new Person() { Age = 45, Name = "IronMan", Address = "NewYork" });

            Console.WriteLine(" Enter the name to search : ");

            string name = Console.ReadLine();
            Person p1 = new Person() { Name = name };

            // Searching the person in the list
            if (list.Contains(p1))
            {
                Console.WriteLine("Person Found with Name :  " + p1.Name);
            }
            else 
                Console.WriteLine(" Person Not Found with Name :  " + p1.Name);

            /*
             Contains() or similar searching methods internally call Equals() on each element
            Until at least one element is found (or List is completed)

            METHOD-1 : Write Equals() method 
                    - Override Equals() from Object class -- Same as JAVA
                    - Limitaiton - Not Type Safe (arg is Object Type).

            METHOD-2 : Write Equals() method 
                    - Implement IEquatable<T> interface 
                    - Advantage : Equals() method is type safe.
             */

        }

        static void Main3(string[] args)
        {
            // HashSet<T> keeps unique elements only.
            // It maintains the order of insertion of elements.

            HashSet<int> set = new HashSet<int>();
            set.Add(12);
            set.Add(23);
            set.Add(34);
            set.Add(45);
            set.Add(56);
            set.Add(67);
            set.Add(78);
            set.Add(89);
            set.Add(90);

            Console.WriteLine($" Count of elements in HashSet : {set.Count}");

            foreach(int ele in set)
            {
                Console.WriteLine($"Element : {ele}");
            }

        }

        static void Main4(string[] args)
        {
            // Stack<> - LIFO -- O(1) Time Complexity 
            //      -Push() and Pop() operations
            Stack<int> stk = new Stack<int>();
            stk.Push(10);
            stk.Push(20);
            stk.Push(30);
            stk.Push(40);
            stk.Push(50);
            stk.Push(60);

            int top = stk.Peek();
            Console.WriteLine("Element at top : "+top);

            while( (stk.Count > 0))
            {
                int ele = stk.Pop();
                Console.WriteLine(" Element removed : "+ele);
            }
        }

        static void Main5(string[] args)
        {
            // Queue<T> - FIFO -- O(1) Time Complexity 
            //     -Enqueue() and Dequeue() operations
            Queue<int> q = new Queue<int>();
            q.Enqueue(11);
            q.Enqueue(22);
            q.Enqueue(33);
            q.Enqueue(44);

            int ele = q.Peek();
            Console.WriteLine(" Element at front : " + ele); 

            while(q.Count > 0)
            {
                int el = q.Dequeue();
                Console.WriteLine("Element removed is : " + el);
            }
        }

        static void Main6(string[] args)
        {
            // Dictionary<> -- key-value pairs for Faster searching
            //  - Add elements using Add() and indexer
            //  - Find by key using indexer -- KeyNotFoundException
            //  - Find by key using TryGetValue()
            //  - Remove() by key 
            //  - Traverse all KeyValuePair<> in dictionary 

            Dictionary<string, string> map = new Dictionary<string, string>();
            map.Add("BatMan", "1234567890");
            map.Add("SuperMan", "0987654321");
            map.Add("Flash", "1111111111");
            map.Add("WonderWoman", "2222222222");
            map.Add("Aquaman", "3333333333");
            //map.Add("Flash", "4444444444"); // Duplicate key will throw exception
            // ArgumentException: An item with the same key has already been added.

            foreach(KeyValuePair<string,string> pair in map)
            {
                Console.WriteLine(pair.Key+ " -->> " + pair.Value);
            }

            string name = "Flash";
            string res;

            if(map.TryGetValue(name, out res))
            {
                Console.WriteLine($" {name} -> {res}");
            }
            else
            {
                Console.WriteLine("Not Found");
            }

            // If key is found, the value will be returned.
            // If key is not found, the exception is thrown KeyNotFoundException.
            // Directly search from map using index if not found exception.
            string res2 = map[name];
            Console.WriteLine($" {name} -> {res2}");
        }

        static void Main7(string[] args)
        {
            // LinkedList<> preferred for sequential traversal and
            //  -Add/Delete from both sides, frequent add/remove in middle.
            // Internally it is Doubly Linked List
            // This can also be used as "Dequeue" -- Double ended queue
            //  - Add/Delete at both ends is efficient  -- O(1)

            LinkedList<int> ll = new LinkedList<int>();
            ll.AddLast(21);
            ll.AddLast(31);
            ll.AddLast(41);
            ll.AddLast(51);
            ll.AddLast(61);
            ll.AddLast(71);
            ll.AddLast(81);
            ll.AddLast(91);
            ll.AddLast(11);

            foreach(int ele in ll)
            {
                Console.WriteLine(ele);
            }

            // Indexing is not supported
            // only sequential access
            // random access / indexer is not supported
            //int e = ll[2]; 

        }

        static void Main(string[] args)
        {
            // ImmutableList.Create() to build non-modifiable lists
            //  -Any changes creates a new list
            ImmutableList<string> color = ImmutableList.Create("red", "green", "blue", "yellow");
            ImmutableList<string> newColor = color.Add("orange");

            foreach(string ele in color)
            {
                Console.WriteLine(ele);
            }
            Console.WriteLine();

            foreach(string ele in newColor)
            {
               Console.WriteLine(ele);
            }
        }
    }
}

