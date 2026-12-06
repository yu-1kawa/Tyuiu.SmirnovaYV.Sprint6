using Tyuiu.SmirnovaYV.Sprint6.Task0.V29.Lib;
namespace Tyuiu.SmirnovaYV.Sprint6.Task0.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds=new DataService();
            double res = ds.Calculate(3);
            double wait=0.722;
            Assert.AreEqual(wait, res);
        }
    }
}
