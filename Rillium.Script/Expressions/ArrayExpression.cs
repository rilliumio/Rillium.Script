namespace Rillium.Script.Expressions
{
    internal class ArrayExpression : Expression
    {
        public List<Expression> Value { get; }

        /// <summary>
        ///     Levels of nested arrays, which is one for an array without array elements.
        /// </summary>
        public int Depth { get; }

        /// <summary>
        ///     Number of elements including those of nested arrays. An array used twice counts twice,
        ///     because it is copied when it becomes the result of the script.
        /// </summary>
        public long TotalCount { get; }

        public ArrayExpression(Token token, List<Expression> array)
            : base(token)
        {
            this.Value = array;
            this.TotalCount = array.Count;

            foreach (var element in array)
            {
                if (element is ArrayExpression nested)
                {
                    this.Depth = Math.Max(this.Depth, nested.Depth);
                    this.TotalCount += nested.TotalCount;
                }
            }

            this.Depth++;
        }

        public override Expression Evaluate(Scope scope)
        {
            ScriptLimits.CheckStack(this.Token);
            var elements = new List<Expression>(this.Value.Count);
            foreach (var element in this.Value)
            {
                elements.Add(element.Evaluate(scope).ShouldHaveValue(element.Token, scope));
            }

            return this.Create(elements, scope);
        }

        public override async Task<Expression> EvaluateAsync(Scope scope)
        {
            ScriptLimits.CheckStack(this.Token);
            var elements = new List<Expression>(this.Value.Count);
            foreach (var element in this.Value)
            {
                elements.Add((await element.EvaluateAsync(scope)).ShouldHaveValue(element.Token, scope));
            }

            return this.Create(elements, scope);
        }

        // A small loop can build a deep array with a = [a], and a huge one with a = [a, a].
        private ArrayExpression Create(List<Expression> elements, Scope scope)
        {
            var array = new ArrayExpression(this.Token, elements);
            scope.Limits.CheckNestingDepth(array.Depth, this.Token);
            scope.Limits.CheckArrayElements(array.TotalCount, this.Token);
            return array;
        }
    }
}
