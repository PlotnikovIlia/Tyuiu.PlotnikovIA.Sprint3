using Tyuiu.PlotnikovIA.Sprint3.Task0.V12.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task0.V12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #3 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Оператор цикла for                                                *");
            Console.WriteLine("* Задание #0                                                              *");
            Console.WriteLine("* Вариант #12                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу используя цикл for, которая вычисляет произведение   *");
            Console.WriteLine("* ряда по формуле, при t = 1.                                             *");
            Console.WriteLine("* P = П(k=1..13) (t^k + 1/(k+1))                                          *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            // Значения k от 1 до 13 заданы в условии, а t запрашиваем у пользователя
            int startValue = 1;
            int stopValue = 13;

            Console.WriteLine("Введите значение t (целое число):");
            var tStr = Console.ReadLine();
            if (tStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }

            // Так как в интерфейсе параметр t типа int, используем Convert.ToInt32
            var t = Convert.ToInt32(tStr);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Передаем три параметра
            Console.WriteLine(ds.GetMultiplySeries(startValue, stopValue, t));

            Console.Read();
        }
    }
}