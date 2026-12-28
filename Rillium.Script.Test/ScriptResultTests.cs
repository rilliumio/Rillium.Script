using System.Collections;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rillium.Script.Exceptions;

namespace Rillium.Script.Test
{
    [TestClass]
    public class ScriptResultTests
    {
        /// <summary>
        ///     Runs a value as the last expression and through every kind of return.
        /// </summary>
        private static IEnumerable<string> Variants(string value) => new[]
        {
            $"{value};",
            $"var v = {value}; v;",
            $"return {value};",
            $"var v = {value}; return v;",
            $"if (true) {{ return {value}; }} 0;",
            $"if (false) {{ 0; }} else {{ {{ return {value}; }} }} 0;",
            $"for (var i = 0; i < 3; i++) {{ if (i == 1) {{ return {value}; }} }} 0;",
        };

        private static async Task ShouldRunAsync(string value, object expected)
        {
            foreach (string source in Variants(value))
            {
                AssertSame(expected, Evaluator.Run(source).output, source);
                AssertSame(expected, (await Evaluator.RunAsync(source)).output, source);
            }
        }

        private static async Task ShouldEvaluateAsync<T>(string value, T expected)
        {
            foreach (string source in Variants(value))
            {
                AssertSame(expected, Evaluator.Evaluate<T>(source), source);
                AssertSame(expected, await Evaluator.EvaluateAsync<T>(source), source);
            }
        }

        private static void AssertSame(object? expected, object? actual, string source)
        {
            if (expected is ICollection expectedItems)
            {
                Assert.AreEqual(expected.GetType(), actual?.GetType(), source);
                CollectionAssert.AreEqual(expectedItems, (ICollection)actual!, source);
                return;
            }

            Assert.AreEqual(expected, actual, source);
        }

        [TestMethod]
        public async Task RunReturnsPlainValues()
        {
            await ShouldRunAsync("5", 5.0);
            await ShouldRunAsync("'x'", "x");
            await ShouldRunAsync("true", true);
            await ShouldRunAsync("[1, 2]", new List<object> { 1.0, 2.0 });
            await ShouldRunAsync("['x', true, 3]", new List<object> { "x", true, 3.0 });
        }

        [TestMethod]
        public async Task EvaluateConvertsValues()
        {
            await ShouldEvaluateAsync("5", 5);
            await ShouldEvaluateAsync("1.5", 1.5m);
            await ShouldEvaluateAsync("1.5", "1.5");
            await ShouldEvaluateAsync("'12'", 12);
            await ShouldEvaluateAsync("true", true);
        }

        [TestMethod]
        public async Task EvaluateConvertsArrays()
        {
            await ShouldEvaluateAsync("[1.9, 2]", new[] { 1, 2 });
            await ShouldEvaluateAsync("[1.9, 2]", new[] { 1L, 2L });
            await ShouldEvaluateAsync("[1.9, 2]", new short[] { 1, 2 });
            await ShouldEvaluateAsync("[1.9, 2]", new byte[] { 1, 2 });
            await ShouldEvaluateAsync("[1.5, 2]", new[] { 1.5, 2 });
            await ShouldEvaluateAsync("[1.5, 2]", new[] { 1.5f, 2f });
            await ShouldEvaluateAsync("[1.5, 2]", new[] { 1.5m, 2m });
            await ShouldEvaluateAsync("['x', 'y']", new[] { "x", "y" });
            await ShouldEvaluateAsync("[true, false]", new[] { true, false });
            await ShouldEvaluateAsync("['x', 1]", new object[] { "x", 1.0 });
        }

        [TestMethod]
        public void EvaluateConvertsNestedArrays()
        {
            int[][] result = Evaluator.Evaluate<int[][]>("return [[1, 2], [3]];")!;

            Assert.AreEqual(2, result.Length);
            CollectionAssert.AreEqual(new[] { 1, 2 }, result[0]);
            CollectionAssert.AreEqual(new[] { 3 }, result[1]);
        }

        [DataTestMethod]
        [DataRow("return ['x'];")]
        [DataRow("return [[1]];")]
        public void InvalidArrayElementConversionThrows(string source) =>
            Assert.ThrowsException<ArgumentException>(() => Evaluator.Evaluate<int[]>(source));

        [TestMethod]
        public void ArrayToScalarThrows() =>
            Assert.ThrowsException<ArgumentException>(() => Evaluator.Evaluate<int>("return [1];"));

        [TestMethod]
        public void ReturnStopsExecution()
        {
            int calls = 0;
            ScriptOptions options = new ScriptOptions().AddAction("count", () => { calls++; });

            Assert.AreEqual(0, Evaluator.Evaluate<int>(
                "for (var i = 0; i < 5; i++) { return i; count(); } count();", options));
            Assert.AreEqual(0, calls);
        }

        [TestMethod]
        public void ReturningMissingVariableThrows() =>
            TestHelpers.ShouldThrowWithMessage<BadNameException>(
                "return (missing);", "Line 1. The name 'missing' does not exist in the current context.");

        [TestMethod]
        public void DecimalResultsHaveNoBinaryError()
        {
            Assert.AreEqual("1.3", Text(Evaluator.Evaluate<decimal>("1.3;")));
            Assert.AreEqual("0.3", Text(Evaluator.Evaluate<decimal>("0.1 + 0.2;")));
            Assert.AreEqual("-1234567.89", Text(Evaluator.Evaluate<decimal>("-1234567.89;")));
            Assert.AreEqual("0", Text(Evaluator.Evaluate<decimal>("0;")));
            Assert.AreEqual("100", Text(Evaluator.Evaluate<decimal>("100;")));
            Assert.AreEqual("1.3", Text(Evaluator.Evaluate<decimal[]>("[1.3];")![0]));

            ScriptOptions options = new ScriptOptions()
                .AddFunction("text", (decimal value) => Text(value));
            Assert.AreEqual("1.3", Evaluator.Evaluate<string>("text(1.3);", options));
        }

        [DataTestMethod]
        [DataRow("1 / 0;")]
        [DataRow("0 / 0;")]
        [DataRow("Pow(10, 30);")]
        public void DecimalResultOutOfRangeThrows(string source) =>
            Assert.ThrowsException<OverflowException>(() => Evaluator.Evaluate<decimal>(source));

        [DataTestMethod]
        [DataRow("act();")]
        [DataRow("return act();")]
        [DataRow("nothing();")]
        public async Task NullResultIsReturnedWhenTheTypeAllowsIt(string source)
        {
            ScriptOptions options = new ScriptOptions()
                .AddAction("act", () => { })
                .AddFunction("nothing", () => (string)null!);

            Assert.IsNull(Evaluator.Evaluate<string>(source, options));
            Assert.IsNull(await Evaluator.EvaluateAsync<string>(source, options));
            Assert.IsNull(Evaluator.Evaluate<int?>(source, options));
            Assert.ThrowsException<ArgumentException>(() => Evaluator.Evaluate<int>(source, options));

            CollectionAssert.AreEqual(
                new[] { null, "x" },
                Evaluator.Evaluate<string[]>($"var n = {source.Replace("return ", "")} [n, 'x'];", options));
        }

        private static string Text(decimal value) =>
            value.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}
