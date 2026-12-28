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
            if (type == typeof(decimal)) { return (decimal)value; }

            return null;
        }
    }
}
