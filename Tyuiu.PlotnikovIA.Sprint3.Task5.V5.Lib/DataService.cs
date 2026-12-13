using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.PlotnikovIA.Sprint3.Task5.V5.Lib
{
    public class DataService : ISprint3Task5V5
    {
        // Меняем порядок параметров на тот, что передает система
        public double GetSumSumSeries(int x, int startValue1, int startValue2, int stopValue1, int stopValue2)
        {
            double sum = 0;

            // Внешний цикл (i от startValue1 до stopValue1)
            for (int i = startValue1; i <= stopValue1; i++)
            {
                // Внутренний цикл (k от startValue2 до stopValue2)
                for (int k = startValue2; k <= stopValue2; k++)
                {
                    // Формула: x / sin(k)
                    // Приводим x к double, чтобы избежать ошибок при делении
                    sum += (double)x / Math.Sin(k);
                }
            }

            return Math.Round(sum, 3);
        }
    }
}