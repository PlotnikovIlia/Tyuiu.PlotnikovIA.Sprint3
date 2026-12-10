
using Tyuiu.PlotnikovIA.Sprint3.Task5.V23.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task5.V23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #3 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Базовые навыки работы в С#                                        *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #23                                                              *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Sum[Sum[(x^k + 2)*cos(k), {k, 1, 10}], {i, 1, 3}]                       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            var x = 2;
            var i1 = 1;
            var i_n = 3;
            var k1 = 1;
            var k_n = 10;
            Console.WriteLine("x = "+ x);
            Console.WriteLine("i принадлежит промежутку [" + i1 + ", " +i_n +"]");
            Console.WriteLine("k принадлежит промежутку [" + k1 + ", " + k_n + "]");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            double res = ds.GetSumSumSeries(x, i1, k1, i_n, k_n);
            Console.WriteLine(res);

            Console.ReadKey();
        }
    }
}