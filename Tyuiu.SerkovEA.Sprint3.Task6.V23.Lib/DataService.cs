using tyuiu.cources.programming.interfaces.Sprint3;
using System;

namespace Tyuiu.SerkovEA.Sprint3.Task6.V23.Lib
{
    public class DataService : ISprint3Task6V23
    {
        public int GetSumTheDivisors(int startValue, int stopValue)
        {
            int count = 0;
            for (int num = startValue; num <= stopValue; num++)
            {
                for (int d = 1; d < 11; d++)
                {
                    if (num % d == 0) count++;
                }
            }
            return count;
        }
    }
}
