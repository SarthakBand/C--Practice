using System.Reflection;
using UserDefinedAttributes;
namespace UserDefinedORM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var path = @"F:/CLASSWORK/C--Practice/Day09/ClassworkNine/POCOLib/bin/Debug/POCOLib.dll";

            Assembly assembly = Assembly.LoadFrom(path);

            Type[] allTypes = assembly.GetTypes();

            string queries = "";

            foreach(Type type in allTypes)
            {
                var attributes = type.GetCustomAttributes();

                foreach(Attribute attribute in attributes)
                {
                    if (attribute is Table)
                    {
                        Table table = (Table) attribute;
                        queries = queries + $"CREATE TABLE {table.TableName}";
                        break;
                    }
                }

                PropertyInfo[] allProperties = type.GetProperties();

                queries = queries + " ( ";

                // We are asking attribute to each property like No, Name, Address
                foreach(PropertyInfo property in allProperties)
                {
                    var allAttributesOnProperty = property.GetCustomAttributes();

                    foreach(var attribute in allAttributesOnProperty)   
                    {
                        if(attribute is Column)
                        {
                            Column col = (Column)attribute;

                            queries = queries + col.ColumnName + " " + " " + col.ColumnType + " , ";
                        }
                    }

                }

                queries = queries.TrimEnd(',');
                queries = queries + " ) ";

            }


            Console.WriteLine(queries);

            string query = @"F:\CDAC-AC\Sunbeam_Git_Data\dotnet\Day9\queries.sql";
            FileStream fs = new FileStream(query, FileMode.Create, FileAccess.Write);

            StreamWriter sw = new StreamWriter(fs);
            sw.WriteLine(queries);
            sw.Close();
            fs.Close();

        }
    }
}
