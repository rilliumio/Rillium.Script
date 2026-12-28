using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rillium.Script.Exceptions;

namespace Rillium.Script.Test
{
    [TestClass]
    public class FunctionTableTests
    {
        [TestMethod]
        public void Test()
        {
            var expected = "Line 3. Unknown function name 'foo'.";
            var functionTable = FunctionTable.Default;

            TestHelpers.ShouldThrowWithMessage<BadNameException>(
                expected, () => functionTable.GetFunction(new Token(TokenId.Function, "foo", 2), 7));
        }

        [TestMethod]
        public void AddNullArguments()
        {
            var expected = "Line 3. No overload of function 'Abs' that takes 7 arguments.";
            var functionTable = FunctionTable.Default;

            TestHelpers.ShouldThrowWithMessage<ScriptException>(
                expected, () => functionTable.GetFunction(new Token(TokenId.Function, nameof(Math.Abs), 2), 7));
        }

        [TestMethod]
        public void CustomFunctionsDoNotAffectOtherScripts()
        {
            ScriptOptions options = new ScriptOptions().AddFunction("Abs", (double x) => x + 100);

            Assert.AreEqual(101, Evaluator.Evaluate<int>("Abs(1);", options));
            Assert.AreEqual(1, Evaluator.Evaluate<int>("Abs(1);"));
        }

        [TestMethod]
        public void CustomOverloadKeepsBuiltInOverloads()
        {
            ScriptOptions options = new ScriptOptions().AddFunction("Abs", (double x, double y) => x + y);

            Assert.AreEqual(8, Evaluator.Evaluate<int>("Abs(1, 2) + Abs(-5);", options));
        }
    }
}
