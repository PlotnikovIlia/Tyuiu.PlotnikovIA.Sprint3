using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.PlotnikovIA.Sprint3.Task5.V5.Lib
{
    public class DataService : ISprint3Task5V5
    {
        // Сигнатура под интерфейс: 5 параметров int
        public double GetSumSumSeries(int startValue1, int stopValue1, int startValue2, int stopValue2, int x)
        {
            double sum = 0;

            // Внешний цикл (i от 1 до 3)
            for (int i = startValue1; i <= stopValue1; i++)
            {
                // Внутренний цикл (k от 1 до 10)
                for (int k = startValue2; k <= stopValue2; k++)
                {
                    // Формула: x / sin(k). 
                    // x у нас типа int, поэтому неявно приводится к double при делении.
                    sum += x / Math.Sin(k);
                }
            }

            return Math.Round(sum, 3);
        }
    }
}