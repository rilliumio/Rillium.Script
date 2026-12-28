using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rillium.Script.Exceptions;

namespace Rillium.Script.Test
{
    [TestClass]
    public class LexerTests
    {
        [DataTestMethod]
        [DataRow("1 +")]
        [DataRow("1 -")]
        [DataRow("1 *")]
        [DataRow("1 /")]
        [DataRow("1 <")]
        [DataRow("1 >")]
        [DataRow("1 ==")]
        [DataRow("var a =")]
        [DataRow("[")]
        [DataRow("!")]
        public void UnfinishedScriptThrowsSyntaxException(string source) =>
            Assert.ThrowsException<SyntaxException>(() => Evaluator.Compile(source));

        [DataTestMethod]
        [DataRow("/* x **/ 5;")]
        [DataRow("/***/ 5;")]
        [DataRow("/**/ 5;")]
        [DataRow("/* * / ** x */ 5;")]
        public void BlockCommentEnds(string source) => source.ShouldEvaluateEqual(5);

        [DataTestMethod]
        [DataRow("/*/ 5;")]
        [DataRow("/* 5; *")]
        [DataRow("/*")]
        public void UnterminatedBlockCommentThrows(string source) =>
            TestHelpers.ShouldThrowWithMessage<ScriptException>(source, "End-of-file found, '*/' expected.");

        [TestMethod]
        public void NewLineAfterStarInBlockCommentIsCounted() =>
            TestHelpers.ShouldThrowWithMessage<BadNameException>(
                "/*\n *\n */ b;", "Line 3. The name 'b' does not exist in the current context.");

        [TestMethod]
        public void ManyConsecutiveCommentsDoNotOverflowTheStack() =>
            (string.Concat(Enumerable.Repeat("// x\n/* y */", 100_000)) + "5;").ShouldEvaluateEqual(5);
    }
}
