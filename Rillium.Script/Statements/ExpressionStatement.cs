using Rillium.Script.Expressions;

namespace Rillium.Script.Statements
{
    internal class ExpressionStatement : Statement
    {
        public Expression Expression { get; }

        public ExpressionStatement(Expression expression)
        {
            this.Expression = expression;
        }

        public override Expression? Execute(Scope scope)
        {
            var e = this.Expression.Evaluate(scope);

            if (e is AssignmentExpression ae)
            {
                ae.Set(scope);
            }
            else
            {
                scope.Set(Constants.OutputValueKey, e.ToOutput(scope));
            }

            return null;
        }

        public override async Task<Expression?> ExecuteAsync(Scope scope)
        {
            var e = await this.Expression.EvaluateAsync(scope);

            if (e is AssignmentExpression ae)
            {
                await ae.SetAsync(scope);
            }
            else
            {
                scope.Set(Constants.OutputValueKey, e.ToOutput(scope));
            }

            return null;
        }
    }
}
