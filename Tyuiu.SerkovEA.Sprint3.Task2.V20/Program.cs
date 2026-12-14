using Tyuiu.SerkovEA.Sprint3.Task2.V20.Lib;

namespace Tyuiu.SerkovEA.Sprint3.Task2.V20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3 | Task2 | V20");
            Console.WriteLine("***************************************************************************");
            int x = 1;
            int start = 1;
            int stop = 6;
            Console.WriteLine("x = " + x);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.GetMultiplySeries(1, 1, 6));
            Console.ReadKey();
        }
    }
}
