using Tyuiu.PlotnikovIA.Sprint3.Task5.V5.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task5.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            // i от 1 до 3, k от 1 до 10, x = 5
            var res = ds.GetSumSumSeries(1, 3, 1, 10, 5);

            // Ожидаемое значение: 98.286
            Assert.AreEqual(98.286, res, 1e-3);
        }
    }
}