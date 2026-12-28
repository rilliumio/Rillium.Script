using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Rillium.Script.Test
{
    [TestClass]
    public class VariableIsolationTests
    {
        [DataTestMethod]
        [DataRow("var s = 0; s++; s;", 1)]
        [DataRow("var s = 0; s--; s;", -1)]
        [DataRow("var s = 0; ++s; s;", 1)]
        [DataRow("var s = 0; --s; s;", -1)]
        [DataRow("var s = 0; ++s + 1;", 2)]
        [DataRow("var s = 0; --s + 1;", 0)]
        [DataRow("var k = 0; for (var i = 0; i < 3; i++) { k = k + 1; } k;", 3)]
        [DataRow("var a = [1, 2]; var b = a[0]; b++; a[0];", 1)]
        public async Task CompiledScriptRunsDoNotShareState(string source, int expected)
        {
            CompiledScript script = Evaluator.Compile(source);

            for (int run = 0; run < 3; run++)
            {
                Assert.AreEqual(expected, script.Evaluate<int>(), $"Sync run {run}.");
                Assert.AreEqual(expected, await script.EvaluateAsync<int>(), $"Async run {run}.");
            }
        }

        [DataTestMethod]
        [DataRow("b++;")]
        [DataRow("b--;")]
        [DataRow("++b;")]
        [DataRow("--b;")]
        public void ChangingCopyDoesNotChangeOriginal(string change) =>
            $"var a = 1; var b = a; {change} a;".ShouldEvaluateEqual(1);

        [TestMethod]
        public void ChangingOriginalDoesNotChangeCopy() =>
            "var a = 1; var b = a; a++; b;".ShouldEvaluateEqual(1);

        [TestMethod]
        public void PostIncrementDoesNotChangeEarlierOperand() =>
            "var a = 1; var c = a + a++; c;".ShouldEvaluateEqual(2);
    }
}
