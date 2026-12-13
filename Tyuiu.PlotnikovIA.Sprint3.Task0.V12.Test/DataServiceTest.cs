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

            // Теперь передаем (t=1, start=1, stop=13)
            var res = ds.GetMultiplySeries(1, 1, 13);

            Assert.AreEqual(7.5, res, 1e-3);
        }
    }
}