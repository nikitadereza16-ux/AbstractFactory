using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace FactoryMethod
{
    public static class FactorySelector
    {
        public static IFileFactory GetFactory(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            return ext switch
            {
                ".txt" => new TXTFactory(),
                ".html" => new HTMLFactory(),
                ".bin" => new BINFactory(),
                _ => throw new NotSupportedException("Формат не підтримується")
            };
        }
    }
}
