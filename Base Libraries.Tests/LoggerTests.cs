using Logger;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace BaseLibraries.Tests
{
    [TestClass]
    public class LoggerTests
    {
        [TestMethod]
        public void Add_Message_SetsChangedFlagAndCreatesTableRow()
        {
            var log = new Log();

            log.Add("Created item", MessageType.Warning);

            Assert.AreEqual(1, log.MessagesCount);
            Assert.IsTrue(log.IsChanged);
            Assert.AreEqual("Created item", log.Table.Rows[0]["Текст"]);
            Assert.AreEqual(MessageType.Warning, log.Messages[0].Type);
        }

        [TestMethod]
        public void AcceptChanges_ResetsChangedFlag()
        {
            var log = new Log();
            log.Add(new List<string> { "first", "second" });

            log.AcceptChanges();

            Assert.AreEqual(2, log.MessagesCount);
            Assert.IsFalse(log.IsChanged);
        }

        [TestMethod]
        public void Clear_RemovesMessagesAndSetsChangedFlag()
        {
            var log = new Log();
            log.Add("message");
            log.AcceptChanges();

            log.Clear();

            Assert.AreEqual(0, log.MessagesCount);
            Assert.IsTrue(log.IsChanged);
        }
    }
}
