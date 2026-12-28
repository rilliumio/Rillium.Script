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
