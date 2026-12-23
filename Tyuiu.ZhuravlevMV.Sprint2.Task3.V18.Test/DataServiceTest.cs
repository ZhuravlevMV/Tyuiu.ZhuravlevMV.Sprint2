using Tyuiu.ZhuravlevMV.Sprint2.Task3.V18.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task3.V18.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate() { Assert.AreEqual(0.833, new DataService().Calculate(0)); }
    }
}
