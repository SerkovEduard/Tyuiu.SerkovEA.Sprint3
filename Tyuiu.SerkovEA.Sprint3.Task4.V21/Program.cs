using Tyuiu.SerkovEA.Sprint3.Task4.V21.Lib;

namespace Tyuiu.SerkovEA.Sprint3.Task4.V21
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3 | Task4 | V21");
            Console.WriteLine("***************************************************************************");
            int start = -5;
            int stop = 5;
            Console.WriteLine("start = " + start);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.Calculate(-5, 5));
            Console.ReadKey();
        }
    }
}
