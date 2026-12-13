using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.PlotnikovIA.Sprint3.Task6.V2.Lib
{
    public class DataService : ISprint3Task6V2
    {
        // Сигнатура под интерфейс: возвращает int
        public int GetSumTheDivisors(int startValue, int stopValue)
        {
            int totalSum = 0;

            // Перебираем числа на отрезке
            for (int i = startValue; i <= stopValue; i++)
            {
                int count = 0;

                // Ищем делители для текущего числа i
                for (int j = 1; j <= i; j++)
                {
                    if (i % j == 0)
                    {
                        count++;
                    }
                }

                // Прибавляем количество делителей текущего числа к общей сумме
                totalSum += count;
            }

            return totalSum;
        }
    }
}