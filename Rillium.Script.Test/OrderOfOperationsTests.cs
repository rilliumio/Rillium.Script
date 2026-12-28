using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Rillium.Script.Test
{
    [TestClass]
    public class OrderOfOperationsTests
    {
        [TestMethod]
        public void OrderOfOperationsPositivesCorrectly()
        {
            foreach (var source in OrderOfOperationsDeps.PositiveCases.Keys)
            {
                source.ShouldEvaluateEqual(
                    OrderOfOperationsDeps.PositiveCases[source]);
            }
        }

        [TestMethod]
        public void OrderOfOperationsNegativesCorrectly()
        {
            foreach (var source in OrderOfOperationsDeps.NegativeCases.Keys)
            {
                source.ShouldEvaluateEqual(
                    OrderOfOperationsDeps.NegativeCases[source]);
            }
        }

        [TestMethod]
        [Ignore("Known bug: needs the single precedence-based expression parser.")]
        public void OrderOfOperationsPositivesInAssignmentCorrectly()
        {
            foreach (var source in OrderOfOperationsDeps.PositiveCases.Keys)
            {
                var assignmentSource = $"var x = {source}; x;";
                assignmentSource.ShouldEvaluateEqual(OrderOfOperationsDeps.PositiveCases[source]);
            }
        }

        [TestMethod]
        [Ignore("Known bug: needs the single precedence-based expression parser.")]
        public void OrderOfOperationsNegativesAssignmentCorrectly()
        {
            foreach (var source in OrderOfOperationsDeps.NegativeCases.Keys)
            {
                var assignmentSource = $"var x = {source}; x;";
                assignmentSource.ShouldEvaluateEqual(OrderOfOperationsDeps.NegativeCases[source]);
            }
        }
    }
}
