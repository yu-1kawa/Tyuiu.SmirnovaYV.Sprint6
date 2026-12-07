using tyuiu.cources.programming.interfaces.Sprint6;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
namespace Tyuiu.SmirnovaYV.Sprint6.Task5.V1.Lib
{
    public class DataService : ISprint6Task5V1
    {
        public int len = 0;
        public double[] LoadFromDataFile(string path)
        {
            using(StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line=reader.ReadLine()) != null)
                {
                    len++;
                }
            }
            double[] numsArray = new double[len];
            int index = 0;
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while((line=reader.ReadLine()) != null)
                {
                    numsArray[index]=Convert.ToDouble(line.Replace('.',','));
                    index++;
                }
            }
            numsArray = numsArray
            .Where(val=>val>0)
            .Select(val=>Math.Round(val,3))
            .ToArray();
            return numsArray;
        }
    }
}
