namespace Tyuiu.SmirnovaYV.Sprint6.Task0.V29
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
            buttonDone = new Button();
            textBoxVarA = new TextBox();
            textBoxResult = new TextBox();
            textBoxTask = new TextBox();
            pictureBoxFormula = new PictureBox();
            button1 = new Button();
            labelRes = new Label();
            groupBoxEntry = new GroupBox();
            groupBoxCondition = new GroupBox();
            groupBoxRes = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula).BeginInit();
            groupBoxEntry.SuspendLayout();
            groupBoxCondition.SuspendLayout();
            groupBoxRes.SuspendLayout();
            SuspendLayout();
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(622, 382);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(147, 44);
            buttonDone.TabIndex = 0;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += ButtonDone_Click;
            // 
            // textBoxVarA
            // 
            textBoxVarA.Location = new Point(6, 42);
            textBoxVarA.Name = "textBoxVarA";
            textBoxVarA.Size = new Size(125, 27);
            textBoxVarA.TabIndex = 1;
            textBoxVarA.KeyPress += textBoxVarA_KeyPress;
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(6, 63);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(125, 27);
            textBoxResult.TabIndex = 2;
            // 
            // textBoxTask
            // 
            textBoxTask.Location = new Point(7, 33);
            textBoxTask.Multiline = true;
            textBoxTask.Name = "textBoxTask";
            textBoxTask.ReadOnly = true;
            textBoxTask.Size = new Size(335, 124);
            textBoxTask.TabIndex = 3;
            textBoxTask.Text = "Вычислить выражение по формуле";
            // 
            // pictureBoxFormula
            // 
            pictureBoxFormula.Image = (Image)resources.GetObject("pictureBoxFormula.Image");
            pictureBoxFormula.Location = new Point(610, 26);
            pictureBoxFormula.Name = "pictureBoxFormula";
            pictureBoxFormula.Size = new Size(116, 62);
            pictureBoxFormula.TabIndex = 4;
            pictureBoxFormula.TabStop = false;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(561, 382);
            button1.Name = "button1";
            button1.Size = new Size(39, 37);
            button1.TabIndex = 0;
            button1.Text = "?";
            button1.UseVisualStyleBackColor = true;
            button1.Click += buttonHelp_Click;
            // 
            // labelRes
            // 
            labelRes.AutoSize = true;
            labelRes.Location = new Point(6, 40);
            labelRes.Name = "labelRes";
            labelRes.Size = new Size(78, 20);
            labelRes.TabIndex = 7;
            labelRes.Text = "Результат:";
            // 
            // groupBoxEntry
            // 
            groupBoxEntry.Controls.Add(textBoxVarA);
            groupBoxEntry.Location = new Point(28, 259);
            groupBoxEntry.Name = "groupBoxEntry";
            groupBoxEntry.Size = new Size(504, 108);
            groupBoxEntry.TabIndex = 9;
            groupBoxEntry.TabStop = false;
            groupBoxEntry.Text = "Ввод данных";
            // 
            // groupBoxCondition
            // 
            groupBoxCondition.Controls.Add(textBoxTask);
            groupBoxCondition.Controls.Add(pictureBoxFormula);
            groupBoxCondition.Location = new Point(28, 40);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Size = new Size(760, 192);
            groupBoxCondition.TabIndex = 10;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие";
            // 
            // groupBoxRes
            // 
            groupBoxRes.Controls.Add(textBoxResult);
            groupBoxRes.Controls.Add(labelRes);
            groupBoxRes.Location = new Point(538, 238);
            groupBoxRes.Name = "groupBoxRes";
            groupBoxRes.Size = new Size(250, 129);
            groupBoxRes.TabIndex = 11;
            groupBoxRes.TabStop = false;
            groupBoxRes.Text = "Вывод данных";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBoxRes);
            Controls.Add(groupBoxCondition);
            Controls.Add(groupBoxEntry);
            Controls.Add(button1);
            Controls.Add(buttonDone);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6|Таск 0|Вариант 29|Смирнова.Ю.В";
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula).EndInit();
            groupBoxEntry.ResumeLayout(false);
            groupBoxEntry.PerformLayout();
            groupBoxCondition.ResumeLayout(false);
            groupBoxCondition.PerformLayout();
            groupBoxRes.ResumeLayout(false);
            groupBoxRes.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonDone;
        private TextBox textBoxVarA;
        private TextBox textBoxResult;
        private TextBox textBoxTask;
        private PictureBox pictureBoxFormula;
        private Button button1;
        private Label labelRes;
        private GroupBox groupBoxEntry;
        private GroupBox groupBoxCondition;
        private GroupBox groupBoxRes;
    }
}
