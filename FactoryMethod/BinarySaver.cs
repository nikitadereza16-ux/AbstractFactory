using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace FactoryMethod
{
    public class BinarySaver : Saver
    {
        public override void Save(string path, string text)
        {
            using var stream = new FileStream(path, FileMode.Create);
            using var writer = new BinaryWriter(stream);
            writer.Write(text);
        }
    }
}
