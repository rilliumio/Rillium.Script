using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rillium.Script.Exceptions;

namespace Rillium.Script.Test
{
    [TestClass]
    public class ExpressionParserTests
    {
        [DataTestMethod]
        [DataRow("var a = 10; a - 3 - 2;", 5)]
        [DataRow("var a = 2; a * 3 + 1;", 7)]
        [DataRow("var a = 8; a / 2 / 2;", 2)]
        [DataRow("var a = 5; a % 2;", 1)]
        [DataRow("Abs(2) * 3 + 1;", 7)]
        [DataRow("var x = (1 + 2) * 3 + 1; x;", 10)]
        [DataRow("1 + 2 == 1 + 2;", 1)]
        public void OperatorPrecedence(string source, int expected) =>
            source.ShouldEvaluateEqual(expected);

        [DataTestMethod]
        [DataRow("-Abs(5);", -5)]
        [DataRow("1 + -Abs(5);", -4)]
        public void NegatedFunction(string source, int expected) =>
            source.ShouldEvaluateEqual(expected);

        [DataTestMethod]
        [DataRow("var a = 0; var b = 0; if (1 == 1) { a = 5; b = 6; } b;", 6)]
        [DataRow("var a = 1; if (a == 1) { a++; a++; } a;", 3)]
        public void BlockWithMultipleStatements(string source, int expected) =>
            source.ShouldEvaluateEqual(expected);

        [TestMethod]
        public void NumbersIgnoreCurrentCulture()
        {
            CultureInfo original = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("de-DE");
                "1.5 + 1;".ShouldEvaluateEqual(2.5);
            }
            finally
            {
                CultureInfo.CurrentCulture = original;
            }
        }

        [DataTestMethod]
        [DataRow("var a = 2; var b = 3; a + b * 4 - 1;", 13)]
        [DataRow("var a = 2; (a + 1) * -a;", -6)]
        [DataRow("var a = 2; -a * 3 + 1;", -5)]
        [DataRow("- -5;", 5)]
        [DataRow("var a = 7; a - 2 * 3 == 1 ? 10 : 20;", 10)]
        [DataRow("var a = 2; a + 1 < a * 2 == 1;", 1)]
        [DataRow("0 ? 1 : 0 ? 2 : 3;", 3)]
        [DataRow("1 ? 0 ? 1 : 2 : 3;", 2)]
        [DataRow("var a = 1; a == 1 ? a + 1 : a - 1;", 2)]
        [DataRow("Max(1 + 2 * 3, 4) - 1;", 6)]
        [DataRow("var a = [1, -2, (3)]; a[1 + 1] * 2 + a[1];", 4)]
        [DataRow("var a = [1, 2]; a.Sum() * 2 + 1;", 7)]
        [DataRow("var a = [1, 2]; a.Length", 2)]
        [DataRow("var a = [1, 2]; (a.Length) + 1", 3)]
        [DataRow("var s = 'x'; if (s == 'x') { 1; } else { 2; }", 1)]
        [DataRow("if (false) { 1; } else { 2; 3 }", 3)]
        public void ExpressionsFollowCSharpRules(string source, int expected) =>
            source.ShouldEvaluateEqual(expected);

        [TestMethod]
        public void ArrayVariableAtEndOfScript() =>
            CollectionAssert.AreEqual(new[] { 1, 2 }, Evaluator.Evaluate<int[]>("var a = [1, 2]; a"));

        [DataTestMethod]
        [DataRow("var a = 1; a + missing + 2;")]
        [DataRow("1 + missing + 2;")]
        [DataRow("missing + 2;")]
        public void MissingOperandThrows(string source) =>
            TestHelpers.ShouldThrowWithMessage<BadNameException>(
                source, "Line 1. The name 'missing' does not exist in the current context.");

        [TestMethod]
        public void UnknownFunctionThrowsWhenCompiled() =>
            Assert.AreEqual(
                "Line 1. The name 'foo' does not exist in the current context.",
                Assert.ThrowsException<BadNameException>(() => Evaluator.Compile("1 + foo(2);")).Message);

        [DataTestMethod]
        [DataRow("-true;", "Line 1. Operator '-' cannot be applied to 'True'.")]
        [DataRow("var x = -'a';", "Line 1. Operator '-' cannot be applied to 'String'.")]
        [DataRow("var x = 1 + * 2;", "Line 1. Invalid token 'Star' found when expecting an expression.")]
        [DataRow("var a; var b; a = b = 3;", "Line 1. Invalid token 'Equal' found when expecting ';'.")]
        [DataRow("var a; ++a = 3;", "Line 1. Invalid token 'Equal' found when expecting ';'.")]
        [DataRow("var a; a 2;", "Line 1. Invalid token 'Number' found when expecting ';'.")]
        [DataRow("var a = 1 a;", "Line 1. Invalid token 'Identifier' found when expecting ';'.")]
        [DataRow("var a = 1;\na = 2 return a;", "Line 2. Invalid token 'Return' found when expecting ';'.")]
        [DataRow("{ 1 2 }", "Line 1. Invalid token 'Number' found when expecting ';'.")]
        [DataRow("{ 1; ", "Line 1. Invalid token 'Eof' found when expecting 'RightBrace'.")]
        [DataRow("1; }", "Line 1. Invalid token 'RightBrace' found when expecting an expression.")]
        [DataRow("return;", "Line 1. Invalid token 'Semicolon' found when expecting an expression.")]
        [DataRow("Max(1 2);", "Line 1. Invalid token 'Number' found when expecting 'Comma'.")]
        [DataRow("Max(, 1);", "Line 1. Invalid token 'Comma' found when expecting an expression.")]
        [DataRow("for (var i = 0;; i++) { }", "Line 1. Invalid token 'Semicolon' found when expecting an expression.")]
        [DataRow("for (var i = 0; i < 1;; i++) { }", "Line 1. Invalid token 'Semicolon' found when expecting an expression.")]
        [DataRow("for ({ 1; }; 0; 1) { }", "Line 1. Invalid token 'LeftBrace' found when expecting an expression.")]
        [DataRow("var a = [1]; a.Foo();", "Line 1. Unknown array member 'Foo'.")]
        [DataRow("var b = 1; var a = [b];", "Line 1. Invalid token 'Identifier' found when expecting a literal array element.")]
        [DataRow("var a = [1.2.3];", "Line 1. Syntax error. Invalid number.")]
        public void InvalidSyntaxThrows(string source, string expectedMessage) =>
            TestHelpers.ShouldThrowWithMessage<SyntaxException>(source, expectedMessage);
    }
}
