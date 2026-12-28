using Rillium.Script.Expressions;

namespace Rillium.Script.Statements
{
    internal abstract class Statement
    {
        /// <summary>
        ///     Executes the statement.
        /// </summary>
        /// <returns>
        ///     The returned value when a return statement was executed, which ends
        ///     the script; otherwise null.
        /// </returns>
        public abstract Expression? Execute(Scope scope);

        public virtual Task<Expression?> ExecuteAsync(Scope scope) =>
            Task.FromResult(this.Execute(scope));
    }
}
