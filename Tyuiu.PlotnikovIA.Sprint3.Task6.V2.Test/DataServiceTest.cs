using Tyuiu.PlotnikovIA.Sprint3.Task6.V2.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task6.V2.Test
{
	[TestClass]
	public class DataServiceTest
	{
		[TestMethod]
		public void ValidExpression()
		{
			DataService ds = new DataService();

			int startValue = 12;
			int stopValue = 18;

			// Проверяем общую сумму делителей (int)
			var res = ds.GetSumTheDivisors(startValue, stopValue);

			// Ожидаемое значение - 29
			Assert.AreEqual(29, res);
		}
	}
}