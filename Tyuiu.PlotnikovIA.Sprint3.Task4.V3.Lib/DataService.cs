using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.PlotnikovIA.Sprint3.Task4.V3.Lib
{
    public class DataService : ISprint3Task4V3
    {
        // Предполагаемая сигнатура: границы отрезка
        public double Calculate(int startValue, int stopValue)
        {
            double sum = 0;

            // Цикл от -5 до 5
            for (int x = startValue; x <= stopValue; x++)
            {
                // При x = 0 прерываем цикл (деление на ноль)
                if (x == 0)
                {
                    break;
                }

                // Формула: (cos(x) + sin(x)) / x
                double y = (Math.Cos(x) + Math.Sin(x)) / x;
                sum += y;
            }

            return Math.Round(sum, 3);
        }
    }
}