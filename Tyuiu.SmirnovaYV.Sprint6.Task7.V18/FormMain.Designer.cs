namespace Tyuiu.SmirnovaYV.Sprint6.Task7.V18
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            panelCondition_SYV = new Panel();
            buttonSave_SYV = new Button();
            buttonHelp_SYV = new Button();
            buttonDone_SYV = new Button();
            buttonOpenFile_SYV = new Button();
            groupBoxCondition_SYV = new GroupBox();
            textBoxConditions_SYV = new TextBox();
            panelnput_SYV = new Panel();
            groupBoxInput_SYV = new GroupBox();
            dataGridViewInMatrix_SYV = new DataGridView();
            splitter1 = new Splitter();
            panelOutPut = new Panel();
            groupBoxOutput_SYV = new GroupBox();
            dataGridViewOutMatrix_SYV = new DataGridView();
            textBoxOutput_SYV = new TextBox();
            saveFileDialogMatrix_SYV = new SaveFileDialog();
            openFileDialogTask_SYV = new OpenFileDialog();
            toolTip = new ToolTip(components);
            panelCondition_SYV.SuspendLayout();
            groupBoxCondition_SYV.SuspendLayout();
            panelnput_SYV.SuspendLayout();
            groupBoxInput_SYV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInMatrix_SYV).BeginInit();
            panelOutPut.SuspendLayout();
            groupBoxOutput_SYV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutMatrix_SYV).BeginInit();
            SuspendLayout();
            // 
            // panelCondition_SYV
            // 
            panelCondition_SYV.Controls.Add(buttonSave_SYV);
            panelCondition_SYV.Controls.Add(buttonHelp_SYV);
            panelCondition_SYV.Controls.Add(buttonDone_SYV);
            panelCondition_SYV.Controls.Add(buttonOpenFile_SYV);
            panelCondition_SYV.Controls.Add(groupBoxCondition_SYV);
            panelCondition_SYV.Dock = DockStyle.Top;
            panelCondition_SYV.Location = new Point(0, 0);
            panelCondition_SYV.Name = "panelCondition_SYV";
            panelCondition_SYV.Size = new Size(1021, 164);
            panelCondition_SYV.TabIndex = 0;
            // 
            // buttonSave_SYV
            // 
            buttonSave_SYV.Enabled = false;
            buttonSave_SYV.FlatStyle = FlatStyle.Flat;
            buttonSave_SYV.Image = (Image)resources.GetObject("buttonSave_SYV.Image");
            buttonSave_SYV.Location = new Point(248, -5);
            buttonSave_SYV.Name = "buttonSave_SYV";
            buttonSave_SYV.Size = new Size(74, 80);
            buttonSave_SYV.TabIndex = 2;
            buttonSave_SYV.UseVisualStyleBackColor = true;
            buttonSave_SYV.Click += buttonSaveFile_Click;
            // 
            // buttonHelp_SYV
            // 
            buttonHelp_SYV.Image = (Image)resources.GetObject("buttonHelp_SYV.Image");
            buttonHelp_SYV.ImageAlign = ContentAlignment.MiddleRight;
            buttonHelp_SYV.Location = new Point(916, 12);
            buttonHelp_SYV.Name = "buttonHelp_SYV";
            buttonHelp_SYV.Size = new Size(84, 71);
            buttonHelp_SYV.TabIndex = 1;
            buttonHelp_SYV.UseVisualStyleBackColor = true;
            buttonHelp_SYV.Click += buttonHelp_Click;
            // 
            // buttonDone_SYV
            // 
            buttonDone_SYV.Enabled = false;
            buttonDone_SYV.FlatStyle = FlatStyle.Flat;
            buttonDone_SYV.Image = (Image)resources.GetObject("buttonDone_SYV.Image");
            buttonDone_SYV.Location = new Point(111, 0);
            buttonDone_SYV.Name = "buttonDone_SYV";
            buttonDone_SYV.Size = new Size(86, 75);
            buttonDone_SYV.TabIndex = 1;
            buttonDone_SYV.UseVisualStyleBackColor = true;
            buttonDone_SYV.Click += buttonDone_Click;
            // 
            // buttonOpenFile_SYV
            // 
            buttonOpenFile_SYV.Image = (Image)resources.GetObject("buttonOpenFile_SYV.Image");
            buttonOpenFile_SYV.Location = new Point(7, 10);
            buttonOpenFile_SYV.Name = "buttonOpenFile_SYV";
            buttonOpenFile_SYV.Size = new Size(62, 60);
            buttonOpenFile_SYV.TabIndex = 1;
            buttonOpenFile_SYV.UseVisualStyleBackColor = true;
            buttonOpenFile_SYV.Click += buttonOpenFile_Click;
            // 
            // groupBoxCondition_SYV
            // 
            groupBoxCondition_SYV.Controls.Add(textBoxConditions_SYV);
            groupBoxCondition_SYV.Location = new Point(3, 66);
            groupBoxCondition_SYV.Name = "groupBoxCondition_SYV";
            groupBoxCondition_SYV.Size = new Size(1018, 95);
            groupBoxCondition_SYV.TabIndex = 0;
            groupBoxCondition_SYV.TabStop = false;
            groupBoxCondition_SYV.Text = "Условие:";
            // 
            // textBoxConditions_SYV
            // 
            textBoxConditions_SYV.Location = new Point(6, 26);
            textBoxConditions_SYV.Multiline = true;
            textBoxConditions_SYV.Name = "textBoxConditions_SYV";
            textBoxConditions_SYV.ReadOnly = true;
            textBoxConditions_SYV.Size = new Size(1000, 66);
            textBoxConditions_SYV.TabIndex = 0;
            textBoxConditions_SYV.Text = resources.GetString("textBoxConditions_SYV.Text");
            // 
            // panelnput_SYV
            // 
            panelnput_SYV.Controls.Add(groupBoxInput_SYV);
            panelnput_SYV.Controls.Add(splitter1);
            panelnput_SYV.Dock = DockStyle.Left;
            panelnput_SYV.Location = new Point(0, 164);
            panelnput_SYV.Name = "panelnput_SYV";
            panelnput_SYV.Size = new Size(510, 383);
            panelnput_SYV.TabIndex = 0;
            // 
            // groupBoxInput_SYV
            // 
            groupBoxInput_SYV.Controls.Add(dataGridViewInMatrix_SYV);
            groupBoxInput_SYV.Dock = DockStyle.Fill;
            groupBoxInput_SYV.Location = new Point(4, 0);
            groupBoxInput_SYV.Name = "groupBoxInput_SYV";
            groupBoxInput_SYV.Size = new Size(506, 383);
            groupBoxInput_SYV.TabIndex = 1;
            groupBoxInput_SYV.TabStop = false;
            groupBoxInput_SYV.Text = "Ввод";
            // 
            // dataGridViewInMatrix_SYV
            // 
            dataGridViewInMatrix_SYV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInMatrix_SYV.ColumnHeadersVisible = false;
            dataGridViewInMatrix_SYV.Dock = DockStyle.Fill;
            dataGridViewInMatrix_SYV.Location = new Point(3, 23);
            dataGridViewInMatrix_SYV.Name = "dataGridViewInMatrix_SYV";
            dataGridViewInMatrix_SYV.RowHeadersVisible = false;
            dataGridViewInMatrix_SYV.RowHeadersWidth = 51;
            dataGridViewInMatrix_SYV.Size = new Size(500, 357);
            dataGridViewInMatrix_SYV.TabIndex = 0;
            // 
            // splitter1
            // 
            splitter1.Location = new Point(0, 0);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(4, 383);
            splitter1.TabIndex = 0;
            splitter1.TabStop = false;
            // 
            // panelOutPut
            // 
            panelOutPut.Controls.Add(groupBoxOutput_SYV);
            panelOutPut.Dock = DockStyle.Right;
            panelOutPut.Location = new Point(510, 164);
            panelOutPut.Name = "panelOutPut";
            panelOutPut.Size = new Size(511, 383);
            panelOutPut.TabIndex = 0;
            // 
            // groupBoxOutput_SYV
            // 
            groupBoxOutput_SYV.Controls.Add(dataGridViewOutMatrix_SYV);
            groupBoxOutput_SYV.Controls.Add(textBoxOutput_SYV);
            groupBoxOutput_SYV.Dock = DockStyle.Fill;
            groupBoxOutput_SYV.Location = new Point(0, 0);
            groupBoxOutput_SYV.Name = "groupBoxOutput_SYV";
            groupBoxOutput_SYV.Size = new Size(511, 383);
            groupBoxOutput_SYV.TabIndex = 0;
            groupBoxOutput_SYV.TabStop = false;
            groupBoxOutput_SYV.Text = "Вывод";
            // 
            // dataGridViewOutMatrix_SYV
            // 
            dataGridViewOutMatrix_SYV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOutMatrix_SYV.ColumnHeadersVisible = false;
            dataGridViewOutMatrix_SYV.Dock = DockStyle.Fill;
            dataGridViewOutMatrix_SYV.Location = new Point(3, 23);
            dataGridViewOutMatrix_SYV.Name = "dataGridViewOutMatrix_SYV";
            dataGridViewOutMatrix_SYV.RowHeadersVisible = false;
            dataGridViewOutMatrix_SYV.RowHeadersWidth = 51;
            dataGridViewOutMatrix_SYV.Size = new Size(505, 357);
            dataGridViewOutMatrix_SYV.TabIndex = 1;
            // 
            // textBoxOutput_SYV
            // 
            textBoxOutput_SYV.Dock = DockStyle.Fill;
            textBoxOutput_SYV.Location = new Point(3, 23);
            textBoxOutput_SYV.Multiline = true;
            textBoxOutput_SYV.Name = "textBoxOutput_SYV";
            textBoxOutput_SYV.ReadOnly = true;
            textBoxOutput_SYV.ScrollBars = ScrollBars.Vertical;
            textBoxOutput_SYV.Size = new Size(505, 357);
            textBoxOutput_SYV.TabIndex = 0;
            // 
            // openFileDialogTask_SYV
            // 
            openFileDialogTask_SYV.FileName = "openFileDialog1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1021, 547);
            Controls.Add(panelOutPut);
            Controls.Add(panelnput_SYV);
            Controls.Add(panelCondition_SYV);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт6|Таск7|Вариант18|Смирнова Ю.В.";
            panelCondition_SYV.ResumeLayout(false);
            groupBoxCondition_SYV.ResumeLayout(false);
            groupBoxCondition_SYV.PerformLayout();
            panelnput_SYV.ResumeLayout(false);
            groupBoxInput_SYV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInMatrix_SYV).EndInit();
            panelOutPut.ResumeLayout(false);
            groupBoxOutput_SYV.ResumeLayout(false);
            groupBoxOutput_SYV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutMatrix_SYV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelCondition_SYV;
        private Panel panelnput_SYV;
        private Panel panelOutPut;
        private Button buttonHelp_SYV;
        private Button buttonDone_SYV;
        private Button buttonOpenFile_SYV;
        private GroupBox groupBoxCondition_SYV;
        private Splitter splitter1;
        private TextBox textBoxConditions_SYV;
        private GroupBox groupBoxInput_SYV;
        private GroupBox groupBoxOutput_SYV;
        private TextBox textBoxOutput_SYV;
        private OpenFileDialog openFileDialogTask;
        private ToolTip toolTip1;
        private Button buttonSave_SYV;
        private DataGridView dataGridViewInMatrix_SYV;
        private DataGridView dataGridViewOutMatrix_SYV;
        private SaveFileDialog saveFileDialogMatrix_SYV;
        private OpenFileDialog openFileDialogTask_SYV;
        private ToolTip toolTip;
    }
}
