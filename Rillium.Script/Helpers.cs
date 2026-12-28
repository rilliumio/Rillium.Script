using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Rillium.Script.Exceptions;
using Rillium.Script.Expressions;

namespace Rillium.Script
{
    internal static class Helpers
    {
        public static LiteralExpression BuildLiteralExpression(this Token token)
        {
            var typeId = Convert(token.Id);
            return new LiteralExpression(
                token,
                new LiteralValue()
                {
                    TypeId = typeId,
                    Value = typeId == LiteralTypeId.Bool ? token.Id == TokenId.True : token.Value,
                });
        }

        public static LiteralExpression BuildLiteralExpression(this Token token, LiteralTypeId id, object? v)
        {
            return new LiteralExpression(token, new LiteralValue() { TypeId = id, Value = v });
        }

        private static LiteralTypeId Convert(TokenId tokenId)
        {
            return tokenId switch
            {
                TokenId.True or TokenId.False => LiteralTypeId.Bool,
                TokenId.Number => LiteralTypeId.Number,
                TokenId.String => LiteralTypeId.String,
                _ => throw new ArgumentException(
                                    $"Invalid token {tokenId}. Cannot " +
                                    $"convert to {nameof(LiteralTypeId)}."),
            };
        }

        public static bool EvaluateToBool(this Expression ex, Scope scope) =>
            ex.Evaluate(scope).ConvertToBool(ex.Token, scope);

        public static async Task<bool> EvaluateToBoolAsync(this Expression ex, Scope scope) =>
            (await ex.EvaluateAsync(scope)).ConvertToBool(ex.Token, scope);

        public static object EvaluateToType(this Expression ex, LiteralTypeId literalTypeId, Scope scope) =>
            ex.Evaluate(scope).ConvertToType(literalTypeId, ex.Token, scope);

        /// <summary>
        ///     Converts an already evaluated expression to the value of the requested type.
        /// </summary>
        /// <param name="evaluated">The evaluated expression.</param>
        /// <param name="literalTypeId">The requested type.</param>
        /// <param name="source">Token of the expression before evaluation, used for error reporting.</param>
        /// <param name="scope">The scope.</param>
        public static object ConvertToType(
            this Expression evaluated, LiteralTypeId literalTypeId, Token source, Scope scope)
        {
            switch (literalTypeId)
            {
                case LiteralTypeId.Number:
                    return evaluated is NumberExpression ne
                        ? ne.Value
                        : throw ConversionException(evaluated, "double", source, scope);
                case LiteralTypeId.String:
                    return evaluated is LiteralExpression le && le.Value.TypeId == LiteralTypeId.String
                        ? (string)le.Value.Value!
                        : throw new ScriptException($"Line {source.Line + 1}. Cannot convert expression to string.");
                case LiteralTypeId.Bool:
                    return evaluated.ConvertToBool(source, scope);
                default: throw new NotImplementedException($"Expression conversion to {nameof(literalTypeId)} '{literalTypeId}' not implemented.");
            }
        }

        private static bool ConvertToBool(this Expression evaluated, Token source, Scope scope)
        {
            if (evaluated is LiteralExpression le && le.Value.TypeId == LiteralTypeId.Bool)
            {
                return le.Value.Value is true;
            }

            return evaluated is NumberExpression ne
                ? ne.Value != 0
                : throw ConversionException(evaluated, "bool", source, scope);
        }

        /// <summary>
        ///     Throws if an evaluated expression is a missing or unassigned variable.
        /// </summary>
        public static Expression ShouldHaveValue(this Expression evaluated, Token source, Scope scope)
        {
            object? value = evaluated;

            // An identifier evaluates to itself when it has no usable value.
            if (evaluated is IdentifierExpression identifier && !scope.TryGet(identifier.Name, out value))
            {
                source.ThrowScriptException<BadNameException>(
                    string.Format(Constants.ExceptionMessages.NameDoesNotExist, identifier.Name));
            }

            if (value is LiteralExpression literal) { literal.ShouldNotBeUnassigned(); }

            return evaluated;
        }

        private static ScriptException ConversionException(
            Expression evaluated, string typeName, Token source, Scope scope)
        {
            return evaluated.ShouldHaveValue(source, scope) is LiteralExpression le
                ? new ScriptException($"Line {source.Line + 1}. Cannot convert type {le.Value.TypeId} to {typeName}.")
                : new ScriptException($"Line {source.Line + 1}. Cannot convert expression to {typeName}.");
        }

        /// <summary>
        ///     Converts an evaluated expression to the value given to the caller of the script.
        /// </summary>
        public static object? ToOutput(this Expression evaluated, Scope scope) =>
            evaluated.ShouldHaveValue(evaluated.Token, scope) switch
            {
                NumberExpression number => number.Value,
                LiteralExpression literal => literal.Value.Value,
                ArrayExpression array => array.Value.ConvertAll(element => element.ToOutput(scope)),
                _ => throw new ScriptException(
                    $"Line {evaluated.Token.Line + 1}. " +
                    $"Expression type {evaluated.GetType().Name} not handled."),
            };

        public static void InitializeScopeArguments(this Scope scope, object[]? args)
        {
            if (args == null) { return; }

            var token = new Token(TokenId.Identifier, Constants.EntryArgumentParameterName, 0);
            scope.Set(
                Constants.EntryArgumentParameterName,
                new ArrayExpression(token, ToArrayExpression(args)));
        }

        private static List<Expression> ToArrayExpression(object[] args)
        {
            args.ShouldNotBeNull();
            return args.Select(x => LiteralArgToExpression(x)).ToList();
        }

        private static Expression LiteralArgToExpression(object arg)
        {
            if (arg is bool b) { return BuildLiteralExpression(new Token(b ? TokenId.True : TokenId.False, null, 0), LiteralTypeId.Bool, b); }

            if (arg is byte bt) { return new NumberExpression(new Token(TokenId.Number, null, 0), bt); }

            if (arg is int i) { return new NumberExpression(new Token(TokenId.Number, null, 0), i); }
            if (arg is short s) { return new NumberExpression(new Token(TokenId.Number, null, 0), s); }
            if (arg is double d) { return new NumberExpression(new Token(TokenId.Number, null, 0), d); }
            if (arg is long l) { return new NumberExpression(new Token(TokenId.Number, null, 0), l); }
            if (arg is decimal dec) { return new NumberExpression(new Token(TokenId.Number, null, 0), (double)dec); }

            if (arg is string str) { return BuildLiteralExpression(new Token(TokenId.String, null, 0), LiteralTypeId.String, str); }

            throw new ArgumentException($"Argument type of '{arg.GetType().Name}' not supported.");
        }

        public static void ShouldNotBeNull(
            [NotNull] this object? value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
        {
            if (value == null)
            {
                throw new NullReferenceException($"'{paramName}' should not be null.");
            }
        }
    }
}
