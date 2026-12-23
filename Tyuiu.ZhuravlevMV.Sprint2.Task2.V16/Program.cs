using System;
using Tyuiu.ZhuravlevMV.Sprint2.Task2.V16.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task2.V16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #2 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint2.Task2.V16 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("X:"); int x = int.Parse(Console.ReadLine()); Console.WriteLine("Y:"); int y = int.Parse(Console.ReadLine()); Console.WriteLine(ds.CheckDotInShadedArea(x, y));
            Console.ReadKey();
        }
    }
}
