using System;
using System.Collections.Generic;
using System.Text;

namespace Struct_Enum
{
    // struct in C# -- for lightweight user defined types
    // struct is value type -- local vars created on stack memory
    struct Point
    {
        private int _x;
        private int _y;

        public int X
        {
            get
            {
                return _x;
            }
            set
            {
                _x = value;
            }
        }

        public int Y
        {
            get
            {
                return _y;
            }
            set
            {
                _y = value;
            }
        }

        public void Display()
        {
            Console.WriteLine($"X = {X}, Y = {Y}");
        }

    }

    class Person
    {
        private int _age; // private members are prefixed by _(underscore)
        public Person()
        {
            Console.WriteLine(" Constructor Called ");
        }

        public int Age
        {
            get
            {
                return _age;
            }
            set
            {
                if (value < 0 || value > 100)
                    throw new Exception(" Invalid Age");
                _age = value;
            }
        }

        //Auto implemented Properties 
        public string Name
        {
            get;
            set;
        }
        public void Display()
        {
            Console.WriteLine($"Name = {Name}, Age = {Age}");
        }
    }
    internal class Program
    {
        enum WeekDay
        {
            MONDAY, TUESDAY, WEDNESDAY, THURSDAY, FRIDAY, SATURDAY, SUNDAY
        }
        enum Color
        {
            Red = 4, Green, Blue = 2, Yellow, Black, White = -3, Purple
        }

        enum Menu
        {
            EXIT, ADD, SUB, MUL, DIV
        }
        static void Main(string[] args)
        {

            #region Struct in C#
            // Local vars must be initialized before use(pt)
            // struct is value type.
            // local vars of value type gets memory on stack.
            //Point pt1;
            //pt1.Display(); // X = 0, Y = 0
            //pt1.Display(); // X = 0, Y = 0

            //Point p2 = new Point();
            // pt2 memory is alloted on stack -- in spite of new operator 
            // Initialized lated using properties (p2)
            //p2.X = 10;
            //p2.Y = 20;
            //p2.Display(); // X = 10, Y = 20


            // Initialize using Object Initializer
            // Internally first param less constructor / default constructor is called,
            // then properties setters are executed
            //Point p3 = new Point() {  X = 101, Y = 202 }; //Object Initializer
            //p3.Display(); // X = 101, Y = 202
            #endregion

            #region Class Object Properties 
            Person p1 = new Person();
            p1.Age = 25; // Classic Property Setter
            p1.Name = "LogiTech"; // Auto implemented Property Setter
            p1.Display(); // Classic Property Getter + Auto implemented Property Getter

            Person p2 = new Person() { Name = " Samsung", Age = 34 }; // Object Initializer
            p2.Display();

            #endregion

            #region Object Init used with Collection Initializer
            List<int> list = new List<int>() { 10, 20, 30, 40, 50 }; // Collection Initializer

            foreach (int i in list)
            {
                Console.WriteLine($"Element: {i}");
            }


            #endregion

            #region Simple Enum Example
            WeekDay w1 = new WeekDay();
            Console.WriteLine($" w1 = {w1} Ordinal = {(int)w1}");

            WeekDay w2 = WeekDay.THURSDAY;
            Console.WriteLine($" w2 = {w2}, Ordinal = {(int)w2}");

            WeekDay w3 = (WeekDay)5;
            Console.WriteLine($" w3 = {w3}, Ordinal = {(int)w3}");

            WeekDay w4 = (WeekDay)7;
            Console.WriteLine($" w4 = {w4}, Ordinal = {(int)w4}");

            #endregion

            #region Enum Duplicate Values Example 
            Color c1 = new Color();
            Console.WriteLine($" c1 = {c1}, Ordinal = {(int)c1}");

            Color c2 = Color.Red;
            Console.WriteLine($" c2 = {c2}, Ordinal = {(int)c2}");

            Color c3 = Color.Black;
            Console.WriteLine($" c3 = {c3}, Ordinal = {(int)c3}");
            // Left most value is considered. 
            #endregion

            #region Practical use Enum 
            Array enumValue = Enum.GetValues(typeof(Menu));
            foreach(Menu m in enumValue)
            {
                Console.WriteLine( (int)m + " : " + m);
            }
            Console.WriteLine("Enter your choice : ");
            int ch = Convert.ToInt32(Console.ReadLine()); //1
            Menu m1 = (Menu)ch; // Menu.ADD
            
            while ( m1 != Menu.EXIT)
            {
                switch (m1)
                {
                    case Menu.ADD:
                        Console.WriteLine(" Addition is selected");
                        break;
                    case Menu.SUB:
                        Console.WriteLine(" Subtraction is selected");
                        break;
                    case Menu.MUL:
                        Console.WriteLine(" Multiplication is selected");
                        break;
                    case Menu.DIV:
                        Console.WriteLine(" Division is selected");
                        break;
                }
                Console.WriteLine("Enter your choice : ");
                ch = Convert.ToInt32(Console.ReadLine()); //1
                m1 = (Menu)ch; // Menu.ADD
            }
            
            #endregion
        }
    }
}
