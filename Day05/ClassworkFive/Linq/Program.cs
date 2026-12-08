using System;
using System.Collections.Generic;
using System.Text;

namespace Linq
{
    // ERROR : var - only for local variables
    //class Test
    //{
    //    var variables = 10; // Not allowed for class fields 
    //}
    internal class Program
    {
        #region var keyword
        static void Main1(string[] args)
        {
            // var local variables -- statically typed
            // var keyword - data types is inferred by compiler.
            var num = 123;
            var flag = true;
            var str = "Yooo";
            var number = 3.14;

            // ERROR : var cannot be reassigned to different type
            //number = "ABCD";

            // var with objects of any class
            var list = new List<string>();
            list.Add("ABC");
            list.Add("PQR");
            list.Add("XYZ");

            foreach (var item in list)
                Console.WriteLine(item);

            // var must be initialized at declaration
            //var test1;

            // var cannot be initialized to null
            //var test2 = null;

        }
        #endregion

        #region Anonymous types 
        static void Main2(string[] args)
        {
            // anonymous type --
            // can only hold readonly data (fields) -- typically assigned to "var" ref
            var p1 = new { Roll = 101, Name = "Rohit", Marks = 34.25 };
            // What is type of anonymous type ?
            Console.WriteLine(" Type of p1 : " + p1.GetType());
            // <>f__AnonymousType0`3[System.Int32,System.String,System.Double]

            // Can access fields (auto-implemented properties) on reference
            Console.WriteLine($" Roll : {p1.Roll}, Name : {p1.Name}, Marks : {p1.Marks}");

            // ToString(), Equals(), HashCode() -- auto-implemented
            Console.WriteLine($" p1 : {p1.ToString()}");

            var p2 = new { Roll = 101, Name = "Rohit", Marks = 34.25 };
            if (p1.Equals(p2))
            {
                Console.WriteLine("p1 and p2 are equal");
            }
            else
            {
                Console.WriteLine("p1 and p2 are not equal");
            }

            // Cannot explicitly implement any method in anonymous type

            // Collection of anonymous type object
            var arr = new[]
            {
                new { Roll = 1, Name="Rohit" },
                new { Roll = 2, Name="Ramesh" },
                new { Roll = 3, Name="Suresh" },
                //new { Roll = 4, Name="Mahesh", Marks=64.25 } // All elements of array must be of same type
            };

            // Traverse using foreach loop 
            foreach (var item in arr)
                Console.WriteLine(item);

            var list = new[]
            {
                new { Name="Rohit", Age=14},
                new { Name = "Ramesh", Age = 15 },
                new { Name = "Suresh", Age = 16 }
            }.ToList();
            Console.WriteLine(" List type : " + list.GetType());
            // List type : System.Collections.Generic.List`1[<>f__AnonymousType2`2[System.String,System.Int32]]
        }
        #endregion

        #region LINQ
        static void Main(string[] args)
        {
            // LINQ -- SQL like features in C# language
            // LINQ can be used on Collections, XML, Database, etc
            List<Emp> emps = new List<Emp>
            {
                new Emp { EmpId = 7369, Ename = "SMITH", Job = "CLERK", ManagerId = 7902, Hire = DateTime.Parse("1980-12-17"), Salary = 800.00, Commission = null, DeptId = 20 },
                new Emp { EmpId = 7499, Ename = "ALLEN", Job = "SALESMAN", ManagerId = 7698, Hire = DateTime.Parse("1981-02-20"), Salary = 1600.00, Commission = 300.00, DeptId = 30 },
                new Emp { EmpId = 7521, Ename = "WARD", Job = "SALESMAN", ManagerId = 7698, Hire = DateTime.Parse("1981-02-22"), Salary = 1250.00, Commission = 500.00, DeptId = 30 },
                new Emp { EmpId = 7566, Ename = "JONES", Job = "MANAGER", ManagerId = 7839, Hire = DateTime.Parse("1981-04-02"), Salary = 2975.00, Commission = null, DeptId = 20 },
                new Emp { EmpId = 7654, Ename = "MARTIN", Job = "SALESMAN", ManagerId = 7698, Hire = DateTime.Parse("1981-09-28"), Salary = 1250.00, Commission = 1400.00, DeptId = 30 },
                new Emp { EmpId = 7698, Ename = "BLAKE", Job = "MANAGER", ManagerId = 7839, Hire = DateTime.Parse("1981-05-01"), Salary = 2850.00, Commission = null, DeptId = 30 },
                new Emp { EmpId = 7782, Ename = "CLARK", Job = "MANAGER", ManagerId = 7839, Hire = DateTime.Parse("1981-06-09"), Salary = 2450.00, Commission = null, DeptId = 10 },
                new Emp { EmpId = 7788, Ename = "SCOTT", Job = "ANALYST", ManagerId = 7566, Hire = DateTime.Parse("1982-12-09"), Salary = 3000.00, Commission = null, DeptId = 20 },
                new Emp { EmpId = 7839, Ename = "KING", Job = "PRESIDENT", ManagerId = null, Hire = DateTime.Parse("1981-11-17"), Salary = 5000.00, Commission = null, DeptId = 10 },
                new Emp { EmpId = 7844, Ename = "TURNER", Job = "SALESMAN", ManagerId = 7698, Hire = DateTime.Parse("1981-09-08"), Salary = 1500.00, Commission = 0.00, DeptId = 30 },
                new Emp { EmpId = 7876, Ename = "ADAMS", Job = "CLERK", ManagerId = 7788, Hire = DateTime.Parse("1983-01-12"), Salary = 1100.00, Commission = null, DeptId = 20 },
                new Emp { EmpId = 7900, Ename = "JAMES", Job = "CLERK", ManagerId = 7698, Hire = DateTime.Parse("1981-12-03"), Salary = 950.00, Commission = null, DeptId = 30 },
                new Emp { EmpId = 7902, Ename = "FORD", Job = "ANALYST", ManagerId = 7566, Hire = DateTime.Parse("1981-12-03"), Salary = 3000.00, Commission = null, DeptId = 20 },
                new Emp { EmpId = 7934, Ename = "MILLER", Job = "CLERK", ManagerId = 7782, Hire = DateTime.Parse("1982-01-23"), Salary = 1300.00, Commission = null, DeptId = 10 }
            };
            Console.WriteLine(" All Employees : ");
            var empResult = from e in emps select e;

            foreach(var emp in empResult)
                Console.WriteLine(emp);

            List<Dept> depts = new List<Dept>
            {
                new Dept { DeptId = 10, Dname = "Accounting", Location = "New York" },
                new Dept { DeptId = 20, Dname = "Research", Location = "Dallas" },
                new Dept { DeptId = 30, Dname = "Sales", Location = "Chicago" },
                new Dept { DeptId = 40, Dname = "Operations", Location = "Boston" }
            };

            Console.WriteLine("\n All Departments : ");
            var deptResult = from d in depts select d;
            foreach (var dept in deptResult)
                Console.WriteLine(dept);

            #region Linq Method Synatax -- Basic Linq Operator 
            Console.WriteLine("\n Emps with Salary > 2000 : ");
            // SELECT * FROM Emps WHERE Salary > 2000;
            var res1 = emps.Where(e => e.Salary > 2000);
            foreach (var e in res1)
                Console.WriteLine(e);

            Console.WriteLine("\n Emps Sorted by Dept & By Job : ");
            // SELECT * FROM emps ORDER BY deptno, job;
            var res2 = emps.OrderBy(e => e.DeptId).ThenByDescending(e => e.Job);
            foreach(var e in res2)
                Console.WriteLine(e);

            Console.WriteLine("\n Emp Name & Salary : ");
            // SELECT ename, sal FROM emps;
            var res3 = emps.Select(e => new { Name = e.Ename, Salary = e.Salary});
            foreach (var e in res3)
                Console.WriteLine(e);

            var res4 = emps.Sum(e => e.Salary); // Avg(), Min(), Max(), Count()
            Console.WriteLine($"\n Total Salary : {res4}");
            #endregion

            #region Linq Method Syntax vs Query Synatx

            // Get all emps with sal > 2000 in sorted order of their name.
            // SELECT * FROM emps WHERE sal > 2000 ORDER BY ename;
            Console.WriteLine("\n Emps with Sal > 2000 in sorted order of their name : ");
            var res5 = emps.Where(e => e.Salary > 2000).OrderBy(e => e.Ename);
            foreach (var e in res5)
                Console.WriteLine(e);

            Console.WriteLine("\n Emps with Sal > 2000 in sorted order of Name Desc : ");
            var res6 = from e in emps
                       where e.Salary > 2000
                       orderby e.Ename descending
                       select e;
            foreach (var e in res6)
                Console.WriteLine(e);

            Console.WriteLine("\n Names & Salary's of all Emps in dept 10 : ");
            // SELECT ename, sal FROM emps WHERE deptno = 10;
            var res7 = from e in emps
                       where e.DeptId == 10
                       select new { Name = e.Ename, Salary = e.Salary };
            foreach (var e in res7)
                Console.WriteLine(e);
            #endregion

            #region Linq Hybrid - Query + Method Syntax
            Console.WriteLine("\n Top 3 Emps w.r.t. Salary : ");
            // SELECT * FROM emps ORDER BY sal DESC LIMIT 3;
            var res8 = from e in emps
                       orderby e.Salary descending
                       select e;
            var res9 = res8.Take(3); // NO LIMIT clause in LINQ query syntax
            foreach (var e in res9)
                Console.WriteLine(e);
            #endregion 

        }
        #endregion
    }

    public class Emp
    {
        public int EmpId { get; set; }
        public string Ename { get; set; }
        public string Job { get; set; }
        public int? ManagerId { get; set; }
        public DateTime Hire { get; set; }
        public double Salary { get; set; }
        public double? Commission { get; set; }
        public int DeptId { get; set; }

        public override string ToString()
        {
            return $"Emp -> Id: {EmpId}, Name: {Ename}, Job: {Job}, Manager: {ManagerId}, Hire: {Hire.ToShortDateString()}, Salary: {Salary}, Comm: {Commission}, Dept: {DeptId}";
        }
    }
    public class Dept
    {
        public int DeptId { get; set; }
        public string Dname { get; set; }
        public string Location { get; set; }
        public override string ToString()
        {
            return $"Dept -> Id: {DeptId}, Name: {Dname}, Location: {Location}";
        }
    }
}
