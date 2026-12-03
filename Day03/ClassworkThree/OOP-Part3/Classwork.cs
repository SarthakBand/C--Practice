using System;
using System.Collections.Generic;
using System.Text;

// interface ISpellChecker
//      bool CheckSpelling(word);
// class EnglishSpellChecker
// class FrenchSpellChecker
// class SpanishSpellChecker
// class Editor
//      - _spellChecker
//      - Open()
//      - Validate()
//      - Save()

namespace OOP_Part03
{
    interface ISpellChecker
    {
        //int data = 10; // NOT ALLOWED 

        // public abstract 
        bool CheckSpelling(string word);
    }

    class EnglishSpellChecker : ISpellChecker
    {
        String str = "code";
        public bool CheckSpelling(string word)
        {
            if (str == word)
            {
                Console.WriteLine($" English Spell Check : {word}");
                return true;
            }
            else
                return false;
        }
    }

    class SpanishSpellChecker : ISpellChecker
    {
        String str = "code";
        public bool CheckSpelling(string word)
        {
            if (str == word)
            {
                Console.WriteLine($" Spanish Spell Check : {word}");
                return true;
            }
            else
                return false;
        }
    }

    class FrenchSpellChecker : ISpellChecker
    {
        String str = "code";
        public bool CheckSpelling(string word)
        {
            if (str == word)
            {
                Console.WriteLine($" French Spell Check : {word}");
                return true;
            }
            else
                return false;
        }
    }

    class Editor
    {
        private ISpellChecker _spellCheck;
        public Editor(ISpellChecker spellCheck)
        {
            this._spellCheck = spellCheck;
        }
        public void Open()
        {
            Console.WriteLine("Document Open ");
        }

        public void Validate()
        {
            Console.WriteLine(" Document Validated");
            if(_spellCheck != null)
            {
                _spellCheck.CheckSpelling("code");
            }
        }

        public void Save()
        {
            Console.WriteLine(" Document Saved ! ");
        }
    }
    internal class Classwork
    {
        static void Main(string[] args)
        {
            Editor Eeditor = new Editor(new EnglishSpellChecker());
            Eeditor.Open();
            Eeditor.Validate();
            Eeditor.Save();

            Editor Seditor = new Editor (new SpanishSpellChecker());
            Seditor.Open();
            Seditor.Validate();
            Seditor.Save();

            Editor Feditor = new Editor(new FrenchSpellChecker());
            Feditor.Open();
            Feditor.Validate();
            Feditor.Save();

        }
    }
}
