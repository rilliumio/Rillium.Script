using System.Globalization;

namespace Rillium.Script
{
    internal static class NumberConverter
    {
        /// <summary>
        ///     Casts a script number to a numeric type, truncating fractions for integer types.
        /// </summary>
        /// <returns>The boxed number, or null if the type is not a supported numeric type.</returns>
        public static object? Cast(double value, Type type)
        {
            if (type == typeof(double)) { return value; }
            if (type == typeof(int)) { return (int)value; }
            if (type == typeof(long)) { return (long)value; }
            if (type == typeof(short)) { return (short)value; }
            if (type == typeof(byte)) { return (byte)value; }
            if (type == typeof(float)) { return (float)value; }
            if (type == typeof(decimal)) { return ToDecimal(value); }

            return null;
        }

        /// <summary>
        ///     Rounds to the 15 significant digits a double reliably holds, so 1.3 gives 1.3.
        ///     Since .NET 11 a cast also keeps the binary error, giving 1.3000000000000000444.
        /// </summary>
        private static decimal ToDecimal(double value) =>
            double.IsFinite(value)
                ? decimal.Parse(
                    value.ToString("G15", CultureInfo.InvariantCulture),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture)
                : throw new OverflowException($"Could not convert '{value}' to decimal.");
    }
}
