using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using IdleTD.Core;

namespace IdleTD.Tests.EditMode
{
    [TestFixture]
    public class CSVLoaderTests
    {
        [SetUp]
        public void SetUp()
        {
            CSVLoader.ClearCache();
        }

        [TearDown]
        public void TearDown()
        {
            CSVLoader.ClearCache();
        }

        // --- Parse Tests ---

        [Test]
        public void Parse_ValidCSV_ReturnsCorrectRowCount()
        {
            string csv = "key,value,description\nfoo,10,A foo\nbar,20,A bar\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.IsNotNull(table);
            Assert.AreEqual(2, table.RowCount);
        }

        [Test]
        public void Parse_ValidCSV_ReturnsCorrectColumnCount()
        {
            string csv = "key,value,description\nfoo,10,A foo\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.AreEqual(3, table.ColumnCount);
        }

        [Test]
        public void Parse_ValidCSV_HeadersMatchInput()
        {
            string csv = "key,value,description\nfoo,10,A foo\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.AreEqual("key", table.Headers[0]);
            Assert.AreEqual("value", table.Headers[1]);
            Assert.AreEqual("description", table.Headers[2]);
        }

        [Test]
        public void Parse_SkipsEmptyLines()
        {
            string csv = "key,value\n\nfoo,10\n\nbar,20\n\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.AreEqual(2, table.RowCount);
        }

        [Test]
        public void Parse_SkipsCommentLines()
        {
            string csv = "# This is a comment\nkey,value\n# Another comment\nfoo,10\nbar,20\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.AreEqual(2, table.RowCount);
        }

        [Test]
        public void Parse_QuotedFieldsWithCommas()
        {
            string csv = "key,value,description\nfoo,10,\"A foo, with comma\"\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.AreEqual("A foo, with comma", table.GetString("foo", "description"));
        }

        [Test]
        public void Parse_EmptyContent_ReturnsNull()
        {
            LogAssert.Expect(LogType.Error, "[CSVLoader] CSV file 'test' has no header row.");
            var table = CSVLoader.Parse("test", "");
            Assert.IsNull(table);
        }

        [Test]
        public void Parse_OnlyComments_ReturnsNull()
        {
            LogAssert.Expect(LogType.Error, "[CSVLoader] CSV file 'test' has no header row.");
            var table = CSVLoader.Parse("test", "# comment\n# another\n");
            Assert.IsNull(table);
        }

        [Test]
        public void Parse_HeaderOnly_ReturnsZeroRows()
        {
            string csv = "key,value,description\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.IsNotNull(table);
            Assert.AreEqual(0, table.RowCount);
        }

        // --- BalanceTable Accessor Tests ---

        [Test]
        public void GetString_ByRowKey_ReturnsCorrectValue()
        {
            string csv = "key,value,description\nstarting_coins,50,Initial coins\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.AreEqual("50", table.GetString("starting_coins", "value"));
        }

        [Test]
        public void GetString_ByRowIndex_ReturnsCorrectValue()
        {
            string csv = "key,value\nfoo,10\nbar,20\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.AreEqual("20", table.GetString(1, "value"));
        }

        [Test]
        public void GetInt_ReturnsCorrectValue()
        {
            string csv = "key,value\ncount,42\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.AreEqual(42, table.GetInt("count", "value"));
        }

        [Test]
        public void GetFloat_ReturnsCorrectValue()
        {
            string csv = "key,value\nrate,1.5\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.AreEqual(1.5f, table.GetFloat("rate", "value"), 0.001f);
        }

        [Test]
        public void GetDouble_ReturnsCorrectValue()
        {
            string csv = "key,value\nbig,12345.6789\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.AreEqual(12345.6789, table.GetDouble("big", "value"), 0.0001);
        }

        [TestCase("true", true)]
        [TestCase("True", true)]
        [TestCase("TRUE", true)]
        [TestCase("1", true)]
        [TestCase("yes", true)]
        [TestCase("Yes", true)]
        [TestCase("false", false)]
        [TestCase("0", false)]
        [TestCase("no", false)]
        public void GetBool_ParsesCorrectly(string input, bool expected)
        {
            string csv = $"key,value\nflag,{input}\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.AreEqual(expected, table.GetBool("flag", "value"));
        }

        [Test]
        public void GetString_InvalidRowKey_ThrowsKeyNotFound()
        {
            string csv = "key,value\nfoo,10\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.Throws<KeyNotFoundException>(() => table.GetString("nonexistent", "value"));
        }

        [Test]
        public void GetString_InvalidColumn_ThrowsKeyNotFound()
        {
            string csv = "key,value\nfoo,10\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.Throws<KeyNotFoundException>(() => table.GetString("foo", "nonexistent"));
        }

        [Test]
        public void GetInt_InvalidFormat_ThrowsFormatException()
        {
            string csv = "key,value\nfoo,abc\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.Throws<FormatException>(() => table.GetInt("foo", "value"));
        }

        [Test]
        public void GetString_ByRowIndex_OutOfRange_ThrowsIndexOutOfRange()
        {
            string csv = "key,value\nfoo,10\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.Throws<IndexOutOfRangeException>(() => table.GetString(5, "value"));
        }

        // --- Key Lookup Tests ---

        [Test]
        public void HasRow_ExistingKey_ReturnsTrue()
        {
            string csv = "key,value\nfoo,10\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.IsTrue(table.HasRow("foo"));
        }

        [Test]
        public void HasRow_MissingKey_ReturnsFalse()
        {
            string csv = "key,value\nfoo,10\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.IsFalse(table.HasRow("bar"));
        }

        [Test]
        public void HasColumn_ExistingColumn_ReturnsTrue()
        {
            string csv = "key,value\nfoo,10\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.IsTrue(table.HasColumn("value"));
        }

        [Test]
        public void HasColumn_MissingColumn_ReturnsFalse()
        {
            string csv = "key,value\nfoo,10\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.IsFalse(table.HasColumn("nonexistent"));
        }

        [Test]
        public void KeyLookup_IsCaseInsensitive()
        {
            string csv = "key,value\nStarting_Coins,50\n";
            var table = CSVLoader.Parse("test", csv);

            Assert.AreEqual("50", table.GetString("starting_coins", "value"));
            Assert.AreEqual("50", table.GetString("STARTING_COINS", "VALUE"));
        }

        [Test]
        public void GetAllRowKeys_ReturnsAllKeys()
        {
            string csv = "key,value\nalpha,1\nbeta,2\ngamma,3\n";
            var table = CSVLoader.Parse("test", csv);

            var keys = table.GetAllRowKeys().ToList();
            Assert.AreEqual(3, keys.Count);
            Assert.Contains("alpha", keys);
            Assert.Contains("beta", keys);
            Assert.Contains("gamma", keys);
        }

        [Test]
        public void FileName_ReturnsProvidedName()
        {
            string csv = "key,value\nfoo,10\n";
            var table = CSVLoader.Parse("myfile", csv);

            Assert.AreEqual("myfile", table.FileName);
        }

        // --- economy.csv Integration Test ---

        [Test]
        public void Load_EconomyCSV_ContainsExpectedKeys()
        {
            var table = CSVLoader.Load("economy");
            Assert.IsNotNull(table, "economy.csv should exist and load in EditMode tests");

            Assert.IsTrue(table.HasRow("starting_coins"));
            Assert.IsTrue(table.HasRow("starting_supplies"));
            Assert.IsTrue(table.HasRow("starting_memories"));
            Assert.IsTrue(table.HasRow("max_offline_hours"));
            Assert.IsTrue(table.HasRow("offline_income_rate"));
        }

        [Test]
        public void Load_EconomyCSV_StartingCoinsMatchesGDD()
        {
            var table = CSVLoader.Load("economy");
            Assert.IsNotNull(table);

            Assert.AreEqual(50, table.GetDouble("starting_coins", "value"));
        }
    }
}
