using System.Diagnostics.CodeAnalysis;

namespace Rillium.Script.Exceptions
{
    [ExcludeFromCodeCoverage]
    public class AsyncFunctionCalledSynchronouslyException : ScriptException
    {
        public AsyncFunctionCalledSynchronouslyException() : base()
        {
        }

        public AsyncFunctionCalledSynchronouslyException(string message) : base(message)
        {
        }

        public AsyncFunctionCalledSynchronouslyException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
