using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.PlotnikovIA.Sprint3.Task0.V12.Lib
{
    public class DataService : ISprint3Task0V12
    {
        // Сигнатура исправлена под интерфейс: (int startValue, int stopValue, int t)
        public double GetMultiplySeries(int startValue, int stopValue, int t)
        {
            double P = 1;

            // Цикл от startValue до stopValue (то есть от 1 до 13)
            for (int k = startValue; k <= stopValue; k++)
            {
                // t^k + 1/(k+1). 
                // Важно: 1.0, чтобы деление было вещественным
                double term = Math.Pow(t, k) + (1.0 / (k + 1));
                P *= term;
            }

            return Math.Round(P, 3);
        }
    }
}