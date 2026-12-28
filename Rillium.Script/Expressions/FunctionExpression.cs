using System.Globalization;
using Rillium.Script.Exceptions;

namespace Rillium.Script.Expressions
{
    internal class FunctionExpression : Expression
    {
        public IList<Expression> Arguments { get; }

        public FunctionExpression(Token token, IList<Expression> arguments)
            : base(token)
        {
            this.Arguments = arguments;
        }

        public override Expression Evaluate(Scope scope)
        {
            ScriptLimits.CheckStack(this.Token);
            var f = scope.GetFunction(this.Token, this.Arguments.Count);

            if (f.Function == null)
            {
                throw new AsyncFunctionCalledSynchronouslyException(this.Token.AtLine(
                    $"Function '{f.Name}' is async. Use EvaluateAsync() or RunAsync() instead."));
            }

            var values = new object[this.Arguments.Count];
            for (var i = 0; i < values.Length; i++)
            {
                values[i] = this.Arguments[i].EvaluateToType(f.ArgumentTypes[i], scope);
            }

            return this.BuildResult(f, f.Function(values));
        }

        public override async Task<Expression> EvaluateAsync(Scope scope)
        {
            ScriptLimits.CheckStack(this.Token);
            var f = scope.GetFunction(this.Token, this.Arguments.Count);

            var values = new object[this.Arguments.Count];
            for (var i = 0; i < values.Length; i++)
            {
                var evaluated = await this.Arguments[i].EvaluateAsync(scope);
                values[i] = evaluated.ConvertToType(f.ArgumentTypes[i], this.Arguments[i].Token, scope);
            }

            var result = f.AsyncFunction != null
                ? await f.AsyncFunction(values)
                : f.Function!(values);

            return this.BuildResult(f, result);
        }

        private Expression BuildResult(FunctionInfo f, object? result) => f.ReturnType switch
        {
            LiteralTypeId.Number => new NumberExpression(
                this.Token, Convert.ToDouble(result, CultureInfo.InvariantCulture)),
            LiteralTypeId.String or LiteralTypeId.Bool => this.Token.BuildLiteralExpression(f.ReturnType, result),
            LiteralTypeId.Null => this.Token.BuildLiteralExpression(LiteralTypeId.Null, null),
            _ => throw new NotImplementedException(
                $"Evaluation of function '{f.Name}' with return type of '{f.ReturnType}' not implemented."),
        };
    }
}
