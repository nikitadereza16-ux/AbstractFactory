using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;

namespace FactoryMethod
{
    public class HTMLLoader : Loader
    {
        public override string Load(string path)
        {
            string text = File.ReadAllText(path, Encoding.UTF8)
            .Replace("</p>", "\n", System.StringComparison.OrdinalIgnoreCase)
            .Replace("<br>", "\n", System.StringComparison.OrdinalIgnoreCase)
            .Replace("<br/>", "\n", System.StringComparison.OrdinalIgnoreCase)
            .Replace("<br />", "\n", System.StringComparison.OrdinalIgnoreCase);

            var sb = new StringBuilder();
            bool insideTag = false;

            foreach (char ch in text)
            {
                if (ch == '<') { 
                    insideTag = true; continue;
                }
                if (ch == '>') { 
                    insideTag = false; continue;
                }
                if (!insideTag) sb.Append(ch);
            }

            return sb.ToString().Trim();
        }
    }
}
