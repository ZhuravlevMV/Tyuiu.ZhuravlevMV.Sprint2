using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task0.V12.Lib
{
    public class DataService : ISprint2Task0V12
    {
        public bool[] GetCompareOperations(int x, int y)
        {
            bool[] res = new bool[6];
            res.SetValue(x - 620 == y, 0);
            res.SetValue(x - 620 != y, 1);
            res.SetValue(y < x, 2);
            res.SetValue(y > x, 3);
            res.SetValue(y <= x, 4);
            res.SetValue(y >= x, 5);
            return res;
        }
    }
}
