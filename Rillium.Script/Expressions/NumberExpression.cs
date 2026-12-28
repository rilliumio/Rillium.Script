namespace Rillium.Script.Expressions
{
    internal class NumberExpression : Expression
    {
        public double Value { get; }

        public NumberExpression(Token token, double value)
            : base(token)
        {
            this.Value = value;
        }

        public override Expression Evaluate(Scope scope) => this;

        /// <summary>
        ///     Builds the incremented or decremented number. Instances are shared between
        ///     variables and runs of a compiled script, so they are never modified.
        /// </summary>
        public NumberExpression Step(TokenId tokenId) =>
            new(this.Token, tokenId == TokenId.PlusPlus ? this.Value + 1 : this.Value - 1);
    }
}
