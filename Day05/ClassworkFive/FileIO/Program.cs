using System;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

namespace FileIO
{
    internal class Program
    {
        static void Main1(string[] args)
        {
            const string filePath = "F:\\CLASSWORK\\C--Practice\\Day04\\text.txt";
            // Helper class -- File -- write text in file
            Console.WriteLine(" Enter your text :");
            string line = Console.ReadLine();
            File.AppendAllText(filePath, line); // internally use FileStream for write operation

            // Helper class -- File -- read text from file
            string text = File.ReadAllText(filePath); // internally use FileStream for read operation
            Console.WriteLine("Text from file :"); 
            Console.WriteLine(text);
        }

        static void Main2(string[] args)
        {
            // list all drives
            string[] drives = Directory.GetLogicalDrives();
            foreach(var item in drives)
            {
                Console.WriteLine("Drives " + item);
            }

            // list dir contents
            string DirPath = "F:\\CLASSWORK\\C--Practice\\Day04";
            var files = Directory.EnumerateFiles(DirPath);
            foreach(var item in files)
                Console.WriteLine("Files " + item);
            var dirs = Directory.EnumerateDirectories(DirPath);
            foreach (var dir in dirs)
                Console.WriteLine(dir);

        }

        static void Main3(string[] args)
        {
            // Write data into "text file".
            const string FilePath = "F:\\CLASSWORK\\C--Practice\\Day04\\text.txt";
            //Create FileStream Object
            FileStream fs = new FileStream(FilePath, FileMode.OpenOrCreate, FileAccess.Write);
            // Create StreamWriter on FileStream
            StreamWriter wr = new StreamWriter(fs);
            // Write data using StreamWriter
            wr.WriteLine(" Hello From Laptop");
            wr.Write(123);
            wr.WriteLine(); // New Line
            wr.Write(true);
            wr.WriteLine();  // New Line
            wr.Write(3.1234);
            wr.WriteLine(); // New Line
            // Close StreamWriter 
            wr.Close();
            //Close FileStream
            fs.Close();

            Console.WriteLine("Data written into file successfully."); 
        }


        static void Main4(string[] args)
        {
            const string FilePath = "F:\\CLASSWORK\\C--Practice\\Day04\\text.txt";
            FileStream fs = new FileStream(FilePath, FileMode.OpenOrCreate, FileAccess.Read);
            StreamReader rd = new StreamReader(fs);

            while (true)
            {
                string line = rd.ReadLine();
                if (line == null)
                    break;
                Console.WriteLine();
            }
            rd.Close();
            fs.Close();
        }

        [Serializable]
        class Person
        {
            public string Name { get; set; }
            [NonSerialized] // can only be applied on fields not on properties 
            private int _age;
            public int Age
            {
                get { return _age; }
                set { _age = value; }
            }

            public override string ToString()
            {
                return $"Name : {Name} Age : {Age}";
            }
        }

        static void Main(string[] args)
        {
            // Create object to serialize       
            Person p1 = new Person() { Name = "John", Age = 30 };
            // Create BinaryFormatter (deprecated)
            BinaryFormatter bf = new BinaryFormatter();
            // Create FileStream -- for writing 
            const string FilePath = "F:\\CLASSWORK\\C--Practice\\Day04\\person.bin";
            FileStream fs = new FileStream(FilePath, FileMode.OpenOrCreate, FileAccess.Write);
            // Serialize the object using formatter into the stream 
            bf.Serialize(fs,p1);
            // Close FileStream
            fs.Close();

            FileStream fsIn = new FileStream(FilePath, FileMode.Open, FileAccess.Read);
            Object p2 = bf.Deserialize(fsIn);
            Console.WriteLine(p2);

            // This code does not work, because the BinaryFormatter is obsolete and deprecated for current .NET version.
            // To make this code run , find some other workaround to serialize and deserialize the object.


        }
    }
}
