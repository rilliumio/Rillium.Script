using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Rillium.Script.Test
{
    [TestClass]
    public class CustomFunctionResultTests
    {
        private static readonly ScriptOptions Options = new ScriptOptions()
            .AddFunction("text", () => "hi")
            .AddFunction("flag", () => true)
            .AddFunction("money", () => 1.5m)
            .AddFunction("whole", (long value) => value + 1)
            .AddFunctionAsync("textAsync", () => Task.FromResult("hi"))
            .AddFunctionAsync("flagAsync", () => Task.FromResult(true))
            .AddFunctionAsync("moneyAsync", () => Task.FromResult(1.5m))
            .AddFunctionAsync("wholeAsync", (long value) => Task.FromResult(value + 1));

        [TestMethod]
        public void SyncResults()
        {
            Assert.AreEqual("hi", Evaluator.Evaluate<string>("text();", Options));
            Assert.AreEqual(true, Evaluator.Evaluate<bool>("flag();", Options));
            Assert.AreEqual(1.5m, Evaluator.Evaluate<decimal>("money();", Options));
            Assert.AreEqual(4L, Evaluator.Evaluate<long>("whole(3);", Options));
        }

        [TestMethod]
        public async Task AsyncResults()
        {
            Assert.AreEqual("hi", await Evaluator.EvaluateAsync<string>("textAsync();", Options));
            Assert.AreEqual(true, await Evaluator.EvaluateAsync<bool>("flagAsync();", Options));
            Assert.AreEqual(1.5m, await Evaluator.EvaluateAsync<decimal>("moneyAsync();", Options));
            Assert.AreEqual(4L, await Evaluator.EvaluateAsync<long>("wholeAsync(3);", Options));
        }

        [TestMethod]
        public void ResultsWorkInExpressions() =>
            Assert.AreEqual(3, Evaluator.Evaluate<int>(
                "if (flag()) { text() == 'hi' ? money() * 2 : 0; }", Options));
    }
}
