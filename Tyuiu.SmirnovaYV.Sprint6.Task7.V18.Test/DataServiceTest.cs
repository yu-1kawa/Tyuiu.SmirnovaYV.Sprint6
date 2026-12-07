using Tyuiu.SmirnovaYV.Sprint6.Task7.V18.Lib;
namespace Tyuiu.SmirnovaYV.Sprint6.Task7.V18.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();
            string tempFilePath = Path.GetTempFileName();
            string[] testLines = {
                "1;2;3;4;5;6;7;8;0;10", 
                "1;2;3;4;5;6;7;8;11;10",
                "1;2;3;4;5;6;7;8;-5;10", 
                "1;2;3;4;5;6;7;8;20;10", 
                "1;2;3;4;5;6;7;8;5;10", 
                "1;2;3;4;5;6;7;8;0;10", 
                "1;2;3;4;5;6;7;8;-10;10", 
                "1;2;3;4;5;6;7;8;5;10", 
                "1;2;3;4;5;6;7;8;0;10", 
                "1;2;3;4;5;6;7;8;7;10" 
            };
            File.WriteAllLines(tempFilePath, testLines);
            int[,] result = ds.GetMatrix(tempFilePath);
            int[,] waitMatrix = new int[,]
            {
                { 1, 2, 3, 4, 5, 6, 7, 8, 11, 10 },
                { 1, 2, 3, 4, 5, 6, 7, 8, 11, 10 },
                { 1, 2, 3, 4, 5, 6, 7, 8, 11, 10 },
                { 1, 2, 3, 4, 5, 6, 7, 8, 11, 10 },
                { 1, 2, 3, 4, 5, 6, 7, 8, 11, 10 },
                { 1, 2, 3, 4, 5, 6, 7, 8, 11, 10 },
                { 1, 2, 3, 4, 5, 6, 7, 8, 11, 10 },
                { 1, 2, 3, 4, 5, 6, 7, 8, 11, 10 },
                { 1, 2, 3, 4, 5, 6, 7, 8, 11, 10 },
                { 1, 2, 3, 4, 5, 6, 7, 8, 11, 10 }
            };
            CollectionAssert.AreEqual(waitMatrix, result);
            File.Delete(tempFilePath);
        }
    }
}
