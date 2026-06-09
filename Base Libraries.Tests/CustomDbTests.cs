using Custom_DB.Классы;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace BaseLibraries.Tests
{
    [TestClass]
    public class CustomDbTests
    {
        private const string ValidEntityConnectionString =
            "metadata=res://*/Model.csdl|res://*/Model.ssdl|res://*/Model.msl;provider=System.Data.SqlClient;provider connection string=\"Data Source=.;Initial Catalog=Demo;Integrated Security=True\"";

        [TestMethod]
        public void ConnectionStringInfo_StoresValidEntityConnectionString()
        {
            var info = new ConnectionStringInfo("Default", ValidEntityConnectionString);

            Assert.AreEqual("Default", info.Name);
            Assert.AreEqual(ValidEntityConnectionString, info.Value);
            Assert.IsTrue(info.IsValidConnectionString(info.Value));
        }

        [TestMethod]
        public void ConnectionStringInfo_Throws_WhenConnectionStringIsInvalid()
        {
            try
            {
                _ = new ConnectionStringInfo("Invalid", "Server=.;Database=Demo");
                Assert.Fail("Expected ArgumentException.");
            }
            catch (ArgumentException)
            {
            }
        }

        [TestMethod]
        public void Settings_CurrentConnectionString_RaisesChangedEvent()
        {
            var settings = new Settings();
            string changedName = null;
            settings.CurrentConnectionStringChanged += name => changedName = name;

            settings.CurrentConnectionString = new ConnectionStringInfo("Default", ValidEntityConnectionString);

            Assert.AreEqual("Default", changedName);
        }

        [TestMethod]
        public void Settings_SaveAndLoad_RoundTripsValues()
        {
            string filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".json");
            try
            {
                var source = new Settings
                {
                    CurrentConnectionString = new ConnectionStringInfo("Default", ValidEntityConnectionString),
                    UserNameWDClient = "user",
                    PasswordWDClient = "password",
                    ServerWDClient = "server",
                    BasePathWDClient = "base"
                };

                source.SaveToFile(filePath);
                var loaded = new Settings();
                loaded.LoadFromFile(filePath);

                Assert.AreEqual("Default", loaded.CurrentConnectionString.Name);
                Assert.AreEqual(ValidEntityConnectionString, loaded.CurrentConnectionString.Value);
                Assert.AreEqual("user", loaded.UserNameWDClient);
                Assert.AreEqual("password", loaded.PasswordWDClient);
                Assert.AreEqual("server", loaded.ServerWDClient);
                Assert.AreEqual("base", loaded.BasePathWDClient);
            }
            finally
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
        }
    }
}
