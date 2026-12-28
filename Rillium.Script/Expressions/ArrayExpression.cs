namespace Rillium.Script.Expressions
{
    internal class ArrayExpression : Expression
    {
        public List<Expression> Value { get; }

        public ArrayExpression(Token token, List<Expression> array)
            : base(token)
        {
            this.Value = array;
        }

        public override Expression Evaluate(Scope scope)
        {
            var elements = new List<Expression>(this.Value.Count);
            foreach (var element in this.Value)
            {
                elements.Add(element.Evaluate(scope).ShouldHaveValue(element.Token, scope));
            }

            return new ArrayExpression(this.Token, elements);
        }

        public override async Task<Expression> EvaluateAsync(Scope scope)
        {
            var elements = new List<Expression>(this.Value.Count);
            foreach (var element in this.Value)
            {
                elements.Add((await element.EvaluateAsync(scope)).ShouldHaveValue(element.Token, scope));
            }

            return new ArrayExpression(this.Token, elements);
        }
    }
}
