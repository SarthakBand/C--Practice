using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Reflections
{
    internal class Program
    {
        #region Simple Reflection Example
        static void Main1(string[] args)
        {
            string path = "F:\\CLASSWORK\\C--Practice\\Day08\\ClassworkEight\\MathLib\\bin\\Debug\\MathLib.dll";

            Assembly assembly = Assembly.LoadFrom(path);

            Type[] types = assembly.GetTypes();

            foreach(Type type in types)
            {
                Console.WriteLine($" {type.FullName} - Type Object created using Reflection ");

                var allAttributesOnType = type.GetCustomAttributes();
                bool isSerializable = false;

                foreach(var attribute in allAttributesOnType)
                {
                    if(attribute is SerializableAttribute)
                    {
                        isSerializable = true;
                        break;
                    }
                }

                if (isSerializable)
                {
                    Console.WriteLine($" {type.FullName} is Serializable ");
                }
                else 
                    Console.WriteLine($" {type.FullName} is NOT Serializable ");

                MethodInfo[] allMethods = type.GetMethods();

                foreach(MethodInfo method in allMethods)
                {
                    Console.WriteLine();
                    Console.Write($" -- {method.Name} ( ");

                    ParameterInfo[] allParams = method.GetParameters();

                    foreach(ParameterInfo param in allParams)
                    {
                        Console.Write(param.ParameterType + " : " + param.Name + "  ");
                    }

                    Console.Write(" ) ");
                    Console.WriteLine();
                }
            }
            
            Console.ReadLine();
        }
        #endregion


        #region Method Call using Reflection
        static void Main(string[] args)
        {
            string path = "F:\\CLASSWORK\\C--Practice\\Day08\\ClassworkEight\\MathLib\\bin\\Debug\\MathLib.dll";

            Assembly assembly = Assembly.LoadFrom(path);

            Type[] types = assembly.GetTypes();

            foreach (Type type in types)
            {
                Object obj = assembly.CreateInstance(type.FullName);
                //Object obj = Activator.CreateInstance(type);

                Console.WriteLine($"{type.FullName} - Type Object ( {obj} ) created using Reflection ");

                MethodInfo[] allMethods = type.GetMethods();

                foreach (MethodInfo method in allMethods)
                {
                    Console.WriteLine();
                    Console.WriteLine($" -- {method.Name} -- is getting called ! ");

                    ParameterInfo[] allParams = method.GetParameters();

                    Object[] methodParameterValues = new Object[allParams.Length];

                    for (int i = 0; i < allParams.Length; i++)
                    {
                        ParameterInfo param = allParams[i];
                        Console.WriteLine($" Enter the value of type : {param.ParameterType} -- for parameter name : {param.Name} ");

                        string userInput = Console.ReadLine();
                        methodParameterValues[i] = Convert.ChangeType(userInput, param.ParameterType);
                    }

                    Object result = type.InvokeMember(method.Name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.InvokeMethod, null, obj, methodParameterValues);

                    Console.WriteLine($" Result of the {method.Name} method is : {result} ");
                    Console.WriteLine();
                    Console.ReadLine();
                }
                Console.ReadLine();
            }
        }
        #endregion
    }

}

