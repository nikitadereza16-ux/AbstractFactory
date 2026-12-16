using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

using FactoryMethod;

string text = "Перший абзац\nДругий абзац\nТретій абзац";

Document[] documents =
{
    new TextDocument(text),
    new HtmlFileDocument(text),
    new BinaryDocument(text)
};

string[] files = { "result.txt", "result.html", "result.bin" };

for (int i = 0; i < documents.Length; i++)
{
    documents[i].Save(files[i]);
    Console.WriteLine($"Збережено: {Path.GetFullPath(files[i])}");
}
