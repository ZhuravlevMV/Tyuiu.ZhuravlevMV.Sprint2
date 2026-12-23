using Tyuiu.ZhuravlevMV.Sprint2.Task7.V5.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task7.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckDotInShadedArea() { Assert.IsTrue(new DataService().CheckDotInShadedArea(0, 0.5)); }
    }
}
