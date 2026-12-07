using Tyuiu.SmirnovaYV.Sprint6.Task6.V6.Lib;
namespace Tyuiu.SmirnovaYV.Sprint6.Task6.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds= new DataService();
            string tempFilePath = Path.GetTempFileName();
            string[] testLines ={
                "veriri ne veriti",
                "Brave boys",
                "bath bat",
                "cat and bug"
            };
            File.WriteAllLines(tempFilePath, testLines);
            string result = ds.CollectTextFromFile(tempFilePath);
            string waitResult = "Brave boys bath bat bug ";
            Assert.AreEqual(waitResult, result);
            File.Delete(tempFilePath);
        }
    }
}
