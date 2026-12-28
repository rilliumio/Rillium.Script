using System.Runtime.CompilerServices;
using Rillium.Script.Exceptions;

namespace Rillium.Script
{
    /// <summary>
    ///     Limits that keep a script from exhausting the resources of its host.
    /// </summary>
    internal sealed record ScriptLimits(int MaxNestingDepth)
    {
        public const int DefaultMaxNestingDepth = 200;

        public static readonly ScriptLimits Default = new(DefaultMaxNestingDepth);

        public void CheckNestingDepth(int depth, Token token)
        {
            if (depth > this.MaxNestingDepth)
            {
                throw new ScriptLimitException(token.AtLine(
                    $"The script exceeds the maximum nesting depth of {this.MaxNestingDepth}."));
            }
        }

        /// <summary>
        ///     Throws while there is still stack left, because a stack overflow ends the process.
        /// </summary>
        public static void CheckStack(Token? token = null)
        {
            if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
            {
                const string message = "The script is too complex to run.";
                throw new ScriptLimitException(token?.AtLine(message) ?? message);
            }
        }
    }
}
