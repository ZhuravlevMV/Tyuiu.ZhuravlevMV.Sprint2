using System;
using Tyuiu.ZhuravlevMV.Sprint2.Task6.V6.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task6.V6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #2 | Выполнил: Журавлев М. В. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Tyuiu.ZhuravlevMV.Sprint2.Task6.V6 | Журавлев М. В. | ИБКСб-26-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Масть (1-4):"); int m = int.Parse(Console.ReadLine()); Console.WriteLine("Карта (6-14):"); int k = int.Parse(Console.ReadLine()); Console.WriteLine(ds.FindCardNameAndValue(m, k));
            Console.ReadKey();
        }
    }
}
