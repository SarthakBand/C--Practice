using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SpellCheckFactory spellCheckFactory = new SpellCheckFactory();
            Console.WriteLine(" 1: English, 2: French, 3: Spanish");

            int choice = Convert.ToInt32(Console.ReadLine());

            ISpellChecker checker = spellCheckFactory.GetSpellChecker(choice);

            Editor editor = new Editor(checker);
            editor.DoSpellCheck("Hello");
        }
    }

    public class Editor
    {
        ISpellChecker spellChecker = null;
        public Editor(ISpellChecker checker)
        {
            if(checker == null)
            {
                spellChecker = new EnglishSpellChecker();
            }
            else
            {
                spellChecker = checker;
            }
        }

        //public ISpellChecker spellChecker { get; set; }
        public void DoSpellCheck(string word)
        {
            spellChecker.SpellCheck(word);
        }
    }

    public interface ISpellChecker
    {
        void SpellCheck(string word);
    }

    public class EnglishSpellChecker : ISpellChecker
    {
        public void SpellCheck(string word)
        {
            //logic to check word for english language 
            //this logic .. may be split in multiple function
            Console.WriteLine("English language check done for word " + word);
        }
    }

    public class FrenchSpellChecker : ISpellChecker
    {
        public void SpellCheck(string word)
        {
            //logic to check word for french language 
            //this logic .. may be split in multiple function
            Console.WriteLine("French language check done for word " + word);
        }
    }

    public class SpanishSpellChecker : ISpellChecker
    {
        public void SpellCheck(string word)
        {
            //logic to check word for spanish language 
            //this logic .. may be split in multiple function
            Console.WriteLine("Spanish language check done for word " + word);
        }
    }


    // Inversion of Control (IoC) container
    public class SpellCheckFactory
    {
        public ISpellChecker GetSpellChecker(int num)
        {
            switch (num)
            {
                case 1:
                    return new EnglishSpellChecker();
                case 2:
                    return new FrenchSpellChecker();
                case 3:
                    return new SpanishSpellChecker();
                default:
                    throw new ArgumentException("Invalid language specified");
            }
        }
    }
}
