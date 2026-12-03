using System;
using System.Collections.Generic;
using System.Text;

/*
 Emp Hierarchy implementation
  Emp class -- abstract
      - Id, Salary
      - CalcIncome() -- virtual
      - DoWork() -- abstract
  Labor class
      - _hours, _rate
      - Properties (Hours , Rate) -- Salary = Hours * Rate
      - DoWork() -- Physical Work -- override
  Manager class
      - Bonus
      - CalcIncome() = Salary + Bonus -- override sealed
          - Fixed for all Managers
      - DoWork() -- Management Work -- override
  SalesManager class
      - CalcIncome() -- Error
      - DoWork() -- Not required ? // may override DoWork()
  HRManager class
      - DoWork() -- Not required ?
  Salesman class
      - Commission ( double) 
      - CalcIncome() -- Salary + Commission -- override -- 
      - DoWork() -- Sales Work -- override
  Clerk class -- sealed
      - No grading/classification for Clerk
      - DoWork() -- Clerical Work -- override
  IntelligentClerk -- cannot extend Sealed Class 

 Error: Multiple class inheritance is not supported in C#.
 class SpecialManager : HRManager, SalesManager
 {
 }
  EmpUtil class -- static
      - CalcTotalExpenses(Emp[] emps) -- static
  
*/
namespace OOP_Part02
{
    abstract class Emp
    {
        public int Id { get; set; }
        public double Salary { get; set; }

        public virtual double CalcIncome()
        {
            return Salary;
        }

        public abstract void DoWork();

    }

    class Labor : Emp
    {
        private int _hours;
        private double _rate;
        public int Hours
        {
            get
            {
                return _hours;
            }
            set
            {
                _hours = value;
                Salary = Hours * Rate;
            }
        }
        public double Rate
        {
            get
            {
                return _rate;
            }
            set
            {
                _rate = value;
                Salary = Hours * Rate;
            }
        }

        public override void DoWork()
        {
            Console.WriteLine("Physical Work ! ");
        }

    }

    class Manager : Emp
    {
        public double Bonus
        {
            get;
            set;
        }

        public sealed override double CalcIncome()
        {
            return Salary + Bonus;
        }

        public override void DoWork()
        {
            Console.WriteLine(" Manager Work ! ");
        }
    }

    class SalesManager : Manager
    {
        // sealed method cannot be overidden 

        /*
         public override void CalcIncome()
        {
            return Salary + Bonus;
        }
        */

        public override void DoWork()
        {
            Console.WriteLine(" SalesManager Work ! ");
        }
    }

    class HRManager : Manager
    {
        // Not compulsory  to override abstract method from Indirect base class
        public override void DoWork()
        {
            Console.WriteLine(" HRManager Work ! ");
        }
    }

    class Salesman : Emp
    {
        public double Commision
        {
            get;
            set;
        }

        public override double CalcIncome()
        {
            return Salary + Commision;
        }

        public override void DoWork()
        {
            Console.WriteLine(" Salesman Work ! ");
        }
    }

    sealed class Clerk : Emp
    {
        // Sealed Classes cannot be inherited 
        public override void DoWork()
        {
            Console.WriteLine("Clerical Work ! ");
        }
    }

    /*
     class InteligentClerk : Clerk 
    {
    }
    */

    // Multiple Inheritance is not allowed 
    //class SpecialManager : SalesManager, HRManager
    //{

    //}


    internal class Program
    {
        class EmpUtil
        {
            public static double CalculateTotalExpenses(Emp[] emps)
            {
                double total = 0.0;
                foreach (Emp e in emps)
                {
                    total = total + e.CalcIncome();
                }
                return total;
            }
        }

        static void Main(string[] args)
        {
            // Emp e = new Emp(); // abstract class object cannot be created
            // Emp [] e = new Emp[4];

            Emp[] emps = new Emp[5]
            {
                new Manager() { Id=1, Salary=10000.123, Bonus= 2000.345},
                new Clerk() { Id=2, Salary=3400.544},
                new Salesman(){ Id= 3, Salary=  12300.43, Commision=3000.43},
                new HRManager(){ Id=4, Salary= 50001.32, Bonus=5000.23},
                new Labor() { Id=5, Hours=100, Rate=34.3}
            };
            double totalExp = EmpUtil.CalculateTotalExpenses(emps);
            Console.WriteLine($" Total Expense : {totalExp}");

        }
    }
}
