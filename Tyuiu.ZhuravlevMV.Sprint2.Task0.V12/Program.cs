using System;
using Tyuiu.ZhuravlevMV.Sprint2.Task0.V12.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task0.V12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #2 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint2.Task0.V12 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(string.Join(", ", ds.GetCompareOperations(1095, 475)));
            Console.ReadKey();
        }
    }
}
