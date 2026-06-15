using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using TextAnalyzer;

namespace BaseLibraries.Tests
{
    [TestClass]
    public class TextAnalyzerTests
    {
        [TestMethod]
        public void GetWordsList_DefaultDelimiters_CountsWordsIgnoringCase()
        {
            var analyzer = new Analyzer();

            Dictionary<string, AnalyzerItem> result = analyzer.GetWordsList("Code, code. Test!");

            Assert.AreEqual(2, result["code"].Occurrences);
            Assert.AreEqual(1, result["test"].Occurrences);
        }

        [TestMethod]
        public void GetWordsList_WordForms_NormalizesDeclinationsIgnoringCase()
        {
            var analyzer = new Analyzer();
            var wordForms = new Dictionary<string, List<string>>
            {
                { "cat", new List<string> { "cats", "cat's" } }
            };

            Dictionary<string, AnalyzerItem> result = analyzer.GetWordsList(
                "Cat cats CAT'S",
                new List<string> { " " },
                wordForms);

            Assert.AreEqual(3, result["cat"].Occurrences);
        }

        [TestMethod]
        public void ToTable_IncludesKeyWhenRequested()
        {
            var analyzer = new Analyzer();
            Dictionary<string, AnalyzerItem> words = analyzer.GetWordsList("one two two");

            System.Data.DataTable table = analyzer.ToTable(words, isShowKey: true);

            Assert.AreEqual("Ключ", table.Columns[0].ColumnName);
            Assert.AreEqual(2, table.Rows.Count);
        }

        [TestMethod]
        public void GetWordsList_IgnoresEmptyWordFormEntries()
        {
            var analyzer = new Analyzer();
            var wordForms = new Dictionary<string, List<string>>
            {
                { "", new List<string> { "ignored" } },
                { "base", null }
            };

            Dictionary<string, AnalyzerItem> result = analyzer.GetWordsList(
                "base ignored",
                new List<string> { " " },
                wordForms);

            Assert.IsFalse(result.ContainsKey(string.Empty));
            Assert.AreEqual(1, result["base"].Occurrences);
            Assert.AreEqual(1, result["ignored"].Occurrences);
        }
    }
}
