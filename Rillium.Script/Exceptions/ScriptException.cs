using System.Diagnostics.CodeAnalysis;

namespace Rillium.Script
{
    [ExcludeFromCodeCoverage]
    public class ScriptException : Exception
    {
        public ScriptException() : base()
        {
        }

        public ScriptException(string message) : base(message)
        {
        }

        public ScriptException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
