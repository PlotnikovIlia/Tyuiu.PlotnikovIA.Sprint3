using Tyuiu.PlotnikovIA.Sprint3.Task1.V16.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task1.V16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #3 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Оператор цикла while                                              *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #16                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу используя цикл while, которая вычисляет сумму ряда   *");
            Console.WriteLine("* по формуле, при х=0,7.                                                  *");
            Console.WriteLine("* S = Сумма(i=1..15) (x^2 * sin(i)) + 1                                   *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите значение x:");
            var xStr = Console.ReadLine();
            if (xStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            xStr = xStr.Replace(".", ",");
            var x = Convert.ToDouble(xStr);

            // Границы цикла по условию (i от 1 до 15)
            int startValue = 1;
            int stopValue = 15;

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.GetSumSeries(x, startValue, stopValue));

            Console.Read();
        }
    }
}