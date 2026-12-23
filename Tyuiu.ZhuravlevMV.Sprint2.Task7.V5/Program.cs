using System;
using Tyuiu.ZhuravlevMV.Sprint2.Task7.V5.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task7.V5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #2 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint2.Task7.V5 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("X:"); double x = double.Parse(Console.ReadLine()); Console.WriteLine("Y:"); double y = double.Parse(Console.ReadLine()); Console.WriteLine(ds.CheckDotInShadedArea(x, y));
            Console.ReadKey();
        }
    }
}
