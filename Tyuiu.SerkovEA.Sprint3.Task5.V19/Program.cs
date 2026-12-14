using Tyuiu.SerkovEA.Sprint3.Task5.V19.Lib;

namespace Tyuiu.SerkovEA.Sprint3.Task5.V19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3 | Task5 | V19");
            Console.WriteLine("***************************************************************************");
            int x = 2;
            Console.WriteLine("x = " + x);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.GetSumSumSeries(2, 1, 1, 3, 6));
            Console.ReadKey();
        }
    }
}
