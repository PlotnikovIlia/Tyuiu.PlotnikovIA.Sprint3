using Tyuiu.PlotnikovIA.Sprint3.Task7.V30.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task7.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;

            double[] res = ds.GetMassFunction(startValue, stopValue);

            // Проверяем размер массива (от -5 до 5 включительно)
            Assert.AreEqual(11, res.Length);

            // Проверяем конкретные значения
            // x = -5: F(-5) = -29.61
            Assert.AreEqual(-29.61, res[0], 1e-2);

            // x = 0: F(0) = 3.25
            Assert.AreEqual(3.25, res[5], 1e-2);

            // x = 5: F(5) = 38.41
            Assert.AreEqual(38.41, res[10], 1e-2);
        }
    }
}