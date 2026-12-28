using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rillium.Script.Exceptions;

namespace Rillium.Script.Test
{
    [TestClass]
    public class ArrayElementTests
    {
        [DataTestMethod]
        [DataRow("var b = 1; var a = [b, b + 1, -b, Abs(-4)]; a.Sum();", 6)]
        [DataRow("var b = 1; var a = [b, (b)]; b = 5; a.Sum();", 2)]
        [DataRow("var b = 1; var a = [b++, b++]; a[1]; a[1] * 10 + b;", 23)]
        [DataRow("var a = [(1 + 2)]; a[0] * 2;", 6)]
        [DataRow("var a = [1 == 1 ? 7 : 8]; a[0];", 7)]
        [DataRow("var a = [[1, 2], [3]]; var row = a[0]; row[1];", 2)]
        [DataRow("var a = [1, 2]; var b = (a); b[1];", 2)]
        [DataRow("var t = 0; for (var i = 0; i < 3; i++) { var a = [i, 1]; t = t + a.Sum(); } t;", 6)]
        public async Task ElementsAreEvaluatedWhenArrayIsCreated(string source, int expected)
        {
            CompiledScript script = Evaluator.Compile(source);
            for (int run = 0; run < 2; run++)
            {
                Assert.AreEqual(expected, script.Evaluate<int>());
                Assert.AreEqual(expected, await script.EvaluateAsync<int>());
            }
        }

        [TestMethod]
        public void MissingElementThrows() =>
            TestHelpers.ShouldThrowWithMessage<BadNameException>(
                "var a = [1, missing];", "Line 1. The name 'missing' does not exist in the current context.");

        [TestMethod]
        public void UnassignedElementThrows() =>
            TestHelpers.ShouldThrowWithMessage<ScriptException>(
                "var u; var a = [u];", "Line 1. Use of unassigned local variable 'u'.");

        [TestMethod]
        public async Task AsyncFunctionAsElementAndIndex()
        {
            ScriptOptions options = new ScriptOptions().AddFunctionAsync("one", async () =>
            {
                await Task.Yield();
                return 1;
            });

            Assert.AreEqual(9, await Evaluator.EvaluateAsync<int>("var a = [one(), 9]; a[one()];", options));
        }

        [DataTestMethod]
        [DataRow("args[1];")]
        [DataRow("args[2];")]
        public void IndexOutsideArrayThrows(string source) =>
            TestHelpers.ShouldThrowWithMessage<ScriptException>(
                "Line 1. Index was outside the bounds of the array.", () => Evaluator.Run(source, 1).output);

        [DataTestMethod]
        [DataRow("0 / 0")]
        [DataRow("1 / 0")]
        [DataRow("-1 / 0")]
        public void IndexThatIsNotFiniteThrows(string index)
        {
            ScriptException exception = Assert.ThrowsException<ScriptException>(
                () => Evaluator.Run($"var a = [7, 8]; a[{index}];"));
            Assert.AreEqual("Line 1. Invalid array index value.", exception.Message);
        }

        [DataTestMethod]
        [DataRow("Sum")]
        [DataRow("Min")]
        [DataRow("Max")]
        [DataRow("Average")]
        public void AggregateOfActionResultThrowsScriptException(string member)
        {
            ScriptOptions options = new ScriptOptions().AddAction("act", () => { });
            ScriptException exception = Assert.ThrowsException<ScriptException>(
                () => Evaluator.Run($"var a = [act(), 1]; a.{member}();", options));
            Assert.AreEqual("Line 1. Could not perform aggregate on non numeric array.", exception.Message);
        }
    }
}
