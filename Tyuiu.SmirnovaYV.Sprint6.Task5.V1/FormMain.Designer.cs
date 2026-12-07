namespace Tyuiu.SmirnovaYV.Sprint6.Task5.V1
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panel1 = new Panel();
            buttonHelp_SYV = new Button();
            buttonOpen_SYV = new Button();
            buttonDone_SYV = new Button();
            groupBoxConditions_SYV = new GroupBox();
            textBoxConditions_SYV = new TextBox();
            panel2 = new Panel();
            groupBoxOutput_SYV = new GroupBox();
            dataGridViewNums_SYV = new DataGridView();
            splitter1 = new Splitter();
            panel3 = new Panel();
            chartDiag_SYV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panel1.SuspendLayout();
            groupBoxConditions_SYV.SuspendLayout();
            panel2.SuspendLayout();
            groupBoxOutput_SYV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_SYV).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartDiag_SYV).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonHelp_SYV);
            panel1.Controls.Add(buttonOpen_SYV);
            panel1.Controls.Add(buttonDone_SYV);
            panel1.Controls.Add(groupBoxConditions_SYV);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 125);
            panel1.TabIndex = 0;
            // 
            // buttonHelp_SYV
            // 
            buttonHelp_SYV.BackColor = Color.FromArgb(128, 128, 255);
            buttonHelp_SYV.Location = new Point(678, 45);
            buttonHelp_SYV.Name = "buttonHelp_SYV";
            buttonHelp_SYV.Size = new Size(94, 68);
            buttonHelp_SYV.TabIndex = 3;
            buttonHelp_SYV.Text = "Справка";
            buttonHelp_SYV.UseVisualStyleBackColor = false;
            buttonHelp_SYV.Click += buttonHelp_Click;
            // 
            // buttonOpen_SYV
            // 
            buttonOpen_SYV.BackColor = Color.Cyan;
            buttonOpen_SYV.Location = new Point(578, 46);
            buttonOpen_SYV.Name = "buttonOpen_SYV";
            buttonOpen_SYV.Size = new Size(94, 67);
            buttonOpen_SYV.TabIndex = 2;
            buttonOpen_SYV.Text = "Открыть файл";
            buttonOpen_SYV.UseVisualStyleBackColor = false;
            buttonOpen_SYV.Click += buttonOpen_SYV_Click;
            // 
            // buttonDone_SYV
            // 
            buttonDone_SYV.BackColor = Color.FromArgb(0, 192, 0);
            buttonDone_SYV.Location = new Point(473, 45);
            buttonDone_SYV.Name = "buttonDone_SYV";
            buttonDone_SYV.Size = new Size(99, 68);
            buttonDone_SYV.TabIndex = 1;
            buttonDone_SYV.Text = "Выполнить";
            buttonDone_SYV.UseVisualStyleBackColor = false;
            buttonDone_SYV.Click += buttonDone_Click;
            // 
            // groupBoxConditions_SYV
            // 
            groupBoxConditions_SYV.Controls.Add(textBoxConditions_SYV);
            groupBoxConditions_SYV.Location = new Point(3, 3);
            groupBoxConditions_SYV.Name = "groupBoxConditions_SYV";
            groupBoxConditions_SYV.Size = new Size(453, 116);
            groupBoxConditions_SYV.TabIndex = 0;
            groupBoxConditions_SYV.TabStop = false;
            groupBoxConditions_SYV.Text = "Условие";
            // 
            // textBoxConditions_SYV
            // 
            textBoxConditions_SYV.Location = new Point(21, 26);
            textBoxConditions_SYV.Multiline = true;
            textBoxConditions_SYV.Name = "textBoxConditions_SYV";
            textBoxConditions_SYV.ReadOnly = true;
            textBoxConditions_SYV.Size = new Size(426, 84);
            textBoxConditions_SYV.TabIndex = 0;
            textBoxConditions_SYV.Text = "Прочитать данные из файла InPutFileTask5.V1.txt \r\nВывести в dataGridView положительные значения и построить\r\nдиаграмму по этим значениям\r\n";
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBoxOutput_SYV);
            panel2.Controls.Add(splitter1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 125);
            panel2.Name = "panel2";
            panel2.Size = new Size(250, 325);
            panel2.TabIndex = 0;
            // 
            // groupBoxOutput_SYV
            // 
            groupBoxOutput_SYV.Controls.Add(dataGridViewNums_SYV);
            groupBoxOutput_SYV.Dock = DockStyle.Fill;
            groupBoxOutput_SYV.Location = new Point(4, 0);
            groupBoxOutput_SYV.Name = "groupBoxOutput_SYV";
            groupBoxOutput_SYV.Size = new Size(246, 325);
            groupBoxOutput_SYV.TabIndex = 1;
            groupBoxOutput_SYV.TabStop = false;
            groupBoxOutput_SYV.Text = "Вывод данных";
            // 
            // dataGridViewNums_SYV
            // 
            dataGridViewNums_SYV.AllowUserToDeleteRows = false;
            dataGridViewNums_SYV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNums_SYV.ColumnHeadersVisible = false;
            dataGridViewNums_SYV.Dock = DockStyle.Fill;
            dataGridViewNums_SYV.Location = new Point(3, 23);
            dataGridViewNums_SYV.Name = "dataGridViewNums_SYV";
            dataGridViewNums_SYV.RowHeadersVisible = false;
            dataGridViewNums_SYV.RowHeadersWidth = 51;
            dataGridViewNums_SYV.Size = new Size(240, 299);
            dataGridViewNums_SYV.TabIndex = 0;
            // 
            // splitter1
            // 
            splitter1.Location = new Point(0, 0);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(4, 325);
            splitter1.TabIndex = 0;
            splitter1.TabStop = false;
            // 
            // panel3
            // 
            panel3.Controls.Add(chartDiag_SYV);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(250, 125);
            panel3.Name = "panel3";
            panel3.Size = new Size(550, 325);
            panel3.TabIndex = 0;
            // 
            // chartDiag_SYV
            // 
            chartDiag_SYV.BackImageAlignment = System.Windows.Forms.DataVisualization.Charting.ChartImageAlignmentStyle.Center;
            chartArea2.Name = "ChartArea1";
            chartDiag_SYV.ChartAreas.Add(chartArea2);
            chartDiag_SYV.Dock = DockStyle.Fill;
            legend2.Name = "Legend1";
            chartDiag_SYV.Legends.Add(legend2);
            chartDiag_SYV.Location = new Point(0, 0);
            chartDiag_SYV.Name = "chartDiag_SYV";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartDiag_SYV.Series.Add(series2);
            chartDiag_SYV.Size = new Size(550, 325);
            chartDiag_SYV.TabIndex = 0;
            chartDiag_SYV.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт6|Таск5|Вариант1|Смирнова.Ю.В";
            panel1.ResumeLayout(false);
            groupBoxConditions_SYV.ResumeLayout(false);
            groupBoxConditions_SYV.PerformLayout();
            panel2.ResumeLayout(false);
            groupBoxOutput_SYV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums_SYV).EndInit();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartDiag_SYV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBoxConditions_SYV;
        private TextBox textBoxConditions_SYV;
        private Panel panel2;
        private Splitter splitter1;
        private Panel panel3;
        private Button buttonHelp_SYV;
        private Button buttonOpen_SYV;
        private Button buttonDone_SYV;
        private GroupBox groupBoxOutput_SYV;
        private DataGridView dataGridViewNums_SYV;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiag_SYV;
    }
}
