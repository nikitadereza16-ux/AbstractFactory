using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HtmlAgilityPack;
using Xunit;
using FactoryMethod;

namespace Unit_Test
{
    public class HtmlSaverTests
    {
        private const string OneParagraph = "Єдиний абзац тексту";
        private const string ManyParagraphs = "Перший абзац\nДругий абзац\r\nТретій абзац";
        private const string EmptyDocument = "";

        [Fact]
        public void BuildHtml_OneParagraph()
        {
            var saver = new HtmlSaver();
            var htmlDoc = new HtmlAgilityPack.HtmlDocument();

            string html = saver.BuildHtml(OneParagraph);
            htmlDoc.LoadHtml(html);

            Assert.False(htmlDoc.ParseErrors.Any());
            var paragraphs = htmlDoc.DocumentNode.SelectNodes("//body/p");
            Assert.NotNull(paragraphs);
            Assert.Single(paragraphs);
            Assert.Equal(OneParagraph, paragraphs[0].InnerText.Trim());
        }

        [Fact]
        public void BuildHtml_ManyParagraphs()
        {
            var saver = new HtmlSaver();
            var htmlDoc = new HtmlAgilityPack.HtmlDocument();

            string html = saver.BuildHtml(ManyParagraphs);
            htmlDoc.LoadHtml(html);

            Assert.False(htmlDoc.ParseErrors.Any());
            var paragraphs = htmlDoc.DocumentNode.SelectNodes("//body/p");
            Assert.NotNull(paragraphs);
            Assert.Equal(3, paragraphs.Count);
            Assert.Equal("Перший абзац", paragraphs[0].InnerText.Trim());
            Assert.Equal("Другий абзац", paragraphs[1].InnerText.Trim());
            Assert.Equal("Третій абзац", paragraphs[2].InnerText.Trim());
        }

        [Fact]
        public void BuildHtml_EmptyDocument()
        {
            var saver = new HtmlSaver();
            var htmlDoc = new HtmlAgilityPack.HtmlDocument();

            string html = saver.BuildHtml(EmptyDocument);
            htmlDoc.LoadHtml(html);

            Assert.False(htmlDoc.ParseErrors.Any());
            Assert.NotNull(htmlDoc.DocumentNode.SelectSingleNode("//body"));
            Assert.Null(htmlDoc.DocumentNode.SelectNodes("//body/p"));
        }

        [Fact]
        public void BuildHtml_AnyText()
        {
            var saver = new HtmlSaver();
            var htmlDoc = new HtmlAgilityPack.HtmlDocument();

            string html = saver.BuildHtml(OneParagraph);
            htmlDoc.LoadHtml(html);

            Assert.StartsWith("<!DOCTYPE html>", html);
            Assert.False(htmlDoc.ParseErrors.Any());
            Assert.NotNull(htmlDoc.DocumentNode.SelectSingleNode("/html/head/meta[@charset='UTF-8']"));
            Assert.Equal("HTML Document", htmlDoc.DocumentNode.SelectSingleNode("/html/head/title").InnerText);
        }
    }
}
