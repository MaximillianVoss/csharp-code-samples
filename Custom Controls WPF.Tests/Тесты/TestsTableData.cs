using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace CustomControlsWPF.Tests
{
    [TestClass]
    public class TestsTableData
    {
        [TestMethod]
        public void AddDisplayColumn_AddsCorrectColumn_WhenColumnExists()
        {
            // Arrange
            var columnNames = new List<string> { "Column1", "Column2", "Column3" };
            var tableData = new TableData("TestTitle", "Test Display Title", typeof(object), columnNames);

            // Act
            tableData.AddDisplayColumn("Column2");

            // Assert
            CollectionAssert.Contains(tableData.DisplayColumnNames, "Column2");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddDisplayColumn_ThrowsException_WhenColumnDoesNotExist()
        {
            // Arrange
            var columnNames = new List<string> { "Column1", "Column2" };
            var tableData = new TableData("TestTitle", "Test Display Title", typeof(object), columnNames);

            // Act
            tableData.AddDisplayColumn("NonExistentColumn");

            // Assert is handled by the ExpectedException
        }

        [TestMethod]
        public void RemoveDisplayColumn_RemovesColumnCorrectly_WhenColumnExists()
        {
            // Arrange
            var columnNames = new List<string> { "Column1", "Column2", "Column3" };
            var tableData = new TableData("TestTitle", "Test Display Title", typeof(object), columnNames);
            tableData.AddDisplayColumn("Column2");

            // Act
            tableData.RemoveDisplayColumn("Column2");

            // Assert
            CollectionAssert.DoesNotContain(tableData.DisplayColumnNames, "Column2");
        }

        [TestMethod]
        public void Constructor_UsesEmptyItemsCollection_WhenItemsAreNull()
        {
            var tableData = new TableData("TestTitle", "Test Display Title", typeof(object), new List<string> { "Column1" });

            Assert.IsNotNull(tableData.ItemsAll);
            Assert.AreEqual(0, tableData.GetRowsCount());
        }

        [TestMethod]
        public void GetPage_Throws_WhenPageSizeIsInvalid()
        {
            var tableData = new TableData("TestTitle", "Test Display Title", typeof(object), new List<string> { "Column1" });

            Assert.ThrowsException<ArgumentOutOfRangeException>(() => tableData.GetPage(1, 0).Cast<object>().ToList());
        }

        [TestMethod]
        public void ResetFilter_RestoresOriginalItems()
        {
            var items = new ObservableCollection<object> { 1, 2, 3, 4 };
            var tableData = new TableData("TestTitle", "Test Display Title", typeof(object), new List<string> { "Column1" }, items);

            tableData.ApplyFilter(item => (int)item > 2);
            Assert.AreEqual(2, tableData.ItemsAll.Count);

            tableData.ResetFilter();

            Assert.AreEqual(4, tableData.ItemsAll.Count);
        }

        private class ItemWithId
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        [TestMethod]
        public void ReplaceItemById_ReplacesItemWithUppercaseIdProperty()
        {
            var items = new ObservableCollection<object>
            {
                new ItemWithId { Id = 1, Name = "Old" }
            };
            var tableData = new TableData("TestTitle", "Test Display Title", typeof(ItemWithId), new List<string> { "Id", "Name" }, items);

            tableData.ReplaceItemById(new ItemWithId { Id = 1, Name = "New" });

            Assert.AreEqual("New", ((ItemWithId)tableData.ItemsAll[0]).Name);
        }
    }
}
