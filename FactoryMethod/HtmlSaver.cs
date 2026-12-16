using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Net;

namespace FactoryMethod
{
    public class HtmlSaver : Saver
    {
        public override void Save(string path, string text)
            => File.WriteAllText(path, BuildHtml(text), Encoding.UTF8);

        public string BuildHtml(string text)
        {
            var paragraphs = (text ?? string.Empty)
                .Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None)
                .Select(p => p.Trim())
                .Where(p => p.Length > 0);

            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang=\"ru\">");
            sb.AppendLine("   <head>");
            sb.AppendLine("      <meta charset=\"UTF-8\">");
            sb.AppendLine("      <title>HTML Document</title>");
            sb.AppendLine("   </head>");
            sb.AppendLine("   <body>");
            foreach (var p in paragraphs)
            {
                sb.AppendLine("      <p>");
                sb.AppendLine("         " + WebUtility.HtmlEncode(p));
                sb.AppendLine("      </p>");
            }
            sb.AppendLine("   </body>");
            sb.AppendLine("</html>");
            return sb.ToString();
        }
    }
}
