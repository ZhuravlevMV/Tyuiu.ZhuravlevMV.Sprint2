using Tyuiu.ZhuravlevMV.Sprint2.Task4.V29.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task4.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate() { Assert.AreEqual(3.0, new DataService().Calculate(2, 2)); }
    }
}
