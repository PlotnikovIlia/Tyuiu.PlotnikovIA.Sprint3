using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.PlotnikovIA.Sprint3.Task7.V30.Lib
{
    public class DataService : ISprint3Task7V30
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            // Вычисляем размер массива (от -5 до 5 включительно = 11 элементов)
            int size = stopValue - startValue + 1;
            double[] result = new double[size];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Sin(x) + 2;
                double y;

                // Проверка деления на ноль
                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    // Формула: (5x + 2.5) / (sin(x) + 2) + 2x + 2
                    y = (5.0 * x + 2.5) / denominator + 2.0 * x + 2.0;
                }

                // Округляем до 2 знаков и записываем в массив
                result[index] = Math.Round(y, 2);
                index++;
            }

            return result;
        }
    }
}