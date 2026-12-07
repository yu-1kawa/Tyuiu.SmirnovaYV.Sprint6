using tyuiu.cources.programming.interfaces.Sprint6;
using System.IO;
namespace Tyuiu.SmirnovaYV.Sprint6.Task6.V6.Lib
{
    public class DataService : ISprint6Task6V6
    {
        public string CollectTextFromFile(string path)
        {
            string resStr = "";
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while((line=reader.ReadLine())!=null)
                {
                    string[]words=line.Split(new char[]{' ',',','.','!','?',';',':'},StringSplitOptions.RemoveEmptyEntries);
                    foreach(string word in words)
                    {
                        if (word.Contains("b",StringComparison.OrdinalIgnoreCase))
                        {
                            resStr = resStr + word + " ";
                        }
                    }
                    
                }
            }
            return resStr;
        }
    }
}
