using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


//You need not write this code today in the lab. 
//Kindly ignore


namespace Day03_01EFDatabaseFirstApproach.Models
{
    
#region This is how validations are handled today in EF Core for Auto generated getter setters in POCO
    //public class MyCustomValidation: ValidationAttribute
    //{
    //    public override bool IsValid(object? value)
    //    {
    //        //Your logic returning true / false
    //        // check if value is 11 
    //        return base.IsValid(value);
    //    }
    //}
    //public class MyValidationClass
    //{
    //    [MyCustomValidation(ErrorMessage = "Name can not be 1111.")]
    //    [Required(ErrorMessage = "Name is required.")]
    //    public string? Name { get; set; }

    //    [Required(ErrorMessage = "Address is required.")]
    //    public string? Address { get; set; }
    //}

    //[MetadataType(typeof(MyValidationClass))]
    //public partial class Emp
    //{
    //}
    #endregion

 //My Own Code to understand partial method usage in earlier version of EF
    //public partial class Emp
    //{
    //    partial void Validate(string propertyName, object value)
    //    {
    //        if (propertyName == "No")
    //        {
    //            //Validate value of No here and return exception if wrong
    //        }
    //        else if (propertyName == "Name")
    //        {
    //            // Validate value of Name here and return exception if wrong
    //        }
    //        else if (propertyName == "Address")
    //        {
    //            // Validate value of Address here and return exception if wrong
    //        }
    //        else
    //        {
    //            //Do nothing!
    //        }
    //    }
    //}
}
