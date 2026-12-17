using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Програм_інженер_5
{
    public partial class Form1 : Form
    {
        private NewsLoader newsLoader = new NewsLoader();
        private Subject subject = new Subject();
        private string filePath = "autosave.txt";

        public Form1()
        {
            InitializeComponent();

            subject.Attach(new MessageObserver());
            subject.Attach(new SaveObserver());
            textBox2.KeyPress += textBox2_KeyPress;
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                string before = textBox2.Text.Substring(0, textBox2.SelectionStart);
                string[] lines = before.Split('\n');
                string lastLine = lines[lines.Length - 1].Trim();

                if (lastLine != "")
                {
                    subject.Notify(textBox2.Text, filePath);
                }
            }
        }

        private async void buttonLoadNews_Click(object sender, EventArgs e)
        {
            int limit = (int)numericUpDownNews.Value;

            try
            {
                List<NewsItem> news = await newsLoader.LoadAsync(limit);

                textBox1.Text = "Новини ЗНУ (" + news.Count + ")";
                textBox2.Text = FormatNews(news);
                textBox3.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Сталася помилка: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string FormatNews(List<NewsItem> news)
        {
            string result = "";

            int i = 0;
            while (i < news.Count)
            {
                NewsItem item = news[i];

                result = result + (i + 1) + ". " + item.Title + "\r\n";

                if (item.Annotation != "")
                {
                    result = result + item.Annotation + "\r\n";
                }

                result = result + "\r\n";
                i = i + 1;
            }

            return result;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            string fullPathname = openFileDialog1.FileName;
            FileInfo src = new FileInfo(fullPathname);

            textBox1.Text = src.Name;
            textBox2.Text = "";
            textBox3.Text = "";

            string result = "";

            TextReader reader = new StreamReader(fullPathname, Encoding.UTF8);

            string line = reader.ReadLine();
            while (line != null)
            {
                result = result + line + "\r\n";
                line = reader.ReadLine();
            }

            reader.Close();

            textBox2.Text = result;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string text = textBox2.Text;

            if (text == "")
            {
                MessageBox.Show("Спочатку відкрийте текстовий файл.");
                return;
            }

            int charCount = text.Length;
            int wordCount = CountWords(text);
            int paragraphCount = CountParagraphs(text);

            int vowels = 0;
            int consonants = 0;
            CountVowelsAndConsonants(text, out vowels, out consonants);

            string result = "";
            result = result + "Кількість символів: " + charCount + "\r\n";
            result = result + "Кількість слів: " + wordCount + "\r\n";
            result = result + "Кількість абзаців: " + paragraphCount + "\r\n";
            result = result + "Голосні (латиниця): " + vowels + "\r\n";
            result = result + "Приголосні (латиниця): " + consonants + "\r\n";

            textBox3.Text = result;
        }

        private int CountWords(string text)
        {
            char[] separators = new char[] { ' ', '\t', '\r', '\n' };
            string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);
            return words.Length;
        }

        private int CountParagraphs(string text)
        {
            string[] lines = text.Split('\n');

            int count = 0;
            bool insideParagraph = false;

            int i = 0;
            while (i < lines.Length)
            {
                string line = lines[i].Trim();

                if (line.Length > 0)
                {
                    if (insideParagraph == false)
                    {
                        count = count + 1;
                        insideParagraph = true;
                    }
                }
                else
                {
                    insideParagraph = false;
                }

                i = i + 1;
            }

            return count;
        }

        private void CountVowelsAndConsonants(string text, out int vowels, out int consonants)
        {
            string vowelLetters = "aeiouAEIOU";
            vowels = 0;
            consonants = 0;

            int i = 0;
            while (i < text.Length)
            {
                char ch = text[i];
                bool isLatinLetter = (ch >= 'a' && ch <= 'z') || (ch >= 'A' && ch <= 'Z');

                if (isLatinLetter)
                {
                    if (vowelLetters.IndexOf(ch) >= 0)
                    {
                        vowels = vowels + 1;
                    }
                    else
                    {
                        consonants = consonants + 1;
                    }
                }

                i = i + 1;
            }
        }

        // 2.1
        private void nameSurnameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                MessageBox.Show("Спочатку відкрийте текстовий файл.");
                return;
            }

            string pattern = "[A-ZА-ЯЁІЇЄҐ][a-zа-яёіїєґ]+ [A-ZА-ЯЁІЇЄҐ][a-zа-яёіїєґ]+";

            Match match = Regex.Match(textBox2.Text, pattern);

            if (match.Success)
            {
                MessageBox.Show("Знайдено: " + match.Value, "Ім'я та прізвище");
            }
            else
            {
                MessageBox.Show("Ім'я та прізвище не знайдено.", "Ім'я та прізвище");
            }
        }

        // 2.3
        private void keywordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                MessageBox.Show("Спочатку відкрийте текстовий файл.");
                return;
            }

            string pattern = "\\b(class|public|private|protected|internal|static|void|int|" +
                              "string|bool|double|float|char|if|else|for|foreach|while|do|" +
                              "switch|case|break|continue|return|namespace|using|new|null|" +
                              "true|false|try|catch|finally|throw|this|base|interface|struct|" +
                              "enum|const|readonly|override|virtual|abstract|sealed|out|ref|" +
                              "params|is|as|var)\\b";

            Match match = Regex.Match(textBox2.Text, pattern);

            if (match.Success)
            {
                MessageBox.Show("Знайдено ключове слово: " + match.Value, "Ключові слова C#");
            }
            else
            {
                MessageBox.Show("Ключових слів C# не знайдено.", "Ключові слова C#");
            }
        }

        // 2.6
        private void intConstToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                MessageBox.Show("Спочатку відкрийте текстовий файл.");
                return;
            }

            string pattern = "[\"'](-?[0-9]+)[\"']";

            Match match = Regex.Match(textBox2.Text, pattern);

            if (match.Success)
            {
                MessageBox.Show("Знайдено цілу константу: " + match.Value, "Цілі константи в лапках");
            }
            else
            {
                MessageBox.Show("Цілих констант у лапках не знайдено.", "Цілі константи в лапках");
            }
        }

        // 3.10
        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                MessageBox.Show("Немає тексту для обробки.");
                return;
            }

            string text = textBox2.Text;

            text = Regex.Replace(text, "\t", " ");
            text = Regex.Replace(text, " {2,}", " ");
            text = Regex.Replace(text, "^[ \t]*\r?\n", "", RegexOptions.Multiline);
            text = Regex.Replace(text, "^[ ]+|[ ]+$", "", RegexOptions.Multiline);

            textBox2.Text = text;

            MessageBox.Show("Зайві пробіли, табуляції та порожні рядки видалено.");
        }

        // 3.6
        private void buttonReplace_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                MessageBox.Show("Спочатку відкрийте текстовий файл.");
                return;
            }

            string oldText = textBoxFind.Text;

            if (oldText == "")
            {
                MessageBox.Show("Введіть текст, який потрібно знайти, у поле \"Знайти\".");
                return;
            }

            string newText = textBoxReplace.Text;
            string pattern = Regex.Escape(oldText);

            textBox2.Text = Regex.Replace(textBox2.Text, pattern, newText);

            MessageBox.Show("Заміну виконано.");
        }

        // 3.3
        private void longestWordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                MessageBox.Show("Спочатку відкрийте текстовий файл.");
                return;
            }

            MatchCollection words = Regex.Matches(textBox2.Text, "[A-Za-zА-Яа-яЁёІіЇїЄєҐґ]+");

            string[] wordArray = new string[words.Count];
            int i = 0;
            while (i < words.Count)
            {
                wordArray[i] = words[i].Value;
                i = i + 1;
            }

            int n = wordArray.Length;
            int a = 0;
            while (a < n - 1)
            {
                int b = 0;
                while (b < n - a - 1)
                {
                    if (wordArray[b].Length < wordArray[b + 1].Length)
                    {
                        string temp = wordArray[b];
                        wordArray[b] = wordArray[b + 1];
                        wordArray[b + 1] = temp;
                    }
                    b = b + 1;
                }
                a = a + 1;
            }

            string result = "10 найдовших слів:\r\n";
            int count = 10;
            if (wordArray.Length < 10)
            {
                count = wordArray.Length;
            }

            int k = 0;
            while (k < count)
            {
                result = result + (k + 1) + ". " + wordArray[k] + " (" + wordArray[k].Length + " літер)\r\n";
                k = k + 1;
            }

            textBox3.Text = result;
        }
    }
 
    public class NewsItem
    {
        public string Title = "";
        public string Annotation = "";
        public string Url = "";
    }

    public class NewsLoader
    {
        private const string BaseUrl = "https://www.znu.edu.ua/cms/index.php?action=news/view&start={0}&site_id=27&lang=ukr";

        private const int PageSize = 10;

        private static readonly HttpClient client = CreateClient();

        private static HttpClient CreateClient()
        {
            HttpClient c = new HttpClient();
            c.Timeout = TimeSpan.FromSeconds(30);
            c.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (compatible; LabNewsReader/1.0)");
            return c;
        }

        public async Task<List<NewsItem>> LoadAsync(int limit)
        {
            List<NewsItem> result = new List<NewsItem>();

            int start = 0;
            bool morePages = true;

            while (result.Count < limit && morePages)
            {
                string url = string.Format(BaseUrl, start);

                string html = await client.GetStringAsync(url);

                List<NewsItem> page = ParsePage(html);

                int added = 0;
                int i = 0;
                while (i < page.Count && result.Count < limit)
                {
                    if (ContainsUrl(result, page[i].Url) == false)
                    {
                        result.Add(page[i]);
                        added = added + 1;
                    }
                    i = i + 1;
                }

                if (added == 0)
                {
                    morePages = false;
                }

                start = start + PageSize;
            }

            return result;
        }

        private bool ContainsUrl(List<NewsItem> list, string url)
        {
            int i = 0;
            while (i < list.Count)
            {
                if (list[i].Url == url)
                {
                    return true;
                }
                i = i + 1;
            }
            return false;
        }

        private List<NewsItem> ParsePage(string html)
        {
            List<NewsItem> items = new List<NewsItem>();

            string titlePattern = "<a[^>]+href=\"([^\"]*view_details[^\"]*)\"[^>]*>\\s*([^<]+?)\\s*</a>";

            MatchCollection found = Regex.Matches(html, titlePattern,
                RegexOptions.IgnoreCase | RegexOptions.Singleline);

            List<Match> titles = new List<Match>();
            List<string> seenUrls = new List<string>();

            int k = 0;
            while (k < found.Count)
            {
                string href = WebUtility.HtmlDecode(found[k].Groups[1].Value);
                if (seenUrls.Contains(href) == false)
                {
                    seenUrls.Add(href);
                    titles.Add(found[k]);
                }
                k = k + 1;
            }

            int n = 0;
            while (n < titles.Count)
            {
                Match current = titles[n];

                int blockStart = current.Index + current.Length;
                int blockEnd = html.Length;
                if (n + 1 < titles.Count)
                {
                    blockEnd = titles[n + 1].Index;
                }
                string block = html.Substring(blockStart, blockEnd - blockStart);

                NewsItem item = new NewsItem();
                item.Url = WebUtility.HtmlDecode(current.Groups[1].Value);
                item.Title = CleanHtml(current.Groups[2].Value);
                item.Annotation = FindAnnotation(block);

                items.Add(item);
                n = n + 1;
            }

            return items;
        }

        private string FindAnnotation(string block)
        {
            Match p = Regex.Match(block, "<p[^>]*>(.*?)</p>",
                RegexOptions.IgnoreCase | RegexOptions.Singleline);

            if (p.Success)
            {
                return CleanHtml(p.Groups[1].Value);
            }

            int cut = block.IndexOf("<a ", StringComparison.OrdinalIgnoreCase);
            if (cut > 0)
            {
                return CleanHtml(block.Substring(0, cut));
            }

            return "";
        }
        private string CleanHtml(string html)
        {
            string text = Regex.Replace(html, "<[^>]+>", "");
            text = WebUtility.HtmlDecode(text);
            text = Regex.Replace(text, "\\s+", " ");
            return text.Trim();
        }
    }
}
