using tyuiu.cources.programming.interfaces.Sprint3;
using System;

namespace Tyuiu.SerkovEA.Sprint3.Task3.V23.Lib
{
    public class DataService : ISprint3Task3V23
    {
        public string ReplaceCharOnNum(string value, char replaceable, char replacement)
        {
            foreach (char c in value)
            {
                if (c == replaceable)
                {
                    value = value.Replace(replaceable, replacement);
                }
            }
            return value;
        }
    }
}
