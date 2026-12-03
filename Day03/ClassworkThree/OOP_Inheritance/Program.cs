using System;
using System.Collections.Generic;
using System.Text;


/*
 Concepts : 
1. Object Slicing 
2. Method Hiding -- new keyword 
3. virtual function and override
4. Polymorphism
 */

// class Person
//      - Name, Age ( get , set ) 
//      - Display()     // by default method is not virtual
// class Student
//      - Roll, Marks
//      - Display()

namespace OOP_Inheritance
{
    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        // "virtual" method indicate that the method can be overridden,
        // in derived class, if derived class needs different / extended
        // behavior of the method, it can override the base class method.


        public virtual void Display()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}");
        }
    }

    class Student : Person
    {
        public int Roll { get; set; }
        public int Marks { get; set; }

        // this method is "new" method, i.e. it is not related to base class 
        // method, even though it has same name and signature, it is not overriding the base class method.
        // writing "new" keyword is optional -- it is default behaviour
        // recommended to write to improve readibility of code, so that reader can easily identify that this method is not overriding base class method.

        //public void Display()
        //{
        //    base.Display(); // calling base class method
        //    Console.WriteLine($"Roll: {Roll}, Marks: {Marks}");
        //}

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Roll : {Roll}, Marks : {Marks}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person() { Name = "John", Age = 30 };
            p.Display(); // Name: John, Age: 30

            Student s = new Student() { Name = "Alice", Age = 20, Roll = 101, Marks = 90 };
            s.Display(); // Name: Alice, Age: 20, Roll: 101, Marks: 90

            Console.WriteLine();

            // Object Slicing
            Person ps = new Student() { Name = "Bob", Age = 25, Roll = 102, Marks = 85 };
            ps.Display(); // Name: Bob, Age: 25
        }
    }
}
