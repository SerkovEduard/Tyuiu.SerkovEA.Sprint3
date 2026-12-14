using Tyuiu.SerkovEA.Sprint3.Task3.V23.Lib;

namespace Tyuiu.SerkovEA.Sprint3.Task3.V23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3 | Task3 | V23");
            Console.WriteLine("***************************************************************************");
            string str = "fdsst siu vsrs";
            Console.WriteLine("str = " + str);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.ReplaceCharOnNum("fdsst siu vsrs", 's', '8'));
            Console.ReadKey();
        }
    }
}
