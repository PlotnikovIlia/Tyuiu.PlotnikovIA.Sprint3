using Tyuiu.PlotnikovIA.Sprint3.Task5.V5.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task5.V5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #3 | Выполнил: Плотников И. А. | НТм25-1";
            // ... (код шапки без изменений) ...

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int x = 5;
            int startValue1 = 1;
            int startValue2 = 1;
            int stopValue1 = 3;
            int stopValue2 = 10;

            Console.WriteLine($"x = {x}");
            Console.WriteLine($"Границы первого цикла (i): от {startValue1} до {stopValue1}");
            Console.WriteLine($"Границы второго цикла (k): от {startValue2} до {stopValue2}");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Передаем в порядке (x, начало1, начало2, конец1, конец2)
            Console.WriteLine(ds.GetSumSumSeries(x, startValue1, startValue2, stopValue1, stopValue2));

            Console.Read();
        }
    }
}