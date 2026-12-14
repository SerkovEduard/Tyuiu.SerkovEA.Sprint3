using tyuiu.cources.programming.interfaces.Sprint3;
using System;

namespace Tyuiu.SerkovEA.Sprint3.Task7.V5.Lib
{
    public class DataService : ISprint3Task7V5
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = Math.Abs(stopValue - startValue) + 1;
            double[] res = new double[len];
            for (int i = 0; i < len; i++)
            {
                double x = startValue + i;
                double den = 3 * x + 1.2;
                if (den == 0)
                    res[i] = 0;
                else
                    res[i] = Math.Round((2 * Math.Sin(x)) / den + Math.Cos(x) - (7 * x * 2), 2);
            }
            return res;
        }
    }
}
