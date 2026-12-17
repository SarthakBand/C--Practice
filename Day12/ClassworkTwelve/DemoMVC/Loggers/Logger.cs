namespace DemoMVC.Loggers
{
    public class Logger
    {
        private static Logger logger = new Logger();

        public static Logger CurrentLogger
        {
            get { return logger; }
        }

        public void Log(string message)
        {
            string path = "F:/CLASSWORK/C--Practice/Day12/logFile.txt";

            FileStream fileStream = null;

            if (File.Exists(path))
            {
                fileStream = new FileStream(path, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fileStream = new FileStream(path, FileMode.Create, FileAccess.Write);
            }

            StreamWriter streamWriter = new StreamWriter(fileStream);

            streamWriter.WriteLine("Looged at: " + DateTime.Now.ToString()+ "  ::  "+message);

            streamWriter.Close();
            fileStream.Close();

            streamWriter.Dispose();
            fileStream.Dispose();
        }
    }
}
