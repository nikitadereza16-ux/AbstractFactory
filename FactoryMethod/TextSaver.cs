using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace FactoryMethod
{
    public class TextSaver : Saver
    {
        public override void Save(string path, string text) => File.WriteAllText(path, text, Encoding.UTF8);
    }
}
