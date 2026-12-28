using System.Globalization;
using Rillium.Script.Exceptions;

namespace Rillium.Script.Expressions
{
    internal class FunctionExpression : Expression
    {
        public string Name { get; }
        public IList<Expression> Arguments { get; }

        public FunctionExpression(Token token, string name, IList<Expression> arguments)
            : base(token)
        {
            name.ShouldNotBeNull();
            this.Name = name;
            this.Arguments = arguments;
        }

        public override Expression Evaluate(Scope scope)
        {
            var f = scope.GetFunction(this.Name, this.Arguments.Count);

            if (f.IsAsync)
            {
                throw new AsyncFunctionCalledSynchronouslyException(
                    $"Line {this.Token.Line + 1}. " +
                    $"Function '{f.Name}' is async. Use EvaluateAsync() or RunAsync() instead.");
            }

            var functionArguments = new List<object>();
            for (var i = 0; i < this.Arguments.Count; i++)
            {
                var argumentType = f.ArgumentTokens[i];
                functionArguments.Add(this.Arguments[i].EvaluateToType(argumentType, scope));
            }

            return this.BuildResult(f, f.Function.Invoke(GetInput(functionArguments)));
        }

        public override async Task<Expression> EvaluateAsync(Scope scope)
        {
            var f = scope.GetFunction(this.Name, this.Arguments.Count);

            var functionArguments = new List<object>();
            for (var i = 0; i < this.Arguments.Count; i++)
            {
                var argumentType = f.ArgumentTokens[i];
                var evaluated = await this.Arguments[i].EvaluateAsync(scope);
                functionArguments.Add(evaluated.ConvertToType(argumentType, this.Arguments[i].Token, scope));
            }

            object input = GetInput(functionArguments);
            object? result = f.IsAsync && f.AsyncFunction != null
                ? await f.AsyncFunction.Invoke(input)
                : f.Function.Invoke(input);

            return this.BuildResult(f, result);
        }

        // Functions having a single argument receive the value itself, others receive the list.
        private static object GetInput(List<object> functionArguments) =>
            functionArguments.Count == 1 ? functionArguments[0] : functionArguments;

        private Expression BuildResult(FunctionInfo f, object? result) => f.Out switch
        {
            LiteralTypeId.Number => new NumberExpression(
                this.Token, Convert.ToDouble(result, CultureInfo.InvariantCulture)),
            LiteralTypeId.String or LiteralTypeId.Bool => this.Token.BuildLiteralExpression(f.Out, result),
            LiteralTypeId.Null => this.Token.BuildLiteralExpression(LiteralTypeId.Null, null),
            _ => throw new NotImplementedException(
                $"Evaluation of function '{f.Name}' with return type of '{f.Out}' not implemented."),
        };
    }
}
