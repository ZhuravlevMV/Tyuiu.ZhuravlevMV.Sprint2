using System;
using Tyuiu.ZhuravlevMV.Sprint2.Task5.V11.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task5.V11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #2 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint2.Task5.V11 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Год:"); int g = int.Parse(Console.ReadLine()); Console.WriteLine("Месяц:"); int m = int.Parse(Console.ReadLine()); Console.WriteLine("День:"); int n = int.Parse(Console.ReadLine()); Console.WriteLine(ds.FindDateOfNextDay(g, m, n));
            Console.ReadKey();
        }
    }
}
