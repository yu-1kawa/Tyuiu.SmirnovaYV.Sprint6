using Tyuiu.SmirnovaYV.Sprint6.Task6.V6.Lib;
namespace Tyuiu.SmirnovaYV.Sprint6.Task6.V6
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        string openFilePath;
        DataService ds= new DataService();
        private void buttonDone_SYV_Click(object sender, EventArgs e)
        {
            textBoxOutput_SYV.Text = ds.CollectTextFromFile(openFilePath);
        }
        private void buttonHelp_SYV_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
        private void buttonOpenFile_SYV_Click(Object sender, EventArgs e)
        {
            openFileDialogTask.ShowDialog();
            openFilePath = openFileDialogTask.FileName;
            textBoxInput_SYV.Text=File.ReadAllText(openFilePath);
            groupBoxOutput_SYV.Text = groupBoxOutput_SYV.Text + " " + openFileDialogTask.FileName;
            buttonDone_SYV.Enabled = true;
        }
    }
}
