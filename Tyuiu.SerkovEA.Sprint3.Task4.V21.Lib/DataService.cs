using tyuiu.cources.programming.interfaces.Sprint3;
using System;

namespace Tyuiu.SerkovEA.Sprint3.Task4.V21.Lib
{
    public class DataService : ISprint3Task4V21
    {
        public double Calculate(int startValue, int stopValue)
        {
            double prod = 1;
            for (int x = startValue; x <= stopValue; x++)
            {
                if (x == 0) continue;
                double y = (Math.Cos(x) - x) / x;
                prod *= y;
            }
            return Math.Round(prod, 3);
        }
    }
}
