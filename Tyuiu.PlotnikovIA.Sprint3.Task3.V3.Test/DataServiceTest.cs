using Tyuiu.PlotnikovIA.Sprint3.Task3.V3.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task3.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            string str = "cvbmzff orffgtrr dkfvfffdr";
            char searchChar = 'f';

            var res = ds.GetMinCharCount(str, searchChar);

            // Ожидаемое значение - 1 (последовательность "f" в слове dkfvfffdr)
            Assert.AreEqual(1, res);
        }
    }
}
