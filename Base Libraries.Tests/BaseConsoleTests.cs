using Base_Console;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;

namespace BaseLibraries.Tests
{
    [TestClass]
    public class BaseConsoleTests
    {
        [TestMethod]
        public void GetStr_WritesPromptAndReadsInput()
        {
            TextReader originalIn = Console.In;
            TextWriter originalOut = Console.Out;
            using (var input = new StringReader("value" + Environment.NewLine))
            using (var output = new StringWriter())
            {
                try
                {
                    Console.SetIn(input);
                    Console.SetOut(output);
                    var console = new BaseConsole();

                    string result = console.GetStr("Prompt");

                    Assert.AreEqual("value", result);
                    StringAssert.Contains(output.ToString(), "Prompt");
                }
                finally
                {
                    Console.SetIn(originalIn);
                    Console.SetOut(originalOut);
                }
            }
        }

        [TestMethod]
        public void GetInt_RepeatsUntilInputIsNumeric()
        {
            TextReader originalIn = Console.In;
            TextWriter originalOut = Console.Out;
            using (var input = new StringReader("wrong" + Environment.NewLine + "42" + Environment.NewLine))
            using (var output = new StringWriter())
            {
                try
                {
                    Console.SetIn(input);
                    Console.SetOut(output);
                    var console = new BaseConsole();

                    int result = console.GetInt("Number");

                    Assert.AreEqual(42, result);
                }
                finally
                {
                    Console.SetIn(originalIn);
                    Console.SetOut(originalOut);
                }
            }
        }

        [TestMethod]
        public void GetInt_Throws_WhenInputStreamEnds()
        {
            TextReader originalIn = Console.In;
            TextWriter originalOut = Console.Out;
            using (var input = new StringReader("wrong" + Environment.NewLine))
            using (var output = new StringWriter())
            {
                try
                {
                    Console.SetIn(input);
                    Console.SetOut(output);
                    var console = new BaseConsole();

                    try
                    {
                        _ = console.GetInt("Number");
                        Assert.Fail("Expected InvalidOperationException.");
                    }
                    catch (InvalidOperationException)
                    {
                    }
                }
                finally
                {
                    Console.SetIn(originalIn);
                    Console.SetOut(originalOut);
                }
            }
        }

        [TestMethod]
        public void Print_WritesValueWithoutNewLine_WhenRequested()
        {
            TextWriter originalOut = Console.Out;
            using (var output = new StringWriter())
            {
                try
                {
                    Console.SetOut(output);
                    var console = new BaseConsole();

                    console.Print("abc", newLine: false);

                    Assert.AreEqual("abc", output.ToString());
                }
                finally
                {
                    Console.SetOut(originalOut);
                }
            }
        }

        [TestMethod]
        public void Print_WritesEmptyString_WhenValueIsNull()
        {
            TextWriter originalOut = Console.Out;
            using (var output = new StringWriter())
            {
                try
                {
                    Console.SetOut(output);
                    var console = new BaseConsole();
                    string value = null;

                    console.Print(value, newLine: false);

                    Assert.AreEqual(string.Empty, output.ToString());
                }
                finally
                {
                    Console.SetOut(originalOut);
                }
            }
        }
    }
}
