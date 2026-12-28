using System.Diagnostics.CodeAnalysis;

namespace Rillium.Script.Exceptions
{
    [ExcludeFromCodeCoverage]
    public class BadNameException : ScriptException
    {
        public BadNameException() : base()
        {
        }

        public BadNameException(string message) : base(message)
        {
        }

        public BadNameException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
