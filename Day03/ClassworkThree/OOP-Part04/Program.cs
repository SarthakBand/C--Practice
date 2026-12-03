using System;
using System.Collections.Generic;
using System.Text;

// interface IBackendDeveloper
//      void Develop(); , ServerCoding() 
// interface IFrontendDeveloper
//      void Develop(); , UiCoding() 
// class FresherFullStackDeveloper
//      void Develop() -- Develops both
interface IBackendDeveloper
{
    void Develop();
    void ServerCoding();
}

interface IFrontendDeveloper
{
    void Develop();
    void UiCoding();
}

// Multiple Interface Inheritance
class FresherFullStackDeveloper : IBackendDeveloper, IFrontendDeveloper
{
    public void Develop()
    {
        Console.WriteLine(" Fresher : Development ");
    }

    public void ServerCoding()
    {
        Console.WriteLine(" Fresher : Server Coding ");
    }

    public void UiCoding()
    {
        Console.WriteLine(" Fresher : UI Coding ");
    }
}

class ExperiencedFullStackDeveloper : IBackendDeveloper, IFrontendDeveloper
{
    public void ServerCoding()
    {
        Console.WriteLine(" Experienced : Server Coding ");
    }

    // Need separate implementation for IBacknedDeveloper.Develop() and IFrontendDeveloper.Develop()
    // Explicit interface implementation

    void IFrontendDeveloper.Develop()
    {
        Console.WriteLine(" Experienced Dev : Frontend Development ");
    }

    void IBackendDeveloper.Develop()
    {
        Console.WriteLine(" Experienced Dev : Backend Development");
    }

    public void UiCoding()
    {
        Console.WriteLine(" Experienced : UI Coding ");
    }
}
namespace OOP_Part04
{    
    internal class Program
    {
        static void Main(string[] args)
        {
            FresherFullStackDeveloper fresher = new FresherFullStackDeveloper();
            fresher.Develop();
            fresher.ServerCoding();
            fresher.UiCoding();

            IBackendDeveloper backendDev = new FresherFullStackDeveloper();
            backendDev.Develop();
            backendDev.ServerCoding();

            IFrontendDeveloper frontendDev = new FresherFullStackDeveloper();
            frontendDev.Develop();
            frontendDev.UiCoding();


            Console.WriteLine("========================== EXPERIENCED FULLSTACK DEVELOPER ==========================");

            ExperiencedFullStackDeveloper experiencedDev = new ExperiencedFullStackDeveloper();
            experiencedDev.ServerCoding();
            experiencedDev.UiCoding();
            //experiencedDev.Develop(); // this will not work, because Develop() is implemented explicitly for both interfaces

            IFrontendDeveloper frontendDeveloper = new ExperiencedFullStackDeveloper();
            frontendDeveloper.Develop(); // this will call IFrontendDeveloper.Develop()
            frontendDeveloper.UiCoding();
            //frontendDeveloper.ServerCoding(); // this will not work, because ServerCoding() is not part of IFrontendDeveloper interface

            IBackendDeveloper backendDeveloper = new ExperiencedFullStackDeveloper();
            backendDeveloper.Develop(); // this will call IBackendDeveloper.Develop()
            backendDeveloper.ServerCoding();
            //backendDeveloper.UiCoding(); // this will not work, because UiCoding() is not part of IBackendDeveloper interface
        }
    }
}
