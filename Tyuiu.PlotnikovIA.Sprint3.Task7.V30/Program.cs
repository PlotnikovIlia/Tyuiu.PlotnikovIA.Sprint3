using Tyuiu.PlotnikovIA.Sprint3.Task7.V30.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task7.V30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #3 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Табулирование функции                                             *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #30                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Вывести таблицу значений функции F(x) = (5x + 2,5) / (sin(x) + 2) + 2x + 2*");
            Console.WriteLine("* на отрезке [-5; 5] с шагом 1.                                           *");
            Console.WriteLine("* Проверить деление на ноль. Округлить до двух знаков после запятой.      *");
            Console.WriteLine("* Значения занести в массив!                                              *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int startValue = -5;
            int stopValue = 5;

            Console.WriteLine($"Начало отрезка: {startValue}");
            Console.WriteLine($"Конец отрезка: {stopValue}");
            Console.WriteLine($"Шаг: 1");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Получаем массив значений
            double[] result = ds.GetMassFunction(startValue, stopValue);

            // Выводим таблицу значений
            Console.WriteLine("+-------+--------+");
            Console.WriteLine("|   X   |  F(X)  |");
            Console.WriteLine("+-------+--------+");

            int index = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                // Форматируем вывод для ровной таблицы
                Console.WriteLine($"| {x,5} | {result[index],6} |");
                index++;
            }
            Console.WriteLine("+-------+--------+");

            Console.Read();
        }
    }
}