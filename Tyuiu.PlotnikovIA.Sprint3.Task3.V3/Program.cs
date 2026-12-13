using Tyuiu.PlotnikovIA.Sprint3.Task3.V3.Lib;

namespace Tyuiu.PlotnikovIA.Sprint3.Task3.V3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #3 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Оператор цикла foreach                                            *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #3                                                              *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Используя цикл foreach подсчитать минимальное количество букв f,        *");
            Console.WriteLine("* находящихся на соседних позициях в строке:                              *");
            Console.WriteLine("* cvbmzff orffgtrr dkfvfffdr                                              *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string str = "cvbmzff orffgtrr dkfvfffdr";
            char searchChar = 'f';

            Console.WriteLine("Строка: " + str);
            Console.WriteLine("Искомый символ: " + searchChar);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            int result = ds.GetMinCharCount(str, searchChar);
            Console.WriteLine("Минимальное количество подряд идущих '" + searchChar + "': " + result);

            Console.Read();
        }
    }
}