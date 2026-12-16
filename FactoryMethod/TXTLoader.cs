using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace FactoryMethod
{
    public class TXTLoader : Loader
    {
        public override string Load(string path) => File.ReadAllText(path, Encoding.UTF8);
    }
}
