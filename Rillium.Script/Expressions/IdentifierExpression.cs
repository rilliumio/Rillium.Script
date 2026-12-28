namespace Rillium.Script.Expressions
{
    internal class IdentifierExpression : Expression
    {
        public string Name => this.Token.Value;
        public TokenId NextTokenId { get; }

        public IdentifierExpression(Token token, TokenId nextTokenId)
            : base(token)
        {
            this.NextTokenId = nextTokenId;
        }

        public override Expression Evaluate(Scope scope)
        {
            if (scope.TryGet(this.Token.Value, out var scopeExpression) && scopeExpression != null)
            {
                if (scopeExpression is NumberExpression numberExpression)
                {
                    if (this.Token.PreToken is TokenId preToken)
                    {
                        NumberExpression updated = numberExpression.Step(preToken);
                        scope.Set(this.Name, updated);
                        return updated;
                    }

                    if (this.NextTokenId is TokenId.PlusPlus or TokenId.MinusMinus)
                    {
                        scope.Set(this.Name, numberExpression.Step(this.NextTokenId));
                    }

                    return numberExpression;
                }

                if (scopeExpression is ArrayExpression arrayExpression) { return arrayExpression; }

                if (scopeExpression is LiteralExpression literalExpression
                    && literalExpression.Value.TypeId != LiteralTypeId.UnAssigned)
                {
                    return literalExpression;
                }
            };

            return this;
        }
    }
}
