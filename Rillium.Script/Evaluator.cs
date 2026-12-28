namespace Rillium.Script
{
    public static class Evaluator
    {
        public static CompiledScript Compile(string source) =>
            Compile(source, FunctionTable.Default, ScriptLimits.Default);

        public static CompiledScript Compile(string source, ScriptOptions options) =>
            Compile(source, new FunctionTable(options.CustomFunctions), options.Limits);

        private static CompiledScript Compile(string source, FunctionTable functions, ScriptLimits limits)
        {
            var parser = new Parser(new Lexer(source, functions), limits);
            return new CompiledScript(parser.BuildStatements(), functions, limits);
        }

        public static (object? output, string console) Run(string script, params object[]? args)
            => Compile(script).Run(args);

        public static (object? output, string console) Run(string script, ScriptOptions options, object[]? args = null)
            => Compile(script, options).Run(args);

        public static object? Run(string script, StreamWriter output, params object[]? args)
            => Compile(script).Run(output, args);

        /// <summary>
        ///     Evaluate a script that returns
        ///     a value.
        /// </summary>
        /// <typeparam name="T">Expected return type.</typeparam>
        /// <param name="source">The source script.</param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static T? Evaluate<T>(string source, params object[]? args)
            => Compile(source).Evaluate<T>(args);

        public static T? Evaluate<T>(string source, ScriptOptions options, object[]? args = null)
            => Compile(source, options).Evaluate<T>(args);

        public static async Task<T?> EvaluateAsync<T>(string source, params object[]? args)
            => await Compile(source).EvaluateAsync<T>(args);

        public static async Task<T?> EvaluateAsync<T>(string source, ScriptOptions options, object[]? args = null)
            => await Compile(source, options).EvaluateAsync<T>(args);

        public static async Task<(object? output, string console)> RunAsync(string script, params object[]? args)
            => await Compile(script).RunAsync(args);

        public static async Task<(object? output, string console)> RunAsync(string script, ScriptOptions options, object[]? args = null)
            => await Compile(script, options).RunAsync(args);
    }
}
