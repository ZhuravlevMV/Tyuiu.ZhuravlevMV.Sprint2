using Tyuiu.ZhuravlevMV.Sprint2.Task1.V4.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task1.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetLogicOperations()
        {
            bool[] wait = { false, false, false, false, true, false };
            CollectionAssert.AreEqual(wait, new DataService().GetLogicOperations(175, 176, 414, 414));
        }
    }
}
