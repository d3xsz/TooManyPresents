using System.Globalization;
using Noel.Core;
using NUnit.Framework;

namespace Noel.Tests.EditMode
{
    public sealed class NumberFormatterTests
    {
        [TestCase(0d, "0")]
        [TestCase(999d, "999")]
        [TestCase(999.9d, "999")]
        [TestCase(1000d, "1.000")]
        [TestCase(1200d, "1.200")]
        [TestCase(9999d, "9.999")]
        [TestCase(12345d, "12,3 bin")]
        [TestCase(999999d, "999,9 bin")]
        [TestCase(3400000d, "3,4 milyon")]
        [TestCase(5.6e9, "5,6 milyar")]
        [TestCase(-1200d, "-1.200")]
        [TestCase(-0.5d, "0")]
        [TestCase(2.5e33, "2.5e33")]
        public void Short_FormatsValue(double value, string expected)
        {
            Assert.AreEqual(expected, NumberFormatter.Short(value));
        }

        [Test]
        public void Short_UsesTurkishSeparators_WhateverTheSystemCulture()
        {
            CultureInfo previous = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("en-US");
                Assert.AreEqual("12,3 bin", NumberFormatter.Short(12345d));
            }
            finally
            {
                CultureInfo.CurrentCulture = previous;
            }
        }
    }
}
