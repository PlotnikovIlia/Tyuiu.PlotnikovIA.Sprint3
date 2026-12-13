using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.PlotnikovIA.Sprint3.Task3.V3.Lib
{
    public class DataService : ISprint3Task3V3
    {
        // Сигнатура исправлена под интерфейс: (string str, char c)
        public int GetMinCharCount(string str, char c)
        {
            int currentCount = 0;
            int minCount = int.MaxValue;
            bool found = false;

            // Использование цикла foreach
            foreach (char ch in str)
            {
                if (ch == c)
                {
                    currentCount++;
                }
                else
                {
                    if (currentCount > 0)
                    {
                        found = true;
                        if (currentCount < minCount)
                        {
                            minCount = currentCount;
                        }
                        currentCount = 0; // Сброс счетчика при встрече другого символа
                    }
                }
            }

            // Проверка на случай, если строка заканчивается на искомый символ
            if (currentCount > 0)
            {
                found = true;
                if (currentCount < minCount)
                {
                    minCount = currentCount;
                }
            }

            // Если искомых символов в строке нет вообще, возвращаем 0
            return found ? minCount : 0;
        }
    }
}