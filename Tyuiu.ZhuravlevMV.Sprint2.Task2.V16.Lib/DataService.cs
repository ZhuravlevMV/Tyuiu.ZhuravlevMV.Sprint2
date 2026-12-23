using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task2.V16.Lib
{
    public class DataService : ISprint2Task2V16
    {
        public bool CheckDotInShadedArea(int x, int y)
        {
            if (x >= 3 && x <= 5 && y >= 3 && y <= 7) return true;
            if (x >= 6 && x <= 7 && y >= 5 && y <= 11) return true;
            if (x >= 8 && x <= 11 && y >= 6 && y <= 7) return true;
            if (x >= 12 && x <= 13 && y >= 3 && y <= 10) return true;
            if (x == 3 && y >= 11 && y <= 13) return true;
            if (x >= 4 && x <= 6 && y == 11) return true;
            if (x >= 7 && x <= 12 && y == 12) return true;
            if (x >= 11 && x <= 12 && y == 13) return true;
            return false;
        }
    }
}
