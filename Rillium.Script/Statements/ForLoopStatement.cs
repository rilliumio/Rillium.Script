using Rillium.Script.Expressions;

namespace Rillium.Script.Statements
{
    internal class ForLoopStatement : Statement
    {
        public Statement Initialization { get; }
        public Expression Condition { get; }
        public Statement Iteration { get; }
        public BlockStatement Body { get; }

        public ForLoopStatement(
            Statement initialization,
            Expression condition,
            Statement iteration,
            BlockStatement body)
        {
            Initialization = initialization;
            Condition = condition;
            Iteration = iteration;
            Body = body;
        }

        public override Expression? Execute(Scope scope)
        {
            // Evaluate the initial expression
            Initialization.Execute(scope);

            // Loop while the condition is true
            while (Condition.EvaluateToBool(scope))
            {
                // Execute the loop body
                if (Body.Execute(scope) is Expression returned) { return returned; }

                // Evaluate the increment expression
                Iteration.Execute(scope);
            }

            return null;
        }

        public override async Task<Expression?> ExecuteAsync(Scope scope)
        {
            await Initialization.ExecuteAsync(scope);

            while (await Condition.EvaluateToBoolAsync(scope))
            {
                if (await Body.ExecuteAsync(scope) is Expression returned) { return returned; }
                await Iteration.ExecuteAsync(scope);
            }

            return null;
        }
    }
}
