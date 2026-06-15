using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Windows_ASP.NET.Classes;

namespace Windows_ASP.NET.Tests
{
    [TestClass]
    public class UrlTests
    {
        [TestMethod]
        public void ToString_ReturnsBaseUrl_WhenQueryIsEmpty()
        {
            var url = new URL("/home/index");

            Assert.AreEqual("/home/index", url.ToString());
        }

        [TestMethod]
        public void Constructor_ParsesExistingQueryParams()
        {
            var url = new URL("/search?q=csharp&page=2");

            Assert.AreEqual("/search?q=csharp&page=2", url.ToString());
        }

        [TestMethod]
        public void AddParam_AppendsQueryParam()
        {
            var url = new URL("/search");

            url.AddParam("q", "csharp");

            Assert.AreEqual("/search?q=csharp", url.ToString());
        }

        [TestMethod]
        public void Constructor_Throws_WhenUrlHasSeveralQuestionMarks()
        {
            Assert.ThrowsException<Exception>(() => new URL("/search?q=csharp?page=2"));
        }

        [TestMethod]
        public void UrlSetter_ReplacesExistingQueryParams()
        {
            var url = new URL("/search?q=csharp");

            url.Url = "/items?page=2";

            Assert.AreEqual("/items?page=2", url.ToString());
        }

        [TestMethod]
        public void Constructor_ParsesQueryValueWithEqualsSign()
        {
            var url = new URL("/callback?token=a=b");

            Assert.AreEqual("/callback?token=a=b", url.ToString());
        }
    }
}
