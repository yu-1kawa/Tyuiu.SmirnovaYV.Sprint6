using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.SmirnovaYV.Sprint6.Task7.V18.Lib
{
    public class DataService : ISprint6Task7V18
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;
            int columns = lines[0].Split(';').Length;
            int[,] matrix = new int[rows, columns];
            for (int i=0; i < rows;i++)
            {
                string[] nums = lines[i].Split(";");
                for (int j=0; j < columns; j++)
                {
                    matrix[i,j]=Convert.ToInt32(nums[j]);
                }
            }
            int targetCol = 8;
            for (int r=0;r<rows;r++)
            {
                if (targetCol<columns)
                {
                    if (matrix[r,targetCol]!=11)
                    {
                        matrix[r, targetCol] = 11;
                    }
                }
            }
            return matrix;
        }
    }
}
