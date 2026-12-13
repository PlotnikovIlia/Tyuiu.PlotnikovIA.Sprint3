using Tyuiu.PlotnikovIA.Sprint3.Task1.V16.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task1.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            // При x = 0.7, start = 1, stop = 15
            var res = ds.GetSumSeries(0.7, 1, 15);

            // Ожидаемое значение: 15.949
            Assert.AreEqual(15.949, res, 1e-3);
        }
    }
}
