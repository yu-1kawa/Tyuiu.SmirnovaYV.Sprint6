using Tyuiu.SmirnovaYV.Sprint6.Task5.V1.Lib;
namespace Tyuiu.SmirnovaYV.Sprint6.Task5.V1
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds= new DataService();
        string path = @"C:\DataSprint6\InPutDataFileTask5V1.txt";
        private void buttonDone_Click(object sender, EventArgs e)
        {
            dataGridViewNums_SYV.ColumnCount = 2;
            dataGridViewNums_SYV.Columns[0].Width = 20;
            dataGridViewNums_SYV.Columns[1].Width = 50;
            this.chartDiag_SYV.ChartAreas[0].AxisX.Title = "Ось Х";
            this.chartDiag_SYV.ChartAreas[0].AxisY.Title = "Ось Y";
            chartDiag_SYV.Series[0].Points.Clear();
            double[] numsMass = new double[ds.len];
            numsMass=ds.LoadFromDataFile(path);
            for (int i=0; i<numsMass.Length; i++)
            {
                dataGridViewNums_SYV.Rows.Add(Convert.ToString(i), Convert.ToString(numsMass[i]));
                chartDiag_SYV.Series[0].Points.AddXY(i, numsMass[i]);
            }
        }
        private void buttonOpen_SYV_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process txt = new System.Diagnostics.Process();
            txt.StartInfo.FileName = "notepad.exe";
            txt.StartInfo.Arguments = path;
            txt.Start();

        }
        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 5 Выполнила студентка группы АСОиУб-26-1 Смирнова Юлия Валерьевна", "Сообщение");

        }
    }
}
