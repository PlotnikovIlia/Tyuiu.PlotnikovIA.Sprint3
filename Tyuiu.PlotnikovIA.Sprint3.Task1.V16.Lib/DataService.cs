using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.PlotnikovIA.Sprint3.Task1.V16.Lib
{
    public class DataService : ISprint3Task1V16
    {
        public double GetSumSeries(double x, int startValue, int stopValue)
        {
            double sum = 0;
            int i = startValue;

            // Использование цикла while, как требуется в задании
            while (i <= stopValue)
            {
                // Формула: x^2 * sin(i) + 1
                sum += (x * x * Math.Sin(i)) + 1;
                i++;
            }

            return Math.Round(sum, 3);
        }
    }
}