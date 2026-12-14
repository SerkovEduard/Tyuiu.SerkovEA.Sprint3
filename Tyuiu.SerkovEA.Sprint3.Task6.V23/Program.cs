using Tyuiu.SerkovEA.Sprint3.Task6.V23.Lib;

namespace Tyuiu.SerkovEA.Sprint3.Task6.V23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3 | Task6 | V23");
            Console.WriteLine("***************************************************************************");
            int start = 18;
            int stop = 28;
            Console.WriteLine("start = " + start);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.GetSumTheDivisors(18, 28));
            Console.ReadKey();
        }
    }
}
