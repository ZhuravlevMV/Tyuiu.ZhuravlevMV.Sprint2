using Tyuiu.ZhuravlevMV.Sprint2.Task0.V12.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task0.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetCompareOperations()
        {
            bool[] wait = { true, false, true, false, true, false };
            CollectionAssert.AreEqual(wait, new DataService().GetCompareOperations(1095, 475));
        }
    }
}
