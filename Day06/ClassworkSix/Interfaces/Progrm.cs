using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces
{
    interface ILogger
    {
        void Log(string message);
        void LogError(string message)
        {
            Console.WriteLine(" ERROR : " + message);
        }

        void LogWarning(string message)
        {
            Console.WriteLine(" WARNING : " + message);
        }
    }

    class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine(" CONSOLE : " + message);
        }

        public void LogError(string message)
        {
            Console.WriteLine(" CONSOLE -> ERROR : " + message);
        }
    }


    interface IA
    {
        void Func() => Console.WriteLine(" IA.Func() Called !");
    }

    interface IB : IA
    {
        void IA.Func() => Console.WriteLine(" IB.Func() Called !");
    }

    interface IC : IA
    {
        void IA.Func() => Console.WriteLine(" IC.Func() Called !");
    }

    class Derived : IB,IC
    {
        // Explicit implementation of IA.Func(), will be called on IA reference only -- not on Derived reference.
        //void IA.Func() => Console.WriteLine(" Derived.Func() Called !");

        // Implicit implementation of IA.Func()
        public void Func() => Console.WriteLine(" Derived.Func() Called !");
    }

    internal class Progrm
    {
        static void Main1(string[] args)
        {
            ILogger log1 = new ConsoleLogger();
            log1.Log(" ONE "); // ConsoleLogger.Log() called -- Overridden method
            log1.LogError(" ONE ONE "); // ConsoleLogger.LogError() called -- Overridden method
            log1.LogWarning(" ONE ONE ONE "); // ILogger.LogWarning() called -- Not Overridden method

            ConsoleLogger log = new ConsoleLogger();
            log.Log(" TWO "); // ConsoleLogger.Log() called -- Overridden method
            log.LogError(" TWO TWO "); // ConsoleLogger.LogError() called -- Overridden method
                                       //log.LogWarning(); // Compiler Error -- Not Overridden method

            // Using Derived class reference, cannot access default interface method
            // Using Derived class reference, can only access the overridden method of the interface.
        }

        static void Main(string[] args)
        {
            IA obj = new Derived();
            obj.Func(); // Derived.Func() called -- Implicit implementation of IA.Func()
            Derived obj1 = new Derived();
            obj1.Func(); // Derived.Func() called -- Implicit implementation of IA.Func()
        }
    }
}
