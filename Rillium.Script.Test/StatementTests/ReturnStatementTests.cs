using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rillium.Script.Statements;

namespace Rillium.Script.Test.StatementTests
{
    [TestClass]
    public class ReturnStatementTests
    {
        [TestMethod]
        public void ExecuteReturnsTheEvaluatedValue()
        {
            var token = new Token(TokenId.String, "x", 0);
            var value = token.BuildLiteralExpression();

            Assert.AreSame(value, new ReturnStatement(value).Execute(new Scope(FunctionTable.Default)));
        }
    }
}
