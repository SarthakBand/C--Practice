using System;
using Gen = System.Collections.Generic;
using System.Text;

//using Treespace;

namespace Namespace
{
    internal class ProgramTwo
    {
        static void Main(string[] args)
        {
            //Treespace.Tree t = new Treespace.Tree();
            Tree t1 = new Tree();
            t1.Add(100);
            t1.Add(200);
            t1.Add(300);

            //System.Collections.Generic.List<int> l = new List<int>();
            //List<int> l1 = new List<int>();
            //l1.Add(10);
            //l1.Add(20);
            //l1.Add(30);
            //l1.Add(40);
            //l1.Add(50);
            Gen.List<int> l2 = new Gen.List<int>();
            l2.Add(10);
            l2.Add(20);
            l2.Add(30);
            l2.Add(40);
            l2.Add(50);



        }
    }
}
