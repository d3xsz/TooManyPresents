using System;
using System.Globalization;

namespace Noel.Core
{
    /// <summary>Writes large numbers the Turkish way: 1.200, 12,3 bin, 3,4 milyon, 5,6 milyar.</summary>
    public static class NumberFormatter
    {
        private static readonly string[] Words =
            { "", " bin", " milyon", " milyar", " trilyon", " katrilyon", " kentilyon" };

        private static readonly string[] EnglishWords = { "", "K", "M", "B", "T", "Qa", "Qi" };

        // Below this the whole number is shown, with a dot between the thousands.
        private const double WholeBelow = 10000d;

        private static readonly NumberFormatInfo Turkish = new NumberFormatInfo
        {
            NumberDecimalSeparator = ",",
            NumberGroupSeparator = ".",
            NegativeSign = "-"
        };

        private static readonly NumberFormatInfo English = new NumberFormatInfo
        {
            NumberDecimalSeparator = ".",
            NumberGroupSeparator = ",",
            NegativeSign = "-"
        };

        /// <summary>
        /// Rounds down, so the player never sees more than they actually have. The separators follow the game's
        /// language, whatever the system's.
        /// </summary>
        public static string Short(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
                return value.ToString(CultureInfo.InvariantCulture);

            bool english = Localization.Current == Language.English;
            NumberFormatInfo format = english ? English : Turkish;
            string[] words = english ? EnglishWords : Words;
            double abs = Math.Abs(value);
            if (abs < WholeBelow)
            {
                double whole = Math.Floor(abs);
                return WithSign(value, whole, whole.ToString("#,0", format));
            }

            int tier = 0;
            double scale = 1d;
            while (tier < words.Length - 1 && abs >= scale * 1000d)
            {
                scale *= 1000d;
                tier++;
            }

            if (abs >= scale * 1000d)
                return value.ToString("0.0e0", CultureInfo.InvariantCulture);

            // Dividing by a tenth of the scale keeps whole numbers exact (12000 / 100 = 120).
            double shortened = Math.Floor(abs / (scale / 10d)) / 10d;
            return WithSign(value, shortened, shortened.ToString("0.#", format) + words[tier]);
        }

        private static string WithSign(double original, double shown, string text)
        {
            return original < 0d && shown > 0d ? "-" + text : text;
        }
    }
}
