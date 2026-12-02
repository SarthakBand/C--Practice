global using Treespace;

/*
 Namespaces are logical containers (for types - classes, interfaces, ...)
    -Better Code Organization
    -Namespace are hierarchical (nested)
        - System
            |- System.Data
                  |- System.Data.SqlClient
                  |- System.Data.Oledb
    -Avoid name conflicts 
        -Can keep two classes with same name in different namespaces
        -e.g Node class in ListSpace and Treespace
    -To access Namespace members, we can use fully qualified name or use 'using' directive
        -NamespaceName.ClassName
    - "using" will directly import the namespace,
        so that members can be accessed directly.

+ For each project, by default one namespace is created by Visual Studio.
    - Namespace can be split in the same file or across multiple files.
    - Namespace can also split across assemblies (DLLs)
 */

/* 
 * "global using" statement
    - Must be on the top -- like all other "using" statements
    - The namespace need not to be imported in each file of the project.
    - It is globally imported in C# projects.
 */

namespace ListSpace
{
    class Node
    {

    }
}

namespace ListSpace
{
    class List
    {
        public void Add(int data)
        {
            Console.WriteLine($" List.Add({data})");
        }
    }
}

namespace Treespace
{
    class Node
    {

    }

    class Tree
    {
        public void Add(int data)
        {
            Console.WriteLine($" Tree.Add({data})");
        }
    }
}
namespace Namespace
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ListSpace.Node n1 = new ListSpace.Node();
            ListSpace.List l1 = new ListSpace.List();
            l1.Add(10);
            l1.Add(20);
            l1.Add(30);

            //TreeSpace.Tree t1 = new TreeSpace.Tree();
            Tree t = new Tree();
            t.Add(100);
            t.Add(200);
            t.Add(300);

        }
    }
}