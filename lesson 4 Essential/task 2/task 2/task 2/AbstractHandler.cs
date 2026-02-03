using System;

namespace Task_2
{
    abstract class AbstractHandler
    {
        protected string fileName;

        public AbstractHandler(string fileName)
        {
            this.fileName = fileName;
        }

        public void Open()
        {
            Console.WriteLine(fileName + " opened");
        }

        public void Create()
        {
            Console.WriteLine(fileName + " created");
        }

        public void Chenge()
        {
            Console.WriteLine(fileName + " edited");
        }

        public abstract void Save();
    }

    class XMLHandler : AbstractHandler
    {
        public XMLHandler(string fileName) : base(fileName) { }

        public override void Save()
        {
            Console.WriteLine(fileName + " saved in XML format");
        }
    }

    class TXTHandler : AbstractHandler
    {
        public TXTHandler(string fileName) : base(fileName) { }

        public override void Save()
        {
            Console.WriteLine(fileName + " saved in TXT format");
        }
    }

    class DOCHandler : AbstractHandler
    {
        public DOCHandler(string fileName) : base(fileName) { }

        public override void Save()
        {
            Console.WriteLine(fileName + " saved in DOC format");
        }
    }
}