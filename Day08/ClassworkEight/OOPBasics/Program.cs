using System;
using System.Collections.Generic;
using System.Text;

namespace OOPBasics
{
    internal class Program
    {
        #region Main Method
        static void Main(string[] args)
        {
            ReportFactory reportFactory = new ReportFactory();

            Console.WriteLine("Enter the report type (1 for PDF, 2 for DOCX, 3 for Excel, 4 for TXT):");

            int choice = Convert.ToInt32(Console.ReadLine());

            Report report = reportFactory.CreateReport(choice);

            report.GenerateReport();

            Console.WriteLine("\nUsing Reflection based Factory Pattern:");
            Report reportR = reportFactory.CreateReportR(choice);
            reportR.GenerateReport();
            Console.WriteLine($"\nReport Type: {reportR.GetType().Name}");
            Console.ReadLine();
        }
        #endregion
    }

    #region Fetching Report Name from Database based on Report
    public class DB
    {
        public static string GetReportName(int reportType)
        {
            // Imagine you are fetching the report name from a database based on the reportType parameter
            // type 
            // more like
            // SELECT reportName FROM Reports WHERE reportType  = 1
            // SELECT reportName FROM Reports WHERE reportType  = 2
            // SELECT reportName FROM Reports WHERE reportType  = 3

            if (reportType == 1)
            {
                return "OOPBasics.PDF";
            }
            else if (reportType == 2)
            {
                return "OOPBasics.DOCX";
            }
            else
            {
                return "OOPBasics.Excel";
            }
        }
    }
    #endregion


    #region Factory Pattern - IF-ELSE based Factory Pattern and Reflection based Factory Pattern
    public class ReportFactory
    {
        #region IF-ELSE based Factory Pattern 
        public Report CreateReport(int reportType)
        {
            // IF-ELSE Statement to create the report based on the reportType parameter
            if (reportType == 1)
                return new PDF();
            else if (reportType == 2)
                return new DOCX();
            else if (reportType == 3)
                return new Excel();
            else
                return new TXT();
        }
        #endregion

        #region Factory Pattern using Reflection
        public Report CreateReportR(int reportType)
        {
            //Reflection based Factory Pattern 
            string reportName = DB.GetReportName(reportType);

            Type type = Type.GetType(reportName);

            return (Report)Activator.CreateInstance(type);
        }
        #endregion
    }
    #endregion 

    #region Abstract Class Report
    public abstract class Report
    {
        protected abstract void Create();
        protected abstract void Parse();
        protected abstract void Validate();
        protected abstract void Save();

        public virtual void GenerateReport()
        {
            Create();
            Parse();
            Validate();
            Save();
        }
    }
    #endregion


    #region CLass TXT inheriting SpecialReport
    public class TXT : SpecialReport
    {
        protected override void Create()
        {
            Console.WriteLine("Creating TXT report...");
        }
        protected override void Parse()
        {

            Console.WriteLine("Parsing TXT report...");
        }

        protected override void Validate()
        {
            Console.WriteLine("Validating TXT report...");
        }
        protected override void Save()
        {
            Console.WriteLine("Saving TXT report...");
        }

        protected override void Revalidate()
        {
            Console.WriteLine("Revalidating TXT report...");
        }
    }
    #endregion

    #region Class DOCX inheriting Abstract Class Report
    public class DOCX : Report
    {
        protected override void Create()
        {
            Console.WriteLine("Creating DOCX report...");
        }
        protected override void Parse()
        {
            Console.WriteLine("Parsing DOCX report...");
        }
        protected override void Validate()
        {
            Console.WriteLine("Validating DOCX report...");
        }
        protected override void Save()
        {
            Console.WriteLine("Saving DOCX report...");
        }
    }
    #endregion

    #region Class PDF inheriting Abstract Class Report
    public class PDF : Report
    {
        protected override void Create()
        {
            Console.WriteLine("Creating PDF report...");
        }
        protected override void Parse()
        {
            Console.WriteLine("Parsing PDF report...");
        }
        protected override void Validate()
        {
            Console.WriteLine("Validating PDF report...");
        }
        protected override void Save()
        {
            Console.WriteLine("Saving PDF report...");
        }
    }
    #endregion

    #region Class Excel inheriting Abstract Class Report
    public class Excel : Report
    {
        protected override void Create()
        {
            Console.WriteLine("Creating Excel report...");
        }
        protected override void Parse()
        {
            Console.WriteLine("Parsing Excel report...");
        }
        protected override void Validate()
        {
            Console.WriteLine("Validating Excel report...");
        }
        protected override void Save()
        {
            Console.WriteLine("Saving Excel report...");
        }
    }
    #endregion

    #region Abstract Class SpecialReport inheriting Abstract Class Report
    public abstract class SpecialReport : Report
    {
        protected abstract void Revalidate();
        public override void GenerateReport()
        {
            Create();
            Parse();
            Validate();
            Revalidate();
            Save();
        }
    }
    #endregion
}
