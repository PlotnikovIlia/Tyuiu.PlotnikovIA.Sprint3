using Tyuiu.PlotnikovIA.Sprint3.Task2.V11.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task2.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            // При x = 0.5, start = 1, stop = 15
            var res = ds.GetSumSeries(0.5, 1, 15);

            // Ожидаемое значение: 0.430
            Assert.AreEqual(0.430, res, 1e-3);
        }
    }
}
