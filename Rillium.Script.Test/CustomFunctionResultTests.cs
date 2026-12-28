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

        [TestMethod]
        public void NumericArgumentsAreCast()
        {
            ScriptOptions options = new ScriptOptions()
                .AddFunction("asInt", (int value) => value)
                .AddFunction("asLong", (long value) => value)
                .AddFunction("asShort", (short value) => value)
                .AddFunction("asByte", (byte value) => value)
                .AddFunction("asFloat", (float value) => value)
                .AddFunction("asDecimal", (decimal value, int digits) => Math.Round(value, digits));

            Assert.AreEqual(4, Evaluator.Evaluate<int>(
                "asInt(1.9) + asLong(1.9) + asShort(1.9) + asByte(1.9);", options));
            Assert.AreEqual(1.5, Evaluator.Evaluate<double>("asFloat(1.5);", options));
            Assert.AreEqual(1.3m, Evaluator.Evaluate<decimal>("asDecimal(1.26, 1);", options));
        }

        [TestMethod]
        public void NullStringCanBePassedToFunction()
        {
            ScriptOptions options = new ScriptOptions()
                .AddFunction("nothing", () => (string)null!)
                .AddFunction("isNull", (string value) => value == null);

            Assert.AreEqual(true, Evaluator.Evaluate<bool>("isNull(nothing());", options));
        }
    }
}
