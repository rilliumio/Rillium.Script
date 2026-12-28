using Rillium.Script.Expressions;

namespace Rillium.Script.Statements
{
    internal class ReturnStatement : Statement
    {
        private readonly Expression value;

        public ReturnStatement(Expression value)
        {
            this.value = value;
        }

        public override Expression? Execute(Scope scope) => this.value.Evaluate(scope);

        public override async Task<Expression?> ExecuteAsync(Scope scope) =>
            await this.value.EvaluateAsync(scope);
    }
}
