using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Main.Utilities {
    internal static class PriceTools {
        public static string GetCurrencyOutput(this double value) {
            return value.ToString("C2", CultureInfo.CreateSpecificCulture("en-US"));
        }

        public static double RoundPrice(this double price, int digitsAfterPeriod = 2) {
            return Tools.RoundNumber(price, digitsAfterPeriod);
        }
    }
}
