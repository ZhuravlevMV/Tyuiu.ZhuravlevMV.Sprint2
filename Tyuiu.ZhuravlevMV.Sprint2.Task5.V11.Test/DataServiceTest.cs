using Tyuiu.ZhuravlevMV.Sprint2.Task5.V11.Lib;
namespace Tyuiu.ZhuravlevMV.Sprint2.Task5.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFindDateOfNextDay() { Assert.AreEqual("01.03.2023", new DataService().FindDateOfNextDay(2023, 2, 28)); }
    }
}
