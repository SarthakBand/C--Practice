using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace Serialization
{
    #region Class Book
    public class Book
    {
        [JsonPropertyName("Id")]
        public int Id { get; set; }
        [JsonPropertyName("Title")]
        public string Title { get; set; }
        [JsonPropertyName("Author")]
        public string Author { get; set; }
        [JsonPropertyName("Subject")]
        public string Subject { get; set; }
        [JsonPropertyName("Price")]
        public double Price { get; set; }

        [JsonIgnore]
        public double Tax
        {
            get { return Price * 0.15; }
        }
        public override string ToString()
        {
            return $"Id: {Id}, Title: {Title}, Author: {Author}, Subject: {Subject}, Price: {Price}, Tax: {Tax}";
        }
    }
    #endregion


    internal class Program
    {
        #region Book List
        public static List<Book> list = new List<Book>()
        {
             new Book() { Id=1, Title="Atlas Shrugged", Author="Ayn Rand", Subject="Fiction", Price=657.55},
                new Book() { Id=2, Title="1984", Author="George Orwell", Subject="Dystopian Fiction", Price=399.99 },
                new Book() { Id=3, Title="To Kill a Mockingbird", Author="Harper Lee", Subject="Fiction", Price=349.50 },
                new Book() { Id=4, Title="The Great Gatsby", Author="F. Scott Fitzgerald", Subject="Classic Fiction", Price=299.00 },
                new Book() { Id=5, Title="Brave New World", Author="Aldous Huxley", Subject="Science Fiction", Price=375.75 },
                new Book() { Id=6, Title="The Catcher in the Rye", Author="J.D. Salinger", Subject="Fiction", Price=325.40 },
                new Book() { Id=7, Title="The Hobbit", Author="J.R.R. Tolkien", Subject="Fantasy", Price=450.00 },
                new Book() { Id=8, Title="Fahrenheit 451", Author="Ray Bradbury", Subject="Dystopian Fiction", Price=289.99 },
                new Book() { Id=9, Title="Pride and Prejudice", Author="Jane Austen", Subject="Classic Romance", Price=310.25 },
                new Book() { Id=10, Title="The Alchemist", Author="Paulo Coelho", Subject="Philosophical Fiction", Price=360.00 }

        };
        #endregion

        #region XML Serialization & Deserialization

        static void Main1(string[] args)
        {
            //XML Serialization & Deserialization
            // Create serializer
            XmlSerializer serialize = new XmlSerializer(typeof(List<Book>));

            //Open file 
            string path = @"D:\books.xml";
            FileStream fs = new FileStream(path, FileMode.Create, FileAccess.ReadWrite);

            // Serialize the object
            serialize.Serialize(fs, list);
            Console.WriteLine("File Serialized and Saved Successfully");

            // Take file position to the start of the file
            fs.Seek(0, SeekOrigin.Begin);

            // Deserialize the object
            List<Book> newList = (List<Book>)serialize.Deserialize(fs);

            // Close the file
            fs.Close();

            foreach (var book in newList)
            {
                Console.WriteLine(book);
            }
        }
        #endregion

        #region JSON Serialization & Deserialization
        static void Main2(string[] args)
        {
            // JSON Serialization & Deserialization
            // Open file
            using (FileStream fs = new FileStream(@"D:\books.json", FileMode.Create, FileAccess.ReadWrite))
            {
                // serialize the object 
                JsonSerializer.Serialize(fs, list);
                Console.WriteLine(" File Serialized and Saved Successfully ");

                // Take file position to the start of the file
                fs.Seek(0, SeekOrigin.Begin);

                // Deserialize the object
                List<Book> newList = (List<Book>)JsonSerializer.Deserialize(fs, typeof(List<Book>));

                // Deserialize the object
                foreach (var book in newList)
                    Console.WriteLine(book);
            } // Close file => fs.Dispose() will be called automatically to close the file

        }
        #endregion

        #region Class Novel
        class Novel
        {
            [JsonPropertyName("Srno")]
            public int Id { get; set; }
            [JsonPropertyName("Title")]
            public string Title { get; set; }
            [JsonPropertyName("Category")]
            public string Category { get; set; }
            [JsonPropertyName("Author")]
            public string Author { get; set; }
            [JsonPropertyName("Price")]
            public double Price { get; set; }

            public override string ToString()
            {
                return $"Id: {Id}, Title: {Title}, Category: {Category}, Author: {Author}, Price: {Price}";
            }
        }
        #endregion

        #region Accessing JSON Data from Web API (HttpClient)
        static void Main(string[] args)
        {
            string url = @"https://nilesh-g.github.io/learn-web/data/novels.json";
            using(HttpClient client = new HttpClient())
            {
                string text = client.GetStringAsync(url).Result;
                Console.WriteLine(text);
                List<Novel> novels = (List<Novel>) JsonSerializer.Deserialize(text, typeof(List<Novel>));

                foreach (var novel in novels)
                    Console.WriteLine(novel);
            } // client.Dispose() Destroy the client object and free the resources
        }
        #endregion


    }
}
