using Day03_01EFDatabaseFirstApproach.Models;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Day03_01EFDatabaseFirstApproach
{
    internal class Program
    {
        static void Main(string[] args)
        {
            KdbContext kdbContext = new KdbContext();

            #region Select
            //Select

            foreach (var emp in kdbContext.Emps.ToList())
            {
                Console.WriteLine(emp.No + " | " + emp.Name + " | " + emp.Address);
            }
            #endregion

            #region Insert
            //Insert

            //Emp emp = new Emp();
            //Console.WriteLine("Enter Name:");
            //emp.Name = Console.ReadLine();

            //Console.WriteLine("Enter Address: ");
            //emp.Address = Console.ReadLine();

            //kdbContext.Emps.Add(emp);
            //kdbContext.SaveChanges();

            #endregion

            #region Update
            //Update

            //Console.WriteLine("Enter No to find and update Emp:");
            //int No = Convert.ToInt32(Console.ReadLine());

            //Emp emp = kdbContext.Emps.Find(No);

            //Console.WriteLine("Enter New Name:");
            //emp.Name = Console.ReadLine();

            //Console.WriteLine("Enter New Address: ");
            //emp.Address = Console.ReadLine();

            //kdbContext.SaveChanges();
            #endregion

            #region Delete
            //Delete

            //Console.WriteLine("Enter No to find and delete Emp:");
            //int No = Convert.ToInt32(Console.ReadLine());

            //Emp emp = kdbContext.Emps.Find(No);

            //kdbContext.Emps.Remove(emp);
            //kdbContext.SaveChanges();
            #endregion

            Console.ReadLine();
            
        }
    }
}
