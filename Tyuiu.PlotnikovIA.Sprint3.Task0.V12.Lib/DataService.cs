using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.PlotnikovIA.Sprint3.Task0.V12.Lib
{
    public class DataService : ISprint3Task0V12
    {
        // Меняем порядок: первый параметр - t, затем начало и конец цикла
        public double GetMultiplySeries(int t, int startValue, int stopValue)
        {
            double P = 1;

            for (int k = startValue; k <= stopValue; k++)
            {
                // Формула: (t^k + 1/(k+1))
                double term = Math.Pow(t, k) + (1.0 / (k + 1));
                P *= term;
            }

            return Math.Round(P, 3);
        }
    }
}