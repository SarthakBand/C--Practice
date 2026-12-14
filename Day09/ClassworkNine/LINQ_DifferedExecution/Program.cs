namespace LINQ_DifferedExecution
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Emp> emps = new List<Emp>()
            {
                new Emp(){ No = 11, Name = "Lavdya Rohit", Address = "Barapur"},
                new Emp(){ No = 12, Name = "Chodi Modi", Address = "GANDed"},
                new Emp(){ No = 13, Name = "kiRAND", Address = "BhiGAND"},
                new Emp(){ No = 14, Name = "Shreyas", Address = "Wardha"},
                new Emp(){ No = 15, Name = "Onkar", Address = "GANDed"}
            };

            #region Simple for Each Based Filter
            //List<Emp> result = new List<Emp>();

            //foreach (var emp in emps)
            //{
            //    if (emp.Address.Contains("e"))
            //    {
            //        Console.WriteLine($"{emp.Name} - {emp.Address}");
            //        result.Add(emp);
            //    }
            //}
            #endregion

            #region LINQ Based Filter
            //NOTE : Try below code with and without ToList() method to see the difference in output

            //var result = (from emp in emps
            //              where emp.Address.Contains("e")
            //              select emp);

            //emps.Add(new Emp() { No = 16, Name = "Socum", Address = "Chaudemati" });
            ////Console.WriteLine(result);
            //foreach (var emp in result)
            //{
            //    Console.WriteLine(emp.Name + " - " + emp.Address);
            //}
            #endregion

            #region Understand how the LINQ Query is Resolved
            var result1 = emps.Where(e => e.Address.Contains("e")).Select(e => e).ToList();

            var result2 = emps.Where(e => e.Address.Contains("e")).Select(e => e.Name).ToList();

            var result3 = emps.Where(e => e.Address.Contains("e")).Select(e => new ResultHolder() { EName = e.Name, EAddress = e.Address }).ToList();

            var result4 = emps.Where(e => e.Address.Contains("e")).Select(e => new { EName = e.Name, EAddress = e.Address }).ToList();

            #endregion
        }
        public class ResultHolder
        {
            public string EName { get; set; }
            public string EAddress { get; set; }
        }
    }

    public class Emp
    {
        public int No { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

    }
}
