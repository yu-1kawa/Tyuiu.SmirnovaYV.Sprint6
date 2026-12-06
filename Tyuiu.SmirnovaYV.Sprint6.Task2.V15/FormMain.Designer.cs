namespace Tyuiu.SmirnovaYV.Sprint6.Task2.V15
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            groupBoxCondition = new GroupBox();
            textBoxCondition_SYV = new TextBox();
            groupBoxInput = new GroupBox();
            labelEnd = new Label();
            labelStart = new Label();
            textBoxEnd_SYV = new TextBox();
            textBoxStart_SYV = new TextBox();
            buttonHelp = new Button();
            buttonDone = new Button();
            groupBoxOutput = new GroupBox();
            chartFunction = new System.Windows.Forms.DataVisualization.Charting.Chart();
            dataGridViewFunction = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            groupBoxCondition.SuspendLayout();
            groupBoxInput.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition
            // 
            groupBoxCondition.Controls.Add(textBoxCondition_SYV);
            groupBoxCondition.Location = new Point(12, 28);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Size = new Size(679, 221);
            groupBoxCondition.TabIndex = 0;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие";
            // 
            // textBoxCondition_SYV
            // 
            textBoxCondition_SYV.Location = new Point(23, 26);
            textBoxCondition_SYV.Multiline = true;
            textBoxCondition_SYV.Name = "textBoxCondition_SYV";
            textBoxCondition_SYV.ReadOnly = true;
            textBoxCondition_SYV.Size = new Size(609, 150);
            textBoxCondition_SYV.TabIndex = 0;
            textBoxCondition_SYV.Text = "Протабулировать функцию (2*Sin(x)).(3*х+1,2)+Cos(x)-7*x*2 на заданном диапазоне.\r\nРезультат вывести в DataGrindView и построить график функции.\r\n";
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(labelEnd);
            groupBoxInput.Controls.Add(labelStart);
            groupBoxInput.Controls.Add(textBoxEnd_SYV);
            groupBoxInput.Controls.Add(textBoxStart_SYV);
            groupBoxInput.Location = new Point(12, 282);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(424, 156);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Ввод данных";
            // 
            // labelEnd
            // 
            labelEnd.AutoSize = true;
            labelEnd.Location = new Point(258, 75);
            labelEnd.Name = "labelEnd";
            labelEnd.Size = new Size(94, 20);
            labelEnd.TabIndex = 3;
            labelEnd.Text = "Конец шага:";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(30, 75);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(88, 20);
            labelStart.TabIndex = 2;
            labelStart.Text = "Старт шага:";
            // 
            // textBoxEnd_SYV
            // 
            textBoxEnd_SYV.Location = new Point(258, 109);
            textBoxEnd_SYV.Name = "textBoxEnd_SYV";
            textBoxEnd_SYV.Size = new Size(125, 27);
            textBoxEnd_SYV.TabIndex = 1;
            // 
            // textBoxStart_SYV
            // 
            textBoxStart_SYV.Location = new Point(30, 109);
            textBoxStart_SYV.Name = "textBoxStart_SYV";
            textBoxStart_SYV.Size = new Size(125, 27);
            textBoxStart_SYV.TabIndex = 0;
            // 
            // buttonHelp
            // 
            buttonHelp.BackColor = Color.DeepSkyBlue;
            buttonHelp.Location = new Point(442, 349);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(108, 89);
            buttonHelp.TabIndex = 2;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = false;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // buttonDone
            // 
            buttonDone.BackColor = Color.SeaGreen;
            buttonDone.Location = new Point(576, 349);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(115, 69);
            buttonDone.TabIndex = 3;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;
            buttonDone.MouseDown += buttonDone_MouseDown;
            buttonDone.MouseEnter += buttonDone_MouseEnter;
            buttonDone.MouseLeave += buttonDone_MouseLeave;
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(chartFunction);
            groupBoxOutput.Controls.Add(dataGridViewFunction);
            groupBoxOutput.Location = new Point(697, 38);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(523, 409);
            groupBoxOutput.TabIndex = 4;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных";
            // 
            // chartFunction
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction.Legends.Add(legend1);
            chartFunction.Location = new Point(179, 16);
            chartFunction.Name = "chartFunction";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "F(X)";
            chartFunction.Series.Add(series1);
            chartFunction.Size = new Size(331, 384);
            chartFunction.TabIndex = 1;
            chartFunction.Text = "F(X)";
            // 
            // dataGridViewFunction
            // 
            dataGridViewFunction.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2 });
            dataGridViewFunction.Location = new Point(6, 26);
            dataGridViewFunction.Name = "dataGridViewFunction";
            dataGridViewFunction.RowHeadersVisible = false;
            dataGridViewFunction.RowHeadersWidth = 51;
            dataGridViewFunction.Size = new Size(159, 374);
            dataGridViewFunction.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "X";
            Column1.MinimumWidth = 75;
            Column1.Name = "Column1";
            Column1.Width = 75;
            // 
            // Column2
            // 
            Column2.HeaderText = "F(X)";
            Column2.MinimumWidth = 75;
            Column2.Name = "Column2";
            Column2.Width = 75;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1219, 450);
            Controls.Add(groupBoxOutput);
            Controls.Add(buttonDone);
            Controls.Add(buttonHelp);
            Controls.Add(groupBoxInput);
            Controls.Add(groupBoxCondition);
            Name = "FormMain";
            Text = "Спринт6|Таск2|Вариант15|Смирнова Ю.В.";
            groupBoxCondition.ResumeLayout(false);
            groupBoxCondition.PerformLayout();
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxOutput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartFunction).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition;
        private TextBox textBoxCondition_SYV;
        private GroupBox groupBoxInput;
        private Label labelEnd;
        private Label labelStart;
        private TextBox textBoxEnd_SYV;
        private TextBox textBoxStart_SYV;
        private Button buttonHelp;
        private Button buttonDone;
        private GroupBox groupBoxOutput;
        private DataGridView dataGridViewFunction;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
    }
}
