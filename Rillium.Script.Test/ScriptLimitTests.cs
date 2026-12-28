using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rillium.Script.Exceptions;

namespace Rillium.Script.Test
{
    [TestClass]
    public class ScriptLimitTests
    {
        private const int Limit = 200;

        // A script is prefix + open * depth + center + close * depth.
        public static IEnumerable<object[]> NestedScripts => new[]
        {
            new object[] { "", "(", "1", ")" },
            new object[] { "", "[", "1", "]" },
            new object[] { "", "Abs(", "1", ")" },
            new object[] { "", "- ", "1", "" },
            new object[] { "", "true ? ", "1", " : 2" },
            new object[] { "", "false ? 2 : ", "1", "" },
            new object[] { "var a = [0]; ", "a[", "0", "]" },
            new object[] { "", "{ ", "1;", " }" },
            new object[] { "", "if (true) { ", "1;", " }" },
            new object[] { "", "if (false) { } else { ", "1;", " }" },
            new object[] { "", "for (var i = 0; i < 1; i++) { ", "1;", " }" },
        };

        [DataTestMethod]
        [DynamicData(nameof(NestedScripts))]
        public async Task NestingUpToTheLimitRuns(string prefix, string open, string center, string close)
        {
            string source = Nest(prefix, open, center, close, Limit);
            Assert.IsNotNull(Evaluator.Run(source).output);
            Assert.IsNotNull((await Evaluator.RunAsync(source)).output);
        }

        [DataTestMethod]
        [DynamicData(nameof(NestedScripts))]
        public void NestingOverTheLimitThrows(string prefix, string open, string center, string close)
        {
            foreach (int depth in new[] { Limit + 1, 100_000 })
            {
                string source = "\n" + Nest(prefix, open, center, close, depth);
                ScriptLimitException exception =
                    Assert.ThrowsException<ScriptLimitException>(() => Evaluator.Compile(source));
                Assert.AreEqual(
                    "Line 2. The script exceeds the maximum nesting depth of 200.", exception.Message);
            }
        }

        [DataTestMethod]
        [DynamicData(nameof(NestedScripts))]
        public void RaisedLimitThrowsBeforeTheStackOverflows(
            string prefix, string open, string center, string close)
        {
            ScriptOptions options = new ScriptOptions { MaxNestingDepth = int.MaxValue };
            string source = Nest(prefix, open, center, close, 100_000);

            AssertThrowsOnSmallStack(() => Evaluator.Run(source, options));
            AssertThrowsOnSmallStack(() => Evaluator.RunAsync(source, options).GetAwaiter().GetResult());
        }

        [TestMethod]
        public void LimitCanBeChanged()
        {
            ScriptOptions options = new ScriptOptions { MaxNestingDepth = 2 };
            Assert.AreEqual(2, options.MaxNestingDepth);
            Assert.AreEqual(1, Evaluator.Evaluate<int>("((1));", options));
            Assert.ThrowsException<ScriptLimitException>(() => Evaluator.Compile("(((1)));", options));

            options.MaxNestingDepth = 300;
            Assert.AreEqual(1, Evaluator.Evaluate<int>(Nest("", "(", "1", ")", 300), options));
        }

        [TestMethod]
        public void ChangingOptionsDoesNotAffectCompiledScripts()
        {
            ScriptOptions options = new ScriptOptions();
            CompiledScript script = Evaluator.Compile("var a = [[1]]; a = [a]; a.Length;", options);
            options.MaxNestingDepth = 1;
            Assert.AreEqual(1, script.Evaluate<int>());
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        public void LimitMustBePositive(int limit) =>
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => new ScriptOptions { MaxNestingDepth = limit });

        [TestMethod]
        public void SiblingsDoNotAddToTheDepth()
        {
            string statements = string.Concat(Enumerable.Repeat("{ (1); [1]; Abs(-1); } ", 500));
            Assert.AreEqual(1, Evaluator.Evaluate<int>(statements + "1;"));
        }

        [TestMethod]
        public async Task ArraysNestedByALoopAreLimited()
        {
            const string source = "var a = [1]; for (var i = 1; i < args[0]; i++) { a = [a]; } a;";
            Assert.IsNotNull(Evaluator.Run(source, Limit).output);
            Assert.ThrowsException<ScriptLimitException>(() => Evaluator.Run(source, Limit + 1));
            await Assert.ThrowsExceptionAsync<ScriptLimitException>(() => Evaluator.RunAsync(source, Limit + 1));
        }

        [TestMethod]
        public async Task ArraysDoubledByALoopAreLimited()
        {
            const string source = "var a = [1]; for (var i = 0; i < 40; i++) { a = [a, a]; } a;";
            ScriptLimitException exception =
                Assert.ThrowsException<ScriptLimitException>(() => Evaluator.Run(source));
            Assert.AreEqual(
                "Line 1. The script exceeds the maximum of 1000000 array elements.", exception.Message);
            await Assert.ThrowsExceptionAsync<ScriptLimitException>(() => Evaluator.RunAsync(source));
        }

        [TestMethod]
        public void ArrayElementLimitCountsNestedElements()
        {
            ScriptOptions options = new ScriptOptions { MaxArrayElements = 5 };
            Assert.AreEqual(5, options.MaxArrayElements);
            Assert.AreEqual(5, Evaluator.Evaluate<int>("[1, 2, 3, 4, 5]; 5;", options));
            Assert.AreEqual(2, Evaluator.Evaluate<int>("var a = [[1, 2], [3]]; a.Length;", options));
            Assert.ThrowsException<ScriptLimitException>(
                () => Evaluator.Run("[1, 2, 3, 4, 5, 6];", options));
            Assert.ThrowsException<ScriptLimitException>(
                () => Evaluator.Run("var a = [1, 2]; [a, a];", options));
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        public void ArrayElementLimitMustBePositive(int limit) =>
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => new ScriptOptions { MaxArrayElements = limit });

        [TestMethod]
        public async Task LongChainsAreNotNested()
        {
            string source = "1" + string.Concat(Enumerable.Repeat(" + 1", 1_000));
            Assert.AreEqual(1_001, Evaluator.Evaluate<int>(source));
            Assert.AreEqual(1_001, await Evaluator.EvaluateAsync<int>(source));
        }

        [TestMethod]
        public void ExtremelyLongChainsThrowBeforeTheStackOverflows()
        {
            string source = "1" + string.Concat(Enumerable.Repeat(" + 1", 200_000));
            AssertThrowsOnSmallStack(() => Evaluator.Run(source));
            AssertThrowsOnSmallStack(() => Evaluator.RunAsync(source).GetAwaiter().GetResult());
        }

        // The default stack size depends on the operating system, and a large stack can run these scripts.
        private static void AssertThrowsOnSmallStack(Action action)
        {
            Exception? thrown = null;
            Thread thread = new Thread(
                () =>
                {
                    try { action(); }
                    catch (Exception exception) { thrown = exception; }
                },
                maxStackSize: 512 * 1024);
            thread.Start();
            thread.Join();

            Assert.IsInstanceOfType<ScriptLimitException>(thrown);
        }

        private static string Nest(string prefix, string open, string center, string close, int depth) =>
            prefix
            + string.Concat(Enumerable.Repeat(open, depth))
            + center
            + string.Concat(Enumerable.Repeat(close, depth));
    }
}
