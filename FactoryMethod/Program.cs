using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

using FactoryMethod;
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

Console.Write("Введіть шлях до файлу для відкриття: ");
string inputPath = "";
string readOpen = Console.ReadLine();
if (readOpen != null)
{
    inputPath = readOpen.Trim('"');
}

if (string.IsNullOrWhiteSpace(inputPath))
{
    Console.WriteLine("Шлях не вказано.");
    return;
}

try
{
    IFileFactory factory = FactorySelector.GetFactory(inputPath);
    Loader loader = factory.CreateLoader();
    string text = loader.Load(inputPath);

    Console.WriteLine();
    Console.WriteLine("Вміст файлу після відкриття:");
    Console.WriteLine(text);

    Console.WriteLine();
    Console.Write("Введіть шлях для збереження (наприклад, out.txt, out.html, out.bin): ");
    string outputPath = "";
    string readSave = Console.ReadLine();
    if (readSave != null)
    {
        outputPath = readSave.Trim('"');
    }

    if (!string.IsNullOrWhiteSpace(outputPath))
    {
        IFileFactory saveFactory = FactorySelector.GetFactory(outputPath);
        Saver saver = saveFactory.CreateSaver();
        saver.Save(outputPath, text);
        Console.WriteLine("Файл успішно збережено.");
    }
}
catch (Exception ex)
{
    Console.WriteLine("Помилка: " + ex.Message);
}
