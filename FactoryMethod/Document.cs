using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod
{
    public abstract class Document
    {
        public string Text { get; set; }

        protected Document(string text) => Text = text;

        public abstract Saver CreateSaver();

        public void Save(string path)
        {
            Saver saver = CreateSaver();
            saver.Save(path, Text);
        }
    }

    public class TextDocument : Document
    {
        public TextDocument(string text) : base(text) { }
        public override Saver CreateSaver() => new TextSaver();
    }

    public class HtmlFileDocument : Document
    {
        public HtmlFileDocument(string text) : base(text) { }
        public override Saver CreateSaver() => new HtmlSaver();
    }

    public class BinaryDocument : Document
    {
        public BinaryDocument(string text) : base(text) { }
        public override Saver CreateSaver() => new BinarySaver();
    }
}
