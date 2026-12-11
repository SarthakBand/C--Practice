using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;
using System.Text.Json;

namespace Dynamic
{
    internal class Program
    {
        static void Main1(string[] args)
        {
            // var variables -- static typing -- type is inferred by compiler 
            var num = 103; // compiler guess type as "int" (based on init)
            // num = "ABC"; // error : cannot change num type from int to string

            // dynamic variables with different types 
            dynamic str = "CAD";
            Console.WriteLine("STR : " + str);
            Console.WriteLine("STR to Lower : " + str.ToLower());
            Console.WriteLine("STR Type : " + str.GetType()); // String

            str = 12.431;
            Console.WriteLine("MODIFIED STR : " + str);
            Console.WriteLine("STR TYPE : " + str.GetType()); // Double

            dynamic flag = true; // bool (runtime type)
            dynamic number = 1; // int (runtime type)

            dynamic list = new List<string>(); // List<string> (dynamic type);
            list.Add("ABC");

            // dynamic variables with anonymous object
            dynamic p = new
            {
                Name = "John Wick",
                Age = 45,
                Address = "New York"
            };
            Console.WriteLine("Name : " + p.Name);
            //Console.WriteLine(" p.Addr : " + p.Addr);
            //Unhandled exception. Microsoft.CSharp.RuntimeBinder.RuntimeBinderException: '<>f__AnonymousType0<string,int,string>' does not contain a definition for 'Addr'
        }

        static void Main2(string[] args)
        {
            // Dynamic Dictionary -- ExpandoObject
            dynamic objo = new ExpandoObject();
            objo.Name = "John Wick";
            objo.Age = 45;
            objo.University = "MIT";
            Console.WriteLine(" Obj => "+objo);
            Console.WriteLine("Name => " + objo.Name);
            Console.WriteLine("Age => " + objo.Age);
        }

        static void Main(string[] args)
        {
            string url = @"https://nilesh-g.github.io/learn-web/data/novels.json";
            using( var client = new HttpClient())
            {
                string text = client.GetStringAsync(url).Result;
                dynamic novels = JsonSerializer.Deserialize(text, typeof(ExpandoObject));

                foreach(dynamic n in novels)
                    Console.WriteLine(n.srno+" : "+n.title+" : " +n.price);
            }
        }
    }
}
