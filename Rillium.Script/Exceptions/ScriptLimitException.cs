using System.Diagnostics.CodeAnalysis;

namespace Rillium.Script.Exceptions
{
    /// <summary>
    ///     Thrown when a script exceeds one of the limits set in <see cref="ScriptOptions"/>.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class ScriptLimitException : ScriptException
    {
        public ScriptLimitException() : base()
        {
        }

        public ScriptLimitException(string message) : base(message)
        {
        }

        public ScriptLimitException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
