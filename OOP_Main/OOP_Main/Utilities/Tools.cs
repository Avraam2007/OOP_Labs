using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace OOP_Main.Utilities {
    public static class Tools {
        public static bool ValidateArray<T>(IEnumerable<T> arr) {
            return !(arr is null || !arr.Any());
        }

        public static string GetTypeName<T>(T obj) => StringHelpers.GetTypeName(obj);

        public static double RoundNumber(this double number, int digitsAfterPeriod = 2) {
            return Math.Round(number, digitsAfterPeriod, MidpointRounding.AwayFromZero);
        }

        #region Validation Methods

        public static bool IsValidArticle(string article) => ValidationService.IsValidArticle(article);

        public static bool IsValidEmail(string email) => ValidationService.IsValidEmail(email);

        public static bool IsValidPhone(string phone) => ValidationService.IsValidPhone(phone);

        #endregion
    }
}
