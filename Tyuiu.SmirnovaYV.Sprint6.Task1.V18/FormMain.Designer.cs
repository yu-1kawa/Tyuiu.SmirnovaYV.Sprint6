namespace Tyuiu.SmirnovaYV.Sprint6.Task1.V18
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
            groupBoxCondition_SYV = new GroupBox();
            textBoxTask_SYV = new TextBox();
            groupBoxOutput_SYV = new GroupBox();
            textBoxResult_SYV = new TextBox();
            labelRes = new Label();
            groupBoxEntry_SYV = new GroupBox();
            labelEnd_SYV = new Label();
            labelStart_SYV = new Label();
            textBoxEnd_SYV = new TextBox();
            textBoxStart_SYV = new TextBox();
            buttonHelp_SYV = new Button();
            buttonDone_SYV = new Button();
            groupBoxCondition_SYV.SuspendLayout();
            groupBoxOutput_SYV.SuspendLayout();
            groupBoxEntry_SYV.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCondition_SYV
            // 
            groupBoxCondition_SYV.Controls.Add(textBoxTask_SYV);
            groupBoxCondition_SYV.Location = new Point(20, 28);
            groupBoxCondition_SYV.Name = "groupBoxCondition_SYV";
            groupBoxCondition_SYV.Size = new Size(468, 239);
            groupBoxCondition_SYV.TabIndex = 0;
            groupBoxCondition_SYV.TabStop = false;
            groupBoxCondition_SYV.Text = "Условие";
            // 
            // textBoxTask_SYV
            // 
            textBoxTask_SYV.Location = new Point(6, 26);
            textBoxTask_SYV.Multiline = true;
            textBoxTask_SYV.Name = "textBoxTask_SYV";
            textBoxTask_SYV.ReadOnly = true;
            textBoxTask_SYV.Size = new Size(456, 207);
            textBoxTask_SYV.TabIndex = 0;
            textBoxTask_SYV.Text = "Протабулировать функцию (2*Sin(x))/(3*x+1,2)+Cos(x)-7*x*2 на заданном диапазоне.\r\nРезультат вывести в виде таблицы.\r\n\r\n";
            // 
            // groupBoxOutput_SYV
            // 
            groupBoxOutput_SYV.Controls.Add(textBoxResult_SYV);
            groupBoxOutput_SYV.Controls.Add(labelRes);
            groupBoxOutput_SYV.Location = new Point(520, 41);
            groupBoxOutput_SYV.Name = "groupBoxOutput_SYV";
            groupBoxOutput_SYV.Size = new Size(260, 292);
            groupBoxOutput_SYV.TabIndex = 1;
            groupBoxOutput_SYV.TabStop = false;
            groupBoxOutput_SYV.Text = "Вывод данных";
            // 
            // textBoxResult_SYV
            // 
            textBoxResult_SYV.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResult_SYV.Location = new Point(0, 45);
            textBoxResult_SYV.Multiline = true;
            textBoxResult_SYV.Name = "textBoxResult_SYV";
            textBoxResult_SYV.ReadOnly = true;
            textBoxResult_SYV.ScrollBars = ScrollBars.Vertical;
            textBoxResult_SYV.Size = new Size(260, 241);
            textBoxResult_SYV.TabIndex = 1;
            // 
            // labelRes
            // 
            labelRes.AutoSize = true;
            labelRes.Location = new Point(6, 23);
            labelRes.Name = "labelRes";
            labelRes.Size = new Size(78, 20);
            labelRes.TabIndex = 0;
            labelRes.Text = "Результат:";
            // 
            // groupBoxEntry_SYV
            // 
            groupBoxEntry_SYV.Controls.Add(labelEnd_SYV);
            groupBoxEntry_SYV.Controls.Add(labelStart_SYV);
            groupBoxEntry_SYV.Controls.Add(textBoxEnd_SYV);
            groupBoxEntry_SYV.Controls.Add(textBoxStart_SYV);
            groupBoxEntry_SYV.Location = new Point(21, 319);
            groupBoxEntry_SYV.Name = "groupBoxEntry_SYV";
            groupBoxEntry_SYV.Size = new Size(431, 126);
            groupBoxEntry_SYV.TabIndex = 2;
            groupBoxEntry_SYV.TabStop = false;
            groupBoxEntry_SYV.Text = "Ввод данных";
            // 
            // labelEnd_SYV
            // 
            labelEnd_SYV.AutoSize = true;
            labelEnd_SYV.Location = new Point(229, 40);
            labelEnd_SYV.Name = "labelEnd_SYV";
            labelEnd_SYV.Size = new Size(91, 20);
            labelEnd_SYV.TabIndex = 3;
            labelEnd_SYV.Text = "Конец шага";
            // 
            // labelStart_SYV
            // 
            labelStart_SYV.AutoSize = true;
            labelStart_SYV.Location = new Point(20, 40);
            labelStart_SYV.Name = "labelStart_SYV";
            labelStart_SYV.Size = new Size(88, 20);
            labelStart_SYV.TabIndex = 2;
            labelStart_SYV.Text = "Старт шага:";
            // 
            // textBoxEnd_SYV
            // 
            textBoxEnd_SYV.Location = new Point(229, 68);
            textBoxEnd_SYV.Name = "textBoxEnd_SYV";
            textBoxEnd_SYV.Size = new Size(155, 27);
            textBoxEnd_SYV.TabIndex = 1;
            // 
            // textBoxStart_SYV
            // 
            textBoxStart_SYV.Location = new Point(16, 68);
            textBoxStart_SYV.Name = "textBoxStart_SYV";
            textBoxStart_SYV.Size = new Size(151, 27);
            textBoxStart_SYV.TabIndex = 0;
            // 
            // buttonHelp_SYV
            // 
            buttonHelp_SYV.BackColor = SystemColors.MenuHighlight;
            buttonHelp_SYV.Location = new Point(496, 359);
            buttonHelp_SYV.Name = "buttonHelp_SYV";
            buttonHelp_SYV.Size = new Size(108, 73);
            buttonHelp_SYV.TabIndex = 3;
            buttonHelp_SYV.Text = "Справка";
            buttonHelp_SYV.UseVisualStyleBackColor = false;
            buttonHelp_SYV.Click += buttonHelp_Click;
            // 
            // buttonDone_SYV
            // 
            buttonDone_SYV.BackColor = Color.Lime;
            buttonDone_SYV.Location = new Point(624, 359);
            buttonDone_SYV.Name = "buttonDone_SYV";
            buttonDone_SYV.Size = new Size(156, 73);
            buttonDone_SYV.TabIndex = 4;
            buttonDone_SYV.Text = "Выполнить";
            buttonDone_SYV.UseVisualStyleBackColor = false;
            buttonDone_SYV.Click += buttonDone_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonDone_SYV);
            Controls.Add(buttonHelp_SYV);
            Controls.Add(groupBoxEntry_SYV);
            Controls.Add(groupBoxOutput_SYV);
            Controls.Add(groupBoxCondition_SYV);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт6|Таск1|Вариант18|Смирнова Ю.В.";
            Load += this.FormMain_Load;
            groupBoxCondition_SYV.ResumeLayout(false);
            groupBoxCondition_SYV.PerformLayout();
            groupBoxOutput_SYV.ResumeLayout(false);
            groupBoxOutput_SYV.PerformLayout();
            groupBoxEntry_SYV.ResumeLayout(false);
            groupBoxEntry_SYV.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCondition_SYV;
        private GroupBox groupBoxOutput_SYV;
        private GroupBox groupBoxEntry_SYV;
        private TextBox textBoxTask_SYV;
        private TextBox textBoxEnd_SYV;
        private TextBox textBoxStart_SYV;
        private Label labelEnd_SYV;
        private Label labelStart_SYV;
        private Label labelRes;
        private Button buttonHelp_SYV;
        private Button buttonDone_SYV;
        private TextBox textBoxResult_SYV;
    }
}
