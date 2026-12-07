using Tyuiu.SmirnovaYV.Sprint6.Task5.V1.Lib;
using System.IO;
namespace Tyuiu.SmirnovaYV.Sprint6.Task5.V1.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
             DataService ds = new DataService();
            string tempFilePath = Path.GetTempFileName();
            string[] testLines = { "10", "-5", "2.3456", "0", "-1.5", "25" };
            File.WriteAllLines(tempFilePath, testLines);
            double[] result= ds.LoadFromDataFile(tempFilePath);
            double[] waitArray = { 10, 2.346, 25 };
            CollectionAssert.AreEqual(waitArray,result);
            File.Delete(tempFilePath);
        }
    }
}
