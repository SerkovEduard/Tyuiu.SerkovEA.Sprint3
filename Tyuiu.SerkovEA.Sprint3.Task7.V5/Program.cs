using Tyuiu.SerkovEA.Sprint3.Task7.V5.Lib;

namespace Tyuiu.SerkovEA.Sprint3.Task7.V5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3 | Task7 | V5");
            Console.WriteLine("***************************************************************************");
            int start = -5;
            int stop = 5;
            Console.WriteLine("start = " + start);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(string.Join(", ", ds.GetMassFunction(-5, 5)));
            Console.ReadKey();
        }
    }
}
