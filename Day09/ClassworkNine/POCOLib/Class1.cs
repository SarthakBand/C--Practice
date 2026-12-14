using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserDefinedAttributes;

namespace POCOLib
{
    public class Class1
    {
    }

    [Table(TableName = "Employee")]
    public class Emp
    {
        [Column(ColumnName = "No", ColumnType = "int")]
        public int No { get; set; }

        [Column(ColumnName = "Name", ColumnType = "varchar(50)")]
        public string Name { get; set; }

        [Column(ColumnName = "Address", ColumnType = "varchar(50)")]
        public string Address { get; set; }
    }

    [Table(TableName = "Customer")]
    public class Customer
    {
        [Column(ColumnName = "CustomerId", ColumnType = "int")]
        public int CustomerId { get; set; }

        [Column(ColumnName = "CustomerName", ColumnType = "varchar(50)")]
        public string CustomerName { get; set; }

        [Column(ColumnName = "CustomerAddress", ColumnType = "varchar(50)")]
        public string CustomerAddress { get; set; }

    }

}
