namespace Tyuiu.SmirnovaYV.Sprint6.Task3.V19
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
            groupBoxConditions = new GroupBox();
            dataGridViewMatrix_SYV = new DataGridView();
            textBoxCondition_SYV = new TextBox();
            groupBoxResult = new GroupBox();
            dataGridViewResult_SYV = new DataGridView();
            label1 = new Label();
            buttonDone_SYV = new Button();
            buttonHelp_SYV = new Button();
            groupBoxConditions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_SYV).BeginInit();
            groupBoxResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_SYV).BeginInit();
            SuspendLayout();
            // 
            // groupBoxConditions
            // 
            groupBoxConditions.Controls.Add(dataGridViewMatrix_SYV);
            groupBoxConditions.Controls.Add(textBoxCondition_SYV);
            groupBoxConditions.Location = new Point(33, 41);
            groupBoxConditions.Name = "groupBoxConditions";
            groupBoxConditions.Size = new Size(515, 367);
            groupBoxConditions.TabIndex = 0;
            groupBoxConditions.TabStop = false;
            groupBoxConditions.Text = "Условие";
            // 
            // dataGridViewMatrix_SYV
            // 
            dataGridViewMatrix_SYV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix_SYV.ColumnHeadersVisible = false;
            dataGridViewMatrix_SYV.Location = new Point(210, 26);
            dataGridViewMatrix_SYV.Name = "dataGridViewMatrix_SYV";
            dataGridViewMatrix_SYV.RowHeadersVisible = false;
            dataGridViewMatrix_SYV.RowHeadersWidth = 51;
            dataGridViewMatrix_SYV.Size = new Size(305, 201);
            dataGridViewMatrix_SYV.TabIndex = 1;
            // 
            // textBoxCondition_SYV
            // 
            textBoxCondition_SYV.Location = new Point(6, 26);
            textBoxCondition_SYV.Multiline = true;
            textBoxCondition_SYV.Name = "textBoxCondition_SYV";
            textBoxCondition_SYV.ReadOnly = true;
            textBoxCondition_SYV.Size = new Size(198, 272);
            textBoxCondition_SYV.TabIndex = 0;
            textBoxCondition_SYV.Text = resources.GetString("textBoxCondition_SYV.Text");
            // 
            // groupBoxResult
            // 
            groupBoxResult.Controls.Add(dataGridViewResult_SYV);
            groupBoxResult.Controls.Add(label1);
            groupBoxResult.Location = new Point(566, 45);
            groupBoxResult.Name = "groupBoxResult";
            groupBoxResult.Size = new Size(222, 283);
            groupBoxResult.TabIndex = 1;
            groupBoxResult.TabStop = false;
            groupBoxResult.Text = "Вывод данных";
            // 
            // dataGridViewResult_SYV
            // 
            dataGridViewResult_SYV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_SYV.ColumnHeadersVisible = false;
            dataGridViewResult_SYV.Location = new Point(19, 54);
            dataGridViewResult_SYV.Name = "dataGridViewResult_SYV";
            dataGridViewResult_SYV.RowHeadersVisible = false;
            dataGridViewResult_SYV.RowHeadersWidth = 51;
            dataGridViewResult_SYV.Size = new Size(197, 223);
            dataGridViewResult_SYV.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 25);
            label1.Name = "label1";
            label1.Size = new Size(78, 20);
            label1.TabIndex = 1;
            label1.Text = "Результат:";
            // 
            // buttonDone_SYV
            // 
            buttonDone_SYV.Location = new Point(634, 334);
            buttonDone_SYV.Name = "buttonDone_SYV";
            buttonDone_SYV.Size = new Size(119, 74);
            buttonDone_SYV.TabIndex = 2;
            buttonDone_SYV.Text = "Выполнить";
            buttonDone_SYV.UseVisualStyleBackColor = true;
            buttonDone_SYV.Click += buttonDone_Click;
            // 
            // buttonHelp_SYV
            // 
            buttonHelp_SYV.Location = new Point(554, 372);
            buttonHelp_SYV.Name = "buttonHelp_SYV";
            buttonHelp_SYV.Size = new Size(40, 36);
            buttonHelp_SYV.TabIndex = 3;
            buttonHelp_SYV.Text = "? ";
            buttonHelp_SYV.UseVisualStyleBackColor = true;
            buttonHelp_SYV.Click += buttonHelp_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonHelp_SYV);
            Controls.Add(buttonDone_SYV);
            Controls.Add(groupBoxResult);
            Controls.Add(groupBoxConditions);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт6|Таск3|Вариант19|Смирнова Ю.В";
            Load += FormMain_Load;
            groupBoxConditions.ResumeLayout(false);
            groupBoxConditions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_SYV).EndInit();
            groupBoxResult.ResumeLayout(false);
            groupBoxResult.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_SYV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxConditions;
        private GroupBox groupBoxResult;
        private TextBox textBoxCondition_SYV;
        private Label label1;
        private DataGridView dataGridViewMatrix_SYV;
        private Button buttonDone_SYV;
        private Button buttonHelp_SYV;
        private DataGridView dataGridViewResult_SYV;
    }
}
