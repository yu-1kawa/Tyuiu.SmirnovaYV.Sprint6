using Tyuiu.SmirnovaYV.Sprint6.Task3.V19.Lib;
namespace Tyuiu.SmirnovaYV.Sprint6.Task3.V19
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        int[,] mtrx = new int[5, 5] { { 4, 32, -20, 27, 21 }, { 17, 15, -1, -2, -1 }, { -3, 18, 12, -10, 29 }, { 7, -15, 2, -8, 12 }, { -10, 25, 5, 27, 21 } };
        private void FormMain_Load(object sender, EventArgs e)
        {
            int rows = mtrx.GetUpperBound(0) + 1;
            int columns = mtrx.Length / rows;
            dataGridViewMatrix_SYV.ColumnCount=columns;
            dataGridViewMatrix_SYV.RowCount=rows;
            for (int i=0; i<columns;i++)
            {
                dataGridViewMatrix_SYV.Columns[i].Width = 50;
            }
            for (int i =0; i<rows;i++)
            {
                for (int j=0;j<columns;j++)
                {
                    dataGridViewMatrix_SYV.Rows[i].Cells[j].Value = Convert.ToString(mtrx[i, j]);
                }
            }
        }
        private void buttonDone_Click(object sender, EventArgs e)
        {
            int[,] sortedMatrix = ds.Calculate(mtrx);
            if(dataGridViewResult_SYV.ColumnCount==0)
            {
                dataGridViewResult_SYV.ColumnCount = 5;
            }
            for (int i=0;i<sortedMatrix.GetLength(0);i++)
            {
                dataGridViewResult_SYV.Rows.Add();
                for( int j=0;j< sortedMatrix.GetLength(1);j++)
                {
                    dataGridViewResult_SYV.Rows[i].Cells[j].Value = Convert.ToString(sortedMatrix[i, j]);
                }
            }
        }
        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 Выполнила студентка группы АСОиУб-26-1 Смирнова Юлия Валерьевна", "Сообщение");

        }
    }
}
