namespace Tyuiu.SmirnovaYV.Sprint6.Task4.V25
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            groupBoxCondition_SYV = new GroupBox();
            textBoxCondition_SYV = new TextBox();
            groupBoxInput_SYV = new GroupBox();
            labelEnd_SYV = new Label();
            labelStart_SYV = new Label();
            textBoxEnd_SYV = new TextBox();
            textBoxStart_SYV = new TextBox();
            groupBoxOutput_SYV = new GroupBox();
            textBoxResult_SYV = new TextBox();
            chartFunction_SYV = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonDone_SYV = new Button();
            buttonSave_SYV = new Button();
            buttonHelp_SYV = new Button();
            panelTop_SYV = new Panel();
            panelLeft_SYV = new Panel();
            splitter1 = new Splitter();
            panel1 = new Panel();
            groupBoxCondition_SYV.SuspendLayout();
            groupBoxInput_SYV.SuspendLayout();
            groupBoxOutput_SYV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_SYV).BeginInit();
            panelTop_SYV.SuspendLayout();
            panelLeft_SYV.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_SYV
            // 
            groupBoxCondition_SYV.Controls.Add(textBoxCondition_SYV);
            groupBoxCondition_SYV.Location = new Point(12, 12);
            groupBoxCondition_SYV.Name = "groupBoxCondition_SYV";
            groupBoxCondition_SYV.Size = new Size(559, 132);
            groupBoxCondition_SYV.TabIndex = 0;
            groupBoxCondition_SYV.TabStop = false;
            groupBoxCondition_SYV.Text = "Условие";
            // 
            // textBoxCondition_SYV
            // 
            textBoxCondition_SYV.Location = new Point(3, 22);
            textBoxCondition_SYV.Multiline = true;
            textBoxCondition_SYV.Name = "textBoxCondition_SYV";
            textBoxCondition_SYV.ReadOnly = true;
            textBoxCondition_SYV.Size = new Size(547, 104);
            textBoxCondition_SYV.TabIndex = 0;
            textBoxCondition_SYV.Text = resources.GetString("textBoxCondition_SYV.Text");
            // 
            // groupBoxInput_SYV
            // 
            groupBoxInput_SYV.Controls.Add(labelEnd_SYV);
            groupBoxInput_SYV.Controls.Add(labelStart_SYV);
            groupBoxInput_SYV.Controls.Add(textBoxEnd_SYV);
            groupBoxInput_SYV.Controls.Add(textBoxStart_SYV);
            groupBoxInput_SYV.Location = new Point(577, 34);
            groupBoxInput_SYV.Name = "groupBoxInput_SYV";
            groupBoxInput_SYV.Size = new Size(337, 103);
            groupBoxInput_SYV.TabIndex = 1;
            groupBoxInput_SYV.TabStop = false;
            groupBoxInput_SYV.Text = "Ввод данных";
            // 
            // labelEnd_SYV
            // 
            labelEnd_SYV.AutoSize = true;
            labelEnd_SYV.Location = new Point(206, 29);
            labelEnd_SYV.Name = "labelEnd_SYV";
            labelEnd_SYV.Size = new Size(94, 20);
            labelEnd_SYV.TabIndex = 3;
            labelEnd_SYV.Text = "Конец шага:";
            // 
            // labelStart_SYV
            // 
            labelStart_SYV.AutoSize = true;
            labelStart_SYV.Location = new Point(8, 29);
            labelStart_SYV.Name = "labelStart_SYV";
            labelStart_SYV.Size = new Size(88, 20);
            labelStart_SYV.TabIndex = 2;
            labelStart_SYV.Text = "Старт шага:";
            // 
            // textBoxEnd_SYV
            // 
            textBoxEnd_SYV.Location = new Point(206, 55);
            textBoxEnd_SYV.Name = "textBoxEnd_SYV";
            textBoxEnd_SYV.Size = new Size(125, 27);
            textBoxEnd_SYV.TabIndex = 1;
            // 
            // textBoxStart_SYV
            // 
            textBoxStart_SYV.Location = new Point(6, 55);
            textBoxStart_SYV.Name = "textBoxStart_SYV";
            textBoxStart_SYV.Size = new Size(125, 27);
            textBoxStart_SYV.TabIndex = 0;
            // 
            // groupBoxOutput_SYV
            // 
            groupBoxOutput_SYV.Controls.Add(textBoxResult_SYV);
            groupBoxOutput_SYV.Dock = DockStyle.Fill;
            groupBoxOutput_SYV.Location = new Point(0, 0);
            groupBoxOutput_SYV.Name = "groupBoxOutput_SYV";
            groupBoxOutput_SYV.Size = new Size(547, 407);
            groupBoxOutput_SYV.TabIndex = 2;
            groupBoxOutput_SYV.TabStop = false;
            groupBoxOutput_SYV.Text = "Вывод данных";
            // 
            // textBoxResult_SYV
            // 
            textBoxResult_SYV.Dock = DockStyle.Fill;
            textBoxResult_SYV.Location = new Point(3, 23);
            textBoxResult_SYV.Multiline = true;
            textBoxResult_SYV.Name = "textBoxResult_SYV";
            textBoxResult_SYV.ReadOnly = true;
            textBoxResult_SYV.ScrollBars = ScrollBars.Vertical;
            textBoxResult_SYV.Size = new Size(541, 381);
            textBoxResult_SYV.TabIndex = 0;
            // 
            // chartFunction_SYV
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction_SYV.ChartAreas.Add(chartArea1);
            chartFunction_SYV.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartFunction_SYV.Legends.Add(legend1);
            chartFunction_SYV.Location = new Point(0, 0);
            chartFunction_SYV.Name = "chartFunction_SYV";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction_SYV.Series.Add(series1);
            chartFunction_SYV.Size = new Size(735, 407);
            chartFunction_SYV.TabIndex = 3;
            chartFunction_SYV.Text = "chart1";
            title1.Name = "Math.Cos(x) + (4 * x / 2) - Math.Sin(x) * 3 * x ";
            title1.Text = "График Math.Cos(x) + (4 * x / 2) - Math.Sin(x) * 3 * x ";
            chartFunction_SYV.Titles.Add(title1);
            // 
            // buttonDone_SYV
            // 
            buttonDone_SYV.BackColor = Color.Green;
            buttonDone_SYV.ForeColor = SystemColors.ControlText;
            buttonDone_SYV.Location = new Point(920, 60);
            buttonDone_SYV.Name = "buttonDone_SYV";
            buttonDone_SYV.Size = new Size(112, 77);
            buttonDone_SYV.TabIndex = 4;
            buttonDone_SYV.Text = "Выполнить";
            buttonDone_SYV.UseVisualStyleBackColor = false;
            buttonDone_SYV.Click += buttonDone_Click;
            // 
            // buttonSave_SYV
            // 
            buttonSave_SYV.BackColor = Color.FromArgb(0, 192, 192);
            buttonSave_SYV.Location = new Point(1035, 60);
            buttonSave_SYV.Name = "buttonSave_SYV";
            buttonSave_SYV.Size = new Size(103, 77);
            buttonSave_SYV.TabIndex = 5;
            buttonSave_SYV.Text = "Сохранить";
            buttonSave_SYV.UseVisualStyleBackColor = false;
            buttonSave_SYV.Click += buttonSave_SYV_Click;
            // 
            // buttonHelp_SYV
            // 
            buttonHelp_SYV.BackColor = Color.RoyalBlue;
            buttonHelp_SYV.Location = new Point(1144, 60);
            buttonHelp_SYV.Name = "buttonHelp_SYV";
            buttonHelp_SYV.Size = new Size(126, 77);
            buttonHelp_SYV.TabIndex = 6;
            buttonHelp_SYV.Text = "Справка";
            buttonHelp_SYV.UseVisualStyleBackColor = false;
            buttonHelp_SYV.Click += buttonHelp_Click;
            // 
            // panelTop_SYV
            // 
            panelTop_SYV.Controls.Add(groupBoxCondition_SYV);
            panelTop_SYV.Controls.Add(buttonHelp_SYV);
            panelTop_SYV.Controls.Add(groupBoxInput_SYV);
            panelTop_SYV.Controls.Add(buttonSave_SYV);
            panelTop_SYV.Controls.Add(buttonDone_SYV);
            panelTop_SYV.Dock = DockStyle.Top;
            panelTop_SYV.Location = new Point(0, 0);
            panelTop_SYV.Name = "panelTop_SYV";
            panelTop_SYV.Size = new Size(1282, 146);
            panelTop_SYV.TabIndex = 7;
            // 
            // panelLeft_SYV
            // 
            panelLeft_SYV.Controls.Add(splitter1);
            panelLeft_SYV.Controls.Add(groupBoxOutput_SYV);
            panelLeft_SYV.Dock = DockStyle.Left;
            panelLeft_SYV.Location = new Point(0, 146);
            panelLeft_SYV.Name = "panelLeft_SYV";
            panelLeft_SYV.Size = new Size(547, 407);
            panelLeft_SYV.TabIndex = 8;
            // 
            // splitter1
            // 
            splitter1.Location = new Point(0, 0);
            splitter1.Name = "splitter1";
            splitter1.Size = new Size(4, 407);
            splitter1.TabIndex = 3;
            splitter1.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(chartFunction_SYV);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(547, 146);
            panel1.Name = "panel1";
            panel1.Size = new Size(735, 407);
            panel1.TabIndex = 9;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1282, 553);
            Controls.Add(panel1);
            Controls.Add(panelLeft_SYV);
            Controls.Add(panelTop_SYV);
            MinimumSize = new Size(1300, 600);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт6|Таск4|Вариант25|Смирнова Ю.В.";
            groupBoxCondition_SYV.ResumeLayout(false);
            groupBoxCondition_SYV.PerformLayout();
            groupBoxInput_SYV.ResumeLayout(false);
            groupBoxInput_SYV.PerformLayout();
            groupBoxOutput_SYV.ResumeLayout(false);
            groupBoxOutput_SYV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction_SYV).EndInit();
            panelTop_SYV.ResumeLayout(false);
            panelLeft_SYV.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_SYV;
        private GroupBox groupBoxInput_SYV;
        private GroupBox groupBoxOutput_SYV;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction_SYV;
        private Button buttonDone_SYV;
        private Button buttonSave_SYV;
        private TextBox textBoxCondition_SYV;
        private TextBox textBoxResult_SYV;
        private Label labelStart_SYV;
        private TextBox textBoxEnd_SYV;
        private TextBox textBoxStart_SYV;
        private Label labelEnd_SYV;
        private Button buttonHelp_SYV;
        private Panel panelTop_SYV;
        private Panel panelLeft_SYV;
        private Panel panel1;
        private Splitter splitter1;
    }
}
