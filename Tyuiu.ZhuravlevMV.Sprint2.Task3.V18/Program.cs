using System;
using Tyuiu.ZhuravlevMV.Sprint2.Task3.V18.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task3.V18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #2 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint2.Task3.V18 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("X:"); double x = double.Parse(Console.ReadLine()); Console.WriteLine(ds.Calculate(x));
            Console.ReadKey();
        }
    }
}
