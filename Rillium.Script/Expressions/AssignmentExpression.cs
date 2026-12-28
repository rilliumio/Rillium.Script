namespace Rillium.Script.Expressions
{
    internal class AssignmentExpression : Expression
    {
        public VariableExpression Target { get; }
        public Expression Value { get; }

        public AssignmentExpression(
            Token token,
            VariableExpression target, Expression value)
            : base(token)
        {
            this.Target = target;
            this.Value = value;
        }

        public override Expression Evaluate(Scope scope) => this;

        public void Set(Scope scope)
        {
            this.ShouldBeDeclared(scope);
            scope.Set(this.Target.Name.Value, this.Value.Evaluate(scope));
        }

        public async Task SetAsync(Scope scope)
        {
            this.ShouldBeDeclared(scope);
            scope.Set(this.Target.Name.Value, await this.Value.EvaluateAsync(scope));
        }

        private void ShouldBeDeclared(Scope scope)
        {
            if (!scope.HasVariable(this.Target.Name.Value)) { throw this.Target.Name.NameDoesNotExist(); }
        }
    }
}
