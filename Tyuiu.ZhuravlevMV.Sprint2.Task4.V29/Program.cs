using System;
using Tyuiu.ZhuravlevMV.Sprint2.Task4.V29.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task4.V29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #2 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint2.Task4.V29 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("X:"); double x = double.Parse(Console.ReadLine()); Console.WriteLine("Y:"); double y = double.Parse(Console.ReadLine()); Console.WriteLine(ds.Calculate(x, y));
            Console.ReadKey();
        }
    }
}
