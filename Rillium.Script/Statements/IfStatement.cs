using Rillium.Script.Expressions;

namespace Rillium.Script.Statements
{
    internal class IfStatement : Statement
    {
        public Expression Condition { get; }
        public Statement ThenStatement { get; }
        public Statement? ElseStatement { get; }

        public IfStatement(Expression condition, Statement thenStatement, Statement? elseStatement = null)
        {
            Condition = condition;
            ThenStatement = thenStatement;
            ElseStatement = elseStatement;
        }

        public override Expression? Execute(Scope scope)
        {
            var branch = this.Condition.EvaluateToBool(scope) ? this.ThenStatement : this.ElseStatement;
            return branch?.Execute(scope);
        }

        public override async Task<Expression?> ExecuteAsync(Scope scope)
        {
            var branch = await this.Condition.EvaluateToBoolAsync(scope) ? this.ThenStatement : this.ElseStatement;
            return branch == null ? null : await branch.ExecuteAsync(scope);
        }
    }
}
