using System.Globalization;
using Rillium.Script.Expressions;
using Rillium.Script.Statements;

namespace Rillium.Script
{
    public class CompiledScript
    {
        private readonly BlockStatement body;
        private readonly FunctionTable functions;
        private readonly ScriptLimits limits;

        internal CompiledScript(List<Statement> statements, FunctionTable functions, ScriptLimits limits)
        {
            this.body = new BlockStatement(statements);
            this.functions = functions;
            this.limits = limits;
        }

        public T? Evaluate<T>(params object[]? args) =>
            ConvertResult<T>(this.Execute(args));

        public async Task<T?> EvaluateAsync<T>(params object[]? args) =>
            ConvertResult<T>(await this.ExecuteAsync(args));

        /// <summary>
        ///     Runs the script. Scripts cannot write to the console, so its text is always empty.
        /// </summary>
        public (object? output, string console) Run(params object[]? args) =>
            (this.Execute(args), string.Empty);

        /// <inheritdoc cref="Run(object[])"/>
        public async Task<(object? output, string console)> RunAsync(params object[]? args) =>
            (await this.ExecuteAsync(args), string.Empty);

        public object? Run(StreamWriter output, params object[]? args)
        {
            var result = this.Execute(args);
            output.Flush();
            return result;
        }

        public async Task<object?> RunAsync(StreamWriter output, params object[]? args)
        {
            var result = await this.ExecuteAsync(args);
            output.Flush();
            return result;
        }

        private object? Execute(object[]? args)
        {
            var scope = this.CreateScope(args);
            return GetOutput(this.body.Execute(scope), scope);
        }

        private async Task<object?> ExecuteAsync(object[]? args)
        {
            var scope = this.CreateScope(args);
            return GetOutput(await this.body.ExecuteAsync(scope), scope);
        }

        private Scope CreateScope(object[]? args)
        {
            var scope = new Scope(this.functions, this.limits);
            scope.InitializeScopeArguments(args);
            return scope;
        }

        // Without a return statement the output is the value of the last expression statement.
        private static object? GetOutput(Expression? returned, Scope scope)
        {
            if (returned != null) { return returned.ToOutput(scope); }

            return scope.TryGet(Constants.OutputValueKey, out var value) ? value : null;
        }

        private static T? ConvertResult<T>(object? result)
        {
            if (result is T t) { return t; }
            var typeT = typeof(T);

            return result switch
            {
                null when default(T) is null => default,
                null => throw new ArgumentException($"Could not convert null output to type '{typeT.Name}'"),
                List<object?> list when typeT.IsArray => (T)(object)ConvertArray(list, typeT.GetElementType()!),
                double number when typeT == typeof(decimal) => (T)NumberConverter.Cast(number, typeT)!,
                IConvertible => (T)Convert.ChangeType(result, typeT, CultureInfo.InvariantCulture),
                _ => throw new ArgumentException(
                    $"Could not convert output type '{result.GetType().Name}' to type '{typeT.Name}'"),
            };
        }

        private static Array ConvertArray(List<object?> list, Type elementType)
        {
            var array = Array.CreateInstance(elementType, list.Count);
            for (var i = 0; i < list.Count; i++)
            {
                array.SetValue(ConvertElement(list[i], elementType), i);
            }

            return array;
        }

        private static object? ConvertElement(object? element, Type type)
        {
            if (type.IsInstanceOfType(element)) { return element; }
            if (element == null && !type.IsValueType) { return null; }

            if (element is List<object?> list && type.IsArray)
            {
                return ConvertArray(list, type.GetElementType()!);
            }

            if (element is double number && NumberConverter.Cast(number, type) is object converted)
            {
                return converted;
            }

            throw new ArgumentException(
                $"Could not convert array element type '{element?.GetType().Name ?? "null"}' to type '{type.Name}'");
        }
    }
}
