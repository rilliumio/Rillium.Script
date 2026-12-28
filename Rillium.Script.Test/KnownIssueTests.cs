using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Rillium.Script.Test
{
    /// <summary>
    ///     Reproductions of confirmed bugs that are not fixed yet.
    ///     Remove the <see cref="IgnoreAttribute"/> as each one is fixed.
    /// </summary>
    [TestClass]
    public class KnownIssueTests
    {
        private const string ParserReason = "Known bug: needs the single precedence-based expression parser.";

        [DataTestMethod]
        [Ignore(ParserReason)]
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
        [Ignore(ParserReason)]
        [DataRow("-Abs(5);", -5)]
        [DataRow("1 + -Abs(5);", -4)]
        public void NegatedFunction(string source, int expected) =>
            source.ShouldEvaluateEqual(expected);

        [DataTestMethod]
        [Ignore("Known bug: a block stops parsing at the first unconsumed semicolon.")]
        [DataRow("var a = 0; var b = 0; if (1 == 1) { a = 5; b = 6; } b;", 6)]
        [DataRow("var a = 1; if (a == 1) { a++; a++; } a;", 3)]
        public void BlockWithMultipleStatements(string source, int expected) =>
            source.ShouldEvaluateEqual(expected);

        [TestMethod]
        [Ignore("Known bug: numbers are parsed with the current culture.")]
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

        [TestMethod]
        [Ignore("Known bug: only double-compatible function results are supported.")]
        public void CustomFunctionReturnTypes()
        {
            ScriptOptions options = new ScriptOptions()
                .AddFunction("text", () => "hi")
                .AddFunction("flag", () => true)
                .AddFunction("money", () => 1.5m);

            Assert.AreEqual("hi", Evaluator.Evaluate<string>("text();", options));
            Assert.AreEqual(true, Evaluator.Evaluate<bool>("flag();", options));
            Assert.AreEqual(1.5m, Evaluator.Evaluate<decimal>("money();", options));
        }

        [TestMethod]
        [Ignore("Known bug: the lexer reads past the end of the script.")]
        public void TrailingOperatorThrowsScriptException()
        {
            try
            {
                Evaluator.Run("1 +");
                Assert.Fail("Expected an exception.");
            }
            catch (ScriptException)
            {
                // SyntaxException is also acceptable.
            }
        }

        [TestMethod]
        [Ignore("Known bug: the bounds check allows an index equal to the array length.")]
        public void IndexEqualToLengthThrowsScriptException() =>
            Assert.ThrowsException<ScriptException>(() => Evaluator.Run("args[1];", 1));

        [TestMethod]
        [Ignore("Known bug: '**/' does not terminate a block comment.")]
        public void BlockCommentEndingWithDoubleStar() =>
            "/* x **/ 5;".ShouldEvaluateEqual(5);
    }
}
