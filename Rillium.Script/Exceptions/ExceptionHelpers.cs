using Rillium.Script.Exceptions;

namespace Rillium.Script
{
    internal static class ExceptionHelpers
    {
        public static string AtLine(this Token token, string message) => AtLine(token.Line, message);

        /// <summary>
        ///     Prefixes a message with the one based number of a zero based line.
        /// </summary>
        public static string AtLine(int line, string message) => $"Line {line + 1}. {message}";

        public static BadNameException NameDoesNotExist(this Token token) =>
            token.NameDoesNotExist(token.Value);

        public static BadNameException NameDoesNotExist(this Token token, string? name) =>
            new(token.AtLine(string.Format(Constants.ExceptionMessages.NameDoesNotExist, name)));
    }
}
