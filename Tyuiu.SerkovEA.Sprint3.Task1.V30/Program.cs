using Tyuiu.SerkovEA.Sprint3.Task1.V30.Lib;

namespace Tyuiu.SerkovEA.Sprint3.Task1.V30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3 | Task1 | V30");
            Console.WriteLine("***************************************************************************");
            double value = 0.5;
            int start = 1;
            int stop = 12;
            Console.WriteLine("value = " + value);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.GetSumSeries(0.5, 1, 12));
            Console.ReadKey();
        }
    }
}
