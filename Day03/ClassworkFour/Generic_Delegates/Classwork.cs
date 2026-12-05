using System;
using System.Collections.Generic;
using System.Text;

namespace Generic_Delegates
{
    internal class Classwork
    {
        /*
         User-Defined Generic Delegates
        -- delegate void Consumer<T> (T obj);  //Like JAVA Consumer
           Console.WriteLine();
        -- delegate T Supplier <T> (); // Like JAVA Supplier 
            new Random().next()
        -- delegate R Function <T,R> (T obj); // Like JAVA Function
            int.Parse()
        -- delegate bool Condition <T> (T obj); // Like JAVA Preidcate
            is Even ?
         */

        delegate void Consumer<T>(T obj);
        delegate T Supplier<T>();

        delegate R Function<T, R>(T obj);

        delegate bool Condition<T>(T obj);

        static void Main1(string[] args)
        {
            //Delegate void Consumer<T>(T obj); //Like JAVA Consumer
            Consumer<string> con = Console.WriteLine;
            con("LogiTech ! ");

            // delegate T Supplier<T>(); // Like JAVA Supplier 
            Random r = new Random();
            Supplier<int> sup = r.Next;
            Console.WriteLine(sup());

            // delegate R Function <T,R> (T obj); // Like JAVA Function
            Function<string, int> convert = int.Parse;
            int num = convert("1234");
            con($"Number : {num}");


            // delegate bool Conditon <T> (T obj); // Like JAVA Predicate 
            Condition<int> isEven = (a) => a % 2 == 0;
            Console.WriteLine(isEven(2573098));
        }

        static void Main(string[] args)
        {
            /*
             BUILT-IN Generic Delegates 
            -delegate void Action<T> (T obj); 
                Console.WriteLine();
            -delegate R Func <T,R> (T obj);
                int.Parse()
            -delegate R Func <R>();
                new Random().next()
            -delegate bool Predicate<T> (T obj);
                isOdd ?
             */

            // delegate void Action <T>(T obj);
            Action<string> act = Console.WriteLine;
            act("LogiTech");

            // delegate R Func <T,R> (T obj);
            Func<string, int> Convert = int.Parse;
            int number = Convert("9876543");
            act($" Number : {number}");

            //delegate R Func <R>();
            Random r = new Random();
            Func<int> supp = r.Next;
            act($"Random Number : {supp()}");

            // delegate bool Predicate <T> (T obj);
            Predicate<int> isOdd = (a) => a % 2 != 0;
            act($"IS 09782547 Odd ?? : {isOdd(09782547)}");
        }

    }
}
