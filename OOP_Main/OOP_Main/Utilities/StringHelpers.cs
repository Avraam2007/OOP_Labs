using System.Text.RegularExpressions;

namespace OOP_Main.Utilities {
    internal static class StringHelpers {
        public static string AddSpacesBetweenCapitalizedWords(this string text) {
            if (string.IsNullOrEmpty(text)) return text;

            string ans = Regex.Replace(text, "([A-Z])", " $1", RegexOptions.Compiled).Trim();
            return ans;
        }

        public static string GetTypeName<T>(T obj) {
            return obj?.GetType().Name;
        }
    }
}
