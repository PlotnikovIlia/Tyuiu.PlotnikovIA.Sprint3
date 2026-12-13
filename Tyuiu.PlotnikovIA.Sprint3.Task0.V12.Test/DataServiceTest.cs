using Tyuiu.PlotnikovIA.Sprint3.Task0.V12.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task0.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            // При t = 1, startValue = 1, stopValue = 13 ожидаемый результат: 7.5
            var res = ds.GetMultiplySeries(1, 13, 1);

            Assert.AreEqual(7.5, res, 1e-3);
        }
    }
}