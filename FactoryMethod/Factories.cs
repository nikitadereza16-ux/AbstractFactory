using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod
{
    public class TXTFactory : IFileFactory
    {
        public Loader CreateLoader() => new TXTLoader();
        public Saver CreateSaver() => new TextSaver();
    }
    public class BINFactory : IFileFactory
    {
        public Loader CreateLoader() => new BINLoader();
        public Saver CreateSaver() => new BinarySaver();
    }
    public class HTMLFactory : IFileFactory
    {
        public Loader CreateLoader() => new HTMLLoader();
        public Saver CreateSaver() => new HtmlSaver();
    }
}
