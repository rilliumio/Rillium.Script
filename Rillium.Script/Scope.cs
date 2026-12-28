using Rillium.Script.Exceptions;
using Rillium.Script.Expressions;

namespace Rillium.Script
{
    internal class Scope
    {
        private readonly FunctionTable functions;
        private readonly IDictionary<string, object?> store = new Dictionary<string, object?>();

        public ScriptLimits Limits { get; }

        public Scope(FunctionTable functions, ScriptLimits? limits = null)
        {
            this.functions = functions;
            this.Limits = limits ?? ScriptLimits.Default;
        }

        public bool HasVariable(string name) => this.store.ContainsKey(name);

        public object? Get(Token token)
        {
            if (this.TryGet(token.Value, out var value))
            {
                if (value is NumberExpression ne && token.PreToken is TokenId preToken)
                {
                    NumberExpression updated = ne.Step(preToken);
                    this.Set(token.Value, updated);
                    return updated;
                }

                return value;
            }

            throw token.NameDoesNotExist();
        }

        public bool TryGet(string key, out object? value) =>
            this.store.TryGetValue(key, out value);

        public void Set(string key, object? value) =>
            this.store[key] = value;

        public FunctionInfo GetFunction(Token token, int argumentCount) =>
            this.functions.GetFunction(token, argumentCount);
    }
}
