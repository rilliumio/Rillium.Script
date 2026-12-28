namespace Rillium.Script.Expressions
{
    internal class ArraySummaryExpression : Expression
    {
        private readonly Expression array;
        private readonly ArraySummaryId arraySummaryId;

        public ArraySummaryExpression(Token token, Expression array, ArraySummaryId arraySummaryId)
            : base(token)
        {
            this.array = array;
            this.arraySummaryId = arraySummaryId;
        }

        public override Expression Evaluate(Scope scope)
        {
            var e = this.array.Evaluate(scope);
            if (e is not ArrayExpression ae)
            {
                throw new ScriptException(
                    this.Token.AtLine("Expected array."));
            }

            switch (this.arraySummaryId)
            {
                case ArraySummaryId.Length:
                    return new NumberExpression(this.Token, ae.Value.Count);

                case ArraySummaryId.Sum:
                    return new NumberExpression(this.Token, this.GetList(ae).Sum());

                case ArraySummaryId.Max:
                    return new NumberExpression(this.Token, this.GetList(ae).Max());

                case ArraySummaryId.Min:
                    return new NumberExpression(this.Token, this.GetList(ae).Min());

                case ArraySummaryId.Average:
                    return new NumberExpression(this.Token, this.GetList(ae).Average());

                default: throw new ScriptException(this.Token.AtLine($"Invalid aggregate identifier '{this.arraySummaryId}'."));
            }
        }

        private List<double> GetList(ArrayExpression ex)
        {
            var m = new List<double>();
            foreach (var e in ex.Value)
            {
                if (e is not NumberExpression ne)
                {
                    throw new ScriptException(
                        this.Token.AtLine("Could not perform aggregate on non numeric array."));
                }

                m.Add(ne.Value);
            }

            return m;
        }
    }
}
