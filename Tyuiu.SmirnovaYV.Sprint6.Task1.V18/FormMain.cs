using System.Drawing.Text;
using Tyuiu.SmirnovaYV.Sprint6.Task1.V18.Lib;
namespace Tyuiu.SmirnovaYV.Sprint6.Task1.V18
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds= new DataService();
        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_SYV.Text);
                int stopStep = Convert.ToInt32(textBoxEnd_SYV.Text);
                string strLine;
                int len = ds.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray;
                valueArray = new double[len];
                valueArray = ds.GetMassFunction(startStep, stopStep);
                textBoxResult_SYV.Text = "";
                textBoxResult_SYV.AppendText("+----------+-----------+" +Environment.NewLine);
                textBoxResult_SYV.AppendText("|     X    |    f(x)   |" + Environment.NewLine);
                textBoxResult_SYV.AppendText("+----------+-----------+" + Environment.NewLine);
                for (int i=0; i<=len-1;i++)
                {
                    strLine = String.Format("|{0,5:d}     |   {1,5:f2}   |", startStep, valueArray[i]);
                    textBoxResult_SYV.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }
                textBoxResult_SYV.AppendText("+----------+-----------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнила студентка группы АСОиУб-26-1 Смирнова Юлия Валерьевна", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
