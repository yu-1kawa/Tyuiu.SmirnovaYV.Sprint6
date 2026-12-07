using Tyuiu.SmirnovaYV.Sprint6.Task7.V18.Lib;
namespace Tyuiu.SmirnovaYV.Sprint6.Task7.V18
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        string openFilePath;


        private void buttonOpenFile_Click(object sender, EventArgs e)
        {

            openFileDialogTask_SYV.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";

            if (openFileDialogTask_SYV.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask_SYV.FileName;


                string[] lines = File.ReadAllLines(openFilePath);
                int rows = lines.Length;
                int columns = lines[0].Split(';').Length;


                dataGridViewInMatrix_SYV.ColumnCount = columns;
                dataGridViewInMatrix_SYV.RowCount = rows;

                for (int i = 0; i < columns; i++) dataGridViewInMatrix_SYV.Columns[i].Width = 40;

                // Заполняем левую таблицу
                for (int r = 0; r < rows; r++)
                {
                    string[] nums = lines[r].Split(';');
                    for (int c = 0; c < columns; c++)
                    {
                        dataGridViewInMatrix_SYV.Rows[r].Cells[c].Value = nums[c];
                    }
                }

                buttonDone_SYV.Enabled = true;
            }
        }


        private void buttonDone_Click(object sender, EventArgs e)
        {

            int[,] result = ds.GetMatrix(openFilePath);

            int rows = result.GetLength(0);
            int columns = result.GetLength(1);


            dataGridViewOutMatrix_SYV.ColumnCount = columns;
            dataGridViewOutMatrix_SYV.RowCount = rows;

            for (int i = 0; i < columns; i++) dataGridViewOutMatrix_SYV.Columns[i].Width = 40;


            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    dataGridViewOutMatrix_SYV.Rows[r].Cells[c].Value = result[r, c];
                }
            }

            buttonSave_SYV.Enabled = true;
        }


        private void buttonSaveFile_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix_SYV.FileName = "OutPutFileTask7.csv";
            saveFileDialogMatrix_SYV.InitialDirectory = Directory.GetCurrentDirectory();

            if (saveFileDialogMatrix_SYV.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialogMatrix_SYV.FileName;

                using (StreamWriter sw = new StreamWriter(path))
                {
                    for (int r = 0; r < dataGridViewOutMatrix_SYV.RowCount; r++)
                    {
                        string str = "";
                        for (int c = 0; c < dataGridViewOutMatrix_SYV.ColumnCount; c++)
                        {
                            str += dataGridViewOutMatrix_SYV.Rows[r].Cells[c].Value.ToString();

                            if (c != dataGridViewOutMatrix_SYV.ColumnCount - 1)
                            {
                                str += ";";
                            }
                        }
                        sw.WriteLine(str);
                    }
                }
                MessageBox.Show("Файл успешно сохранен!", "Сообщение");
            }
        }


        private void buttonHelp_Click(object sender, EventArgs e)
        {
            
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();


        }
    }
}
