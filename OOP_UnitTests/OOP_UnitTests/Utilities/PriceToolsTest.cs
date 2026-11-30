using Microsoft.VisualStudio.TestTools.UnitTesting;
using OOP_Main.Utilities;
using System.Globalization;

namespace OOP_UnitTests.Utilities {
    [TestClass]
    public class PriceToolsTest {
        #region GetCurrencyOutput Tests

        [TestMethod]
        [TestCategory("GetCurrencyOutput")]
        public void Tools_GetCurrencyOutput() {
            double testValue = 1.9942652;
            string expected = testValue.ToString("C2", CultureInfo.CreateSpecificCulture("en-US"));

            var actual = PriceTools.GetCurrencyOutput(testValue);

            Assert.AreEqual(expected, actual);
        }

        #endregion

        #region RoundPrice Tests

        [TestMethod]
        [TestCategory("RoundPrice")]
        public void Tools_RoundPrice_DefaultAndCustomDigits() {
            double testPrice = 15.6789;

            Assert.AreEqual(15.68, PriceTools.RoundPrice(testPrice));
            Assert.AreEqual(15.7, PriceTools.RoundPrice(testPrice, 1));
        }

        #endregion
    }
}
