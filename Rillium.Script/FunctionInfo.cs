namespace Rillium.Script
{
    /// <summary>
    ///     A function callable from scripts. Exactly one of the delegates is set. Arguments
    ///     are passed as <see cref="double"/>, <see cref="string"/> or <see cref="bool"/>.
    /// </summary>
    internal sealed class FunctionInfo
    {
        public string Name { get; }
        public LiteralTypeId ReturnType { get; }
        public IReadOnlyList<LiteralTypeId> ArgumentTypes { get; }
        public Func<object[], object?>? Function { get; }
        public Func<object[], Task<object?>>? AsyncFunction { get; }

        private FunctionInfo(
            string name,
            LiteralTypeId returnType,
            Func<object[], object?>? function,
            Func<object[], Task<object?>>? asyncFunction,
            LiteralTypeId[] argumentTypes)
        {
            this.Name = name;
            this.ReturnType = returnType;
            this.Function = function;
            this.AsyncFunction = asyncFunction;
            this.ArgumentTypes = argumentTypes;
        }

        // Named methods because a lambda returning null would match both delegates.
        public static FunctionInfo Sync(
            string name,
            LiteralTypeId returnType,
            Func<object[], object?> function,
            params LiteralTypeId[] argumentTypes) =>
            new(name, returnType, function, asyncFunction: null, argumentTypes);

        public static FunctionInfo Async(
            string name,
            LiteralTypeId returnType,
            Func<object[], Task<object?>> asyncFunction,
            params LiteralTypeId[] argumentTypes) =>
            new(name, returnType, function: null, asyncFunction, argumentTypes);
    }
}
