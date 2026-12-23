using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task1.V4.Lib
{
    public class DataService : ISprint2Task1V4
    {
        public bool[] GetLogicOperations(int a, int b, int c, int d)
        {
            bool[] res = new bool[6];
            res.SetValue((a > b) | (c != d), 0);
            res.SetValue((a == b) & (c <= d), 1);
            res.SetValue((a >= b) || (c < d), 2);
            res.SetValue((a < b) && (c > d), 3);
            res.SetValue(!(a > b), 4);
            res.SetValue((a < b) ^ (c == d), 5);
            return res;
        }
    }
}
