using System.Diagnostics.CodeAnalysis;

namespace Rillium.Script.Exceptions
{
    [ExcludeFromCodeCoverage]
    public class SyntaxException : ScriptException
    {
        public SyntaxException() : base()
        {
        }

        public SyntaxException(string message) : base(message)
        {
        }

        public SyntaxException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
