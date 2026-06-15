using ExcelReader.ExcelDocument;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace ExcelReader_tests.Tests
{
    [TestClass]
    public class TExcelDocument
    {
        [TestMethod]
        public void ToSQLScript_EscapesSingleQuotesInValues()
        {
            var document = new ExcelDocument(new List<string> { "Name" });
            document.Add(new ExcelObject(document.Headers, new List<string> { "O'Reilly" }));

            List<string> scripts = document.ToSQLScript(new List<string> { "Name" }, "Books");

            StringAssert.Contains(scripts[0], "'O''Reilly'");
        }

        [TestMethod]
        public void ToSQLScript_OverloadPassesStartRowIndexAndLimit()
        {
            var document = new ExcelDocument("Books.csv");
            document.Add("Name");
            document.Add(new ExcelObject(0, document.Headers, new List<string> { "First" }));
            document.Add(new ExcelObject(1, document.Headers, new List<string> { "Second" }));

            List<string> scripts = document.ToSQLScript(new List<string> { "Name" }, startRowIndex: 1, limit: 1);

            Assert.AreEqual(1, scripts.Count);
            Assert.IsFalse(scripts[0].Contains("First"));
            StringAssert.Contains(scripts[0], "Second");
        }

        [TestMethod]
        public void Sort_ByFieldHandlesMissingValues()
        {
            var document = new ExcelDocument(new List<string> { "Name" });
            document.Add(new ExcelObject(1, document.Headers, new List<string> { "B" }));
            document.Rows.Add(new ExcelObject(0));

            document.Sort("Name");

            Assert.AreEqual(0, document.Rows[0].Id);
            Assert.AreEqual(1, document.Rows[1].Id);
        }
    }
}
