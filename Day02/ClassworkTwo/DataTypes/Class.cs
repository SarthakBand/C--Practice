using System.ComponentModel.Design;

namespace DataTypes
{
    internal class Class
    {
        static void Main1(string[] args)
        {
            #region Type Conversion using Parse()
            string str = "123";
            int num = int.Parse(str);

            Console.WriteLine($"num = {num}");
            // Convert string to int using Parse()
            // System.FormatException, if string is not valid integer.
            #endregion

            #region Type Conversion using Convert class
            String str1 = "456";
            int num1 = Convert.ToInt32(str1);
            Console.WriteLine($"num1 = {num1}");
            #endregion
        }

        static void Main2(string[] args)
        {
            int num = 22, num1 = 7;
            int res = num / num1;
            // int / int 
            // int
            // int <= int
            // Console.WriteLine($"res = {res}");
            float res1 = (float)num / num1;
            Console.WriteLine($"res1 = {res1}");
            // int / int 
            // int => float
            // float <= float


            float res3 = (float)((double)num / num1);
            // double / int 
            // double 
            // float <= double  == NOT OK 
            Console.WriteLine($"Result : {res3}");

        }

        static void Main( string[] args)
        {
            // short type range -- -32768 to +32767
            unchecked  // Default Behaviour
            {
                short ss = 32676;
                ss++;
                Console.WriteLine($" SS = {ss}");
                // Accidental Overflow  may produce in wrong results 
                // Overflow will change the sign (Roll Over)
            }

            checked
            {
                short sss = 32767;
                sss++;
                Console.WriteLine($" SSS = {sss}");
                // Overflow is detected at runtime and will raise OverflowException
            }
            // In C#, all exceptions are unchecked exceptions (Compared to Java)
            // "Checked" & "Unchecked" keywords are not exception types -- They are for overflow check. 
        }
    }
}
