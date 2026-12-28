using Rillium.Script.Expressions;

namespace Rillium.Script.Statements
{
    internal class DeclarationStatement : Statement
    {
        public Token Identifier { get; }
        public Expression Initializer { get; }

        public DeclarationStatement(
            Token identifier,
            Expression initializer)
        {
            Identifier = identifier;
            Initializer = initializer;
        }

        public override Expression? Execute(Scope scope)
        {
            // Evaluate the initializer expression, if present
            var value = Initializer != null ? Initializer.Evaluate(scope) : null;

            // Add the variable to the current scope
            scope.Set(Identifier.Value, value);
            return null;
        }

        public override async Task<Expression?> ExecuteAsync(Scope scope)
        {
            var value = Initializer != null ? await Initializer.EvaluateAsync(scope) : null;
            scope.Set(Identifier.Value, value);
            return null;
        }
    }
}
