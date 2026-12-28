using Rillium.Script.Exceptions;

namespace Rillium.Script
{
    /// <summary>
    ///     The functions available to a script. Tables never change after construction,
    ///     so the built-in functions are shared by all scripts.
    /// </summary>
    internal class FunctionTable
    {
        public static readonly FunctionTable Default = new(FunctionHelpers.DefaultFunctions(), fallback: null);

        private readonly Dictionary<string, Dictionary<int, FunctionInfo>> functions = new();
        private readonly FunctionTable? fallback;

        /// <summary>
        ///     Initialize with custom functions, which take precedence over the built-in functions.
        /// </summary>
        public FunctionTable(IEnumerable<FunctionInfo> customFunctions)
            : this(customFunctions, Default)
        {
        }

        private FunctionTable(IEnumerable<FunctionInfo> functions, FunctionTable? fallback)
        {
            this.fallback = fallback;

            foreach (var function in functions)
            {
                if (!this.functions.TryGetValue(function.Name, out var overloads))
                {
                    overloads = new Dictionary<int, FunctionInfo>();
                    this.functions.Add(function.Name, overloads);
                }

                overloads[function.ArgumentTypes.Count] = function;
            }
        }

        public bool Contains(string name) =>
            this.functions.ContainsKey(name) || (this.fallback?.Contains(name) ?? false);

        public FunctionInfo GetFunction(Token token, int argumentCount)
        {
            var name = token.Value!;
            if (this.Find(name, argumentCount) is FunctionInfo function) { return function; }

            throw this.Contains(name)
                ? new ScriptException(
                    token.AtLine($"No overload of function '{name}' that takes {argumentCount} arguments."))
                : new BadNameException(token.AtLine($"Unknown function name '{name}'."));
        }

        private FunctionInfo? Find(string name, int argumentCount) =>
            this.functions.TryGetValue(name, out var overloads)
            && overloads.TryGetValue(argumentCount, out var function)
                ? function
                : this.fallback?.Find(name, argumentCount);
    }
}
