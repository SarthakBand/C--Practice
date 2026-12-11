using System;
using System.Collections.Generic;
using System.Text;

namespace GC_ResourceMgmt
{
    // class LogiClass - Finalize() + IDisposable + using Block
    public class LogiClass : IDisposable
    {
        public LogiClass()
        {
            // Open file
            Console.WriteLine(" public LogiClass() ");
        }

        public void Dispose()
        {
            Console.WriteLine("LogiClass.Dispose() - Release unmanaged resources");
        }

        ~LogiClass() // internally becomes finalize() method
        {
            // Close file
            Console.WriteLine("LogiClass Destructor - Release unmanaged resources");
        }
    }
    internal class Program
    {
        static void Main1(string[] args)
        {
            LogiClass logi = new LogiClass();
            logi.Dispose();
            // delete logi; // not allowed in JAVA / C# - no delete operator
            logi = null; // obj is not referenced by any reference.
            // Such referenced objects are auto garabage collected;

            GC.Collect();// Request GC
            // Internallly GC is a thread -- that release memory of unreferenced objects.
            //GC.Collect() -- increase priority of GC thread to release memory of unreferenced objects.
            GC.WaitForPendingFinalizers();
            // If objects are marked for destruction and destructor/Finalize() is 
            // implemented, then wait for execution of all pending Finalize() methods.
            Console.WriteLine("Main() End");


        }

        static void Main2(string[] args)
        {
            // Dispose() with try-catch-finally block
            try
            {
                using (LogiClass logi = new LogiClass())
                {
                    // use the logi object
                    // logi.Dispose(); is auto called.
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }

        static void Main(string[] args)
        {
            //using block
            using (LogiClass logi = new LogiClass())
            {
                // use the logi object
                // logi.Dispose(); is auto called.
            }
        }
    }
}
