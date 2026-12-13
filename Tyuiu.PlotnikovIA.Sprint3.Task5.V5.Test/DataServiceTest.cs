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

            // Порядок аргументов: (x, начало1, начало2, конец1, конец2)
            var res = ds.GetSumSumSeries(5, 1, 1, 3, 10);

            // Ожидаемое значение: 98.286
            Assert.AreEqual(98.286, res, 1e-3);
        }
    }
}