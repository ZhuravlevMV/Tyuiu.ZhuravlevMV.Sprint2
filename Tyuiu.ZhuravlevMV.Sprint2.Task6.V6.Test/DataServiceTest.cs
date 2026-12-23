using Tyuiu.ZhuravlevMV.Sprint2.Task6.V6.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task6.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFindCardNameAndValue() { Assert.AreEqual("Дама пик", new DataService().FindCardNameAndValue(1, 12)); }
    }
}
