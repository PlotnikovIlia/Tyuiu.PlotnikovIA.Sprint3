using Tyuiu.PlotnikovIA.Sprint3.Task5.V5.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task5.V5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #3 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Вложенные циклы                                                   *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #5                                                              *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Вычислить двойную сумму ряда:                                           *");
            Console.WriteLine("* y = Сумма(i=1..3) Сумма(k=1..10) (x / sin(k))                           *");
            Console.WriteLine("* при X=5.                                                                *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int startValue1 = 1;
            int stopValue1 = 3;
            int startValue2 = 1;
            int stopValue2 = 10;
            int x = 5;

            Console.WriteLine($"x = {x}");
            Console.WriteLine($"Границы первого цикла: от {startValue1} до {stopValue1}");
            Console.WriteLine($"Границы второго цикла: от {startValue2} до {stopValue2}");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Передаем 5 аргументов
            Console.WriteLine(ds.GetSumSumSeries(startValue1, stopValue1, startValue2, stopValue2, x));

            Console.Read();
        }
    }
}