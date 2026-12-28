using System.Globalization;
using Rillium.Script.Expressions;
using Rillium.Script.Statements;

namespace Rillium.Script
{
    public class CompiledScript
    {
        private readonly BlockStatement body;
        private readonly FunctionTable functions;

        internal CompiledScript(List<Statement> statements, FunctionTable functions)
        {
            this.body = new BlockStatement(statements);
            this.functions = functions;
        }

        public T? Evaluate<T>(params object[]? args)
        {
            var (result, console) = this.Run(args);
            return ConvertResult<T>(result);
        }

        public async Task<T?> EvaluateAsync<T>(params object[]? args)
        {
            var (result, console) = await this.RunAsync(args);
            return ConvertResult<T>(result);
        }

        public (object? output, string console) Run(params object[]? args)
        {
            using var memoryStream = new MemoryStream();
            using var streamWriter = new StreamWriter(memoryStream);

            var output = this.Run(streamWriter, args);

            memoryStream.Seek(0, SeekOrigin.Begin);

            using var streamReader = new StreamReader(memoryStream);

            return (output, streamReader.ReadToEnd());
        }

        public async Task<(object? output, string console)> RunAsync(params object[]? args)
        {
            using var memoryStream = new MemoryStream();
            using var streamWriter = new StreamWriter(memoryStream);

            var output = await this.RunAsync(streamWriter, args);

            memoryStream.Seek(0, SeekOrigin.Begin);

            using var streamReader = new StreamReader(memoryStream);

            return (output, streamReader.ReadToEnd());
        }

        public object? Run(StreamWriter output, params object[]? args)
        {
            var scope = this.CreateScope(args);
            var returned = this.body.Execute(scope);
            output.Flush();

            return GetOutput(returned, scope);
        }

        public async Task<object?> RunAsync(StreamWriter output, params object[]? args)
        {
            var scope = this.CreateScope(args);
            var returned = await this.body.ExecuteAsync(scope);
            output.Flush();

            return GetOutput(returned, scope);
        }

        private Scope CreateScope(object[]? args)
        {
            var scope = new Scope(this.functions);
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
                null => throw new ArgumentException($"Could not convert null output to type '{typeT.Name}'"),
                List<object?> list when typeT.IsArray => (T)(object)ConvertArray(list, typeT.GetElementType()!),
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

        private static object ConvertElement(object? element, Type type)
        {
            if (type.IsInstanceOfType(element)) { return element!; }

            if (element is List<object?> list && type.IsArray)
            {
                return ConvertArray(list, type.GetElementType()!);
            }

            if (element is double d)
            {
                // Fractions are truncated.
                if (type == typeof(int)) { return (int)d; }
                if (type == typeof(long)) { return (long)d; }
                if (type == typeof(short)) { return (short)d; }
                if (type == typeof(byte)) { return (byte)d; }
                if (type == typeof(float)) { return (float)d; }
                if (type == typeof(decimal)) { return (decimal)d; }
            }

            throw new ArgumentException(
                $"Could not convert array element type '{element?.GetType().Name ?? "null"}' to type '{type.Name}'");
        }
    }
}
