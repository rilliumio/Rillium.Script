using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rillium.Script.Exceptions;

namespace Rillium.Script.Test
{
    /// <summary>
    ///     Values that cannot be converted must throw. These scripts previously never returned.
    /// </summary>
    [TestClass]
    public class InvalidConversionTests
    {
        private const int TimeoutMilliseconds = 5000;
        private const string MissingMessage = "Line 1. The name 'missing' does not exist in the current context.";
        private const string UnassignedMessage = "Line 1. Use of unassigned local variable 'u'.";

        [DataTestMethod]
        [Timeout(TimeoutMilliseconds)]
        [DataRow("if (missing) { 1; }")]
        [DataRow("missing ? 1 : 2;")]
        [DataRow("for (var i = 0; missing; i++) { 1; }")]
        [DataRow("Abs(missing);")]
        [DataRow("isSet(missing);")]
        public async Task MissingVariableThrows(string source) =>
            await ShouldThrowAsync<BadNameException>(source, MissingMessage);

        [DataTestMethod]
        [Timeout(TimeoutMilliseconds)]
        [DataRow("var u; if (u) { 1; }")]
        [DataRow("var u; u ? 1 : 2;")]
        [DataRow("var u; for (var i = 0; u; i++) { 1; }")]
        [DataRow("var u; Abs(u);")]
        public async Task UnassignedVariableThrows(string source) =>
            await ShouldThrowAsync<ScriptException>(source, UnassignedMessage);

        [DataTestMethod]
        [Timeout(TimeoutMilliseconds)]
        [DataRow("var s = 'abc'; if (s) { 1; }", "Line 1. Cannot convert type String to bool.")]
        [DataRow("'abc' ? 1 : 2;", "Line 1. Cannot convert type String to bool.")]
        [DataRow("Abs(true);", "Line 1. Cannot convert type Bool to double.")]
        [DataRow("var s = 'abc';\nAbs(s);", "Line 2. Cannot convert type String to double.")]
        [DataRow("var a = [1, 2]; if (a) { 1; }", "Line 1. Cannot convert expression to bool.")]
        [DataRow("var a = [1, 2]; Abs(a);", "Line 1. Cannot convert expression to double.")]
        [DataRow("if (nothing()) { 1; }", "Line 1. Cannot convert type Null to bool.")]
        [DataRow("Abs(nothing());", "Line 1. Cannot convert type Null to double.")]
        public async Task WrongTypeThrows(string source, string expectedMessage) =>
            await ShouldThrowAsync<ScriptException>(source, expectedMessage);

        [TestMethod]
        [Timeout(TimeoutMilliseconds)]
        public void ConditionIsEvaluatedOnce()
        {
            int calls = 0;
            ScriptOptions options = new ScriptOptions().AddAction("count", () => { calls++; });

            Assert.ThrowsException<ScriptException>(() => Evaluator.Run("if (count()) { 1; }", options));
            Assert.AreEqual(1, calls);
        }

        private static async Task ShouldThrowAsync<T>(string source, string expectedMessage)
            where T : Exception
        {
            ScriptOptions options = new ScriptOptions()
                .AddAction("nothing", () => { })
                .AddAction("isSet", (bool _) => { });

            // Yield so that MSTest can apply the timeout if the evaluation never returns.
            await Task.Yield();

            T sync = Assert.ThrowsException<T>(() => Evaluator.Run(source, options));
            Assert.AreEqual(expectedMessage, sync.Message);

            T async = await Assert.ThrowsExceptionAsync<T>(() => Evaluator.RunAsync(source, options));
            Assert.AreEqual(expectedMessage, async.Message);
        }
    }
}
