using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.PlotnikovIA.Sprint3.Task3.V3.Lib
{
    public class DataService : ISprint3Task3V3
    {
        public int GetMinCharCount(string str, char c)
        {
            int currentCount = 0;
            int minCount = int.MaxValue;

            // Использование цикла foreach
            foreach (char ch in str)
            {
                if (ch == c)
                {
                    currentCount++;
                }
                else
                {
                    // Учитываем только группы из 2 и более символов
                    if (currentCount >= 2)
                    {
                        if (currentCount < minCount)
                        {
                            minCount = currentCount;
                        }
                    }
                    currentCount = 0; // Сброс счетчика
                }
            }

            // Проверка на случай, если строка заканчивается на искомый символ
            if (currentCount >= 2)
            {
                if (currentCount < minCount)
                {
                    minCount = currentCount;
                }
            }

            // Если подходящих групп вообще не найдено, возвращаем 0
            return minCount == int.MaxValue ? 0 : minCount;
        }
    }
}