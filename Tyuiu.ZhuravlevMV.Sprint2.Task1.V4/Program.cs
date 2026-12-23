using System;
using Tyuiu.ZhuravlevMV.Sprint2.Task1.V4.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task1.V4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #2 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint2.Task1.V4 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(string.Join(", ", ds.GetLogicOperations(175, 176, 414, 414)));
            Console.ReadKey();
        }
    }
}
