using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.PlotnikovIA.Sprint3.Task2.V11.Lib
{
    public class DataService : ISprint3Task2V11
    {
        public double GetSumSumSeries(double x, int startValue, int stopValue)
        {
            double sum = 0;
            int i = startValue;

            // Использование цикла do...while
            do
            {
                // Формула: (1 / (3 + x^i))^i
                double denominator = 3 + Math.Pow(x, i);
                double term = Math.Pow(1.0 / denominator, i);

                sum += term;
                i++;
            }
            while (i <= stopValue);

            return Math.Round(sum, 3);
        }
    }
}