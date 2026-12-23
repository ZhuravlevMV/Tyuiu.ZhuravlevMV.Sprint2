using Tyuiu.ZhuravlevMV.Sprint2.Task2.V16.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task2.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckDotInShadedArea() { Assert.IsTrue(new DataService().CheckDotInShadedArea(4, 5)); }
    }
}
