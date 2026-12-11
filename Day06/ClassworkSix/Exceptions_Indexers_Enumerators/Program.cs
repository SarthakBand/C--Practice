using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Exceptions_Indexers_Enumerators
{
    #region Stack Class - Expression Bodied Methods / Properties + Indexers + Enumerator
    // User Defined Stack Implementation + Expression-Bodied methods /  properties + Indexers
    public class Stackk
    {
        private int[] _stk;
        private int _top = -1;
        public Stackk(int capacity) => _stk = new int[capacity];
        public int Capacity => _stk.Length;
        public int Count => _top + 1;
        public void Push(int value) => _stk[++_top] = value;
        public int Pop() => _stk[_top--];
        public int Peek() => _stk[_top];
        public int this[int index]
        {
            get
            {
                if (index < 0 || index > _top)
                    throw new InvalidIndexException(index);
                return _stk[index];
            }
            set
            {
                if (index < 0 || index > _top)
                    throw new InvalidIndexException(index);
                _stk[index] = value;
            }
        }

        public IEnumerator GetEnumerator()
        {
            for (int i = 0; i <= _top; i++)
            {
                yield return _stk[i];
            }
        }
    }
    #endregion

    #region User Defined Exceptions
    public class InvalidIndexException : ApplicationException
    {
        private int _index;
        public InvalidIndexException(int index) : base($" Invalid Index : {index}")
        {
            this._index = index;
        }
        public int Index => _index;
    }
    #endregion

    internal class Program
    {
        static void Main1(string[] args)
        {
            Stackk stk = new Stackk(5);
            stk.Push(1);
            stk.Push(2);
            stk.Push(3);
            stk.Push(4);
            stk.Push(5);

            Console.WriteLine($" Popped Element : {stk.Pop()}");
            int index = 2;
            stk[index] = 10; // call indexer setter method
            // stk.set _index(index, value=10);

            Console.WriteLine($" Stack Element at Index {index} =  {stk[index]}"); // Call indexer getter method
            // stk.get_this(index);

            // Display all elements in stack 
            //for(int i=0; i< stk.Count; i++)
            //    Console.WriteLine($" Stack Element at Index {i} =  {stk[i]}");

            foreach (var ele in stk)
            {
                Console.WriteLine("Stack Element : " + ele);
            }

            try
            {
                // Open Any Resource
                int num = stk[6];
                Console.WriteLine($" Stack Element =  {num}");
            }
            catch (InvalidIndexException ex)
            {
                //Console.WriteLine(ex.ToString());
                Console.WriteLine($" ERROR : {ex.Message}");
                Console.WriteLine($" INVALID INDEX  : {ex.Index}"); // Our Custom Property
                Console.WriteLine($"STACK TRACE : {ex.StackTrace}");
            }
            catch (Exception ee)
            {
                //ee.InnerException.ToString(); // To access Chained Exception
                Console.WriteLine($" GENERIC CATCH BLOCK : {ee.Message}");
            }
            finally
            {
                Console.WriteLine("Finally Block : Close Any Open Resource");
                // Close all the Opened Resources
            }


        }

        class LogiClass
        {
            //public IEnumerator GetEnumerator()
            //{
            //    yield return 11;
            //    yield return 22;
            //    yield return 33;
            //    yield return 44;
            //    yield return 55;
            //}


            public IEnumerator GetEnumerator()
            {
                int a = 0, b = 1, c;
                for (int i = 1; i <= 10; i++)
                {
                    yield return a;
                    c = a + b;
                    a = b;
                    b = c;
                }
            }
        }

        static void Main(string[] args)
        {
            LogiClass logi = new();
            foreach (var ele in logi)
                Console.WriteLine("Logical Class Element : " + ele);
        }
    }
}
