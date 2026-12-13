using Tyuiu.PlotnikovIA.Sprint3.Task4.V3.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task4.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            // Отрезок от -5 до 5
            var res = ds.Calculate(-5, 5);

            // Ожидаемое значение: 1.450
            Assert.AreEqual(1.450, res, 1e-3);
        }
    }
}
