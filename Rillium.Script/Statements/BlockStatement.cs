using Rillium.Script.Expressions;

namespace Rillium.Script.Statements
{
    internal class BlockStatement : Statement
    {
        public List<Statement> Statements { get; }

        public BlockStatement(List<Statement> statements)
        {
            this.Statements = statements;
        }

        public override Expression? Execute(Scope scope)
        {
            ScriptLimits.CheckStack();

            foreach (var statement in this.Statements)
            {
                if (statement.Execute(scope) is Expression returned) { return returned; }
            }

            return null;
        }

        public override async Task<Expression?> ExecuteAsync(Scope scope)
        {
            ScriptLimits.CheckStack();

            foreach (var statement in this.Statements)
            {
                if (await statement.ExecuteAsync(scope) is Expression returned) { return returned; }
            }

            return null;
        }
    }
}
