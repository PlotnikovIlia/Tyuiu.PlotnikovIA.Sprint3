using Tyuiu.PlotnikovIA.Sprint3.Task0.V12.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task0.V12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #3 | Выполнил: Плотников И. А. | НТм25-1";
            // ... (остальной код вывода шапки без изменений) ...

            Console.WriteLine("Введите значение t (целое число):");
            var tStr = Console.ReadLine();
            if (tStr is null)
            {
                Console.WriteLine("Введите нормально в следующий раз");
                return;
            }
            var t = Convert.ToInt32(tStr);

            int startValue = 1;
            int stopValue = 13;

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Передаем t первым аргументом
            Console.WriteLine(ds.GetMultiplySeries(t, startValue, stopValue));

            Console.Read();
        }
    }
}