using Tyuiu.SerkovEA.Sprint3.Task0.V21.Lib;

namespace Tyuiu.SerkovEA.Sprint3.Task0.V21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3 | Task0 | V21");
            Console.WriteLine("***************************************************************************");
            double value = 1.5;
            int start = 1;
            int stop = 13;
            Console.WriteLine("value = " + value);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.GetSumSeries(1.5, 1, 13));
            Console.ReadKey();
        }
    }
}
