using System;
using System.Collections.Generic;

namespace Day03_01EFDatabaseFirstApproach.Models;

//Auto Generated
public partial class Emp
{
    public int No { get; set; }

    public string? Name { get; set; }

    public string? Address { get; set; }
}

#region Earlier Emp used to get generated like below

//Auto Generated
//public partial class Emp
//{

//    partial void Validate(string propertyName, object value);
//	private int _No;

//	public int No
//	{
//		get { return _No; }
//		set { _No = value; Validate("No", value); }
//	}


//	private string _Name;

//	public string Name
//	{
//		get { return _Name; }
//		set { _Name = value; Validate("Name", value); }
//    }


//	private string _Address;

//	public string Address
//	{
//		get { return _Address; }
//		set { _Address = value; Validate("Address", value); }
//    }

//}

#endregion