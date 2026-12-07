namespace Tyuiu.SmirnovaYV.Sprint6.Task7.V18
{
    partial class FormAbout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            pictureBoxAboutMe_SYV = new PictureBox();
            labelAbout_SYV = new Label();
            buttonOK_SYV = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxAboutMe_SYV).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxAboutMe_SYV
            // 
            pictureBoxAboutMe_SYV.Image = (Image)resources.GetObject("pictureBoxAboutMe_SYV.Image");
            pictureBoxAboutMe_SYV.Location = new Point(2, 0);
            pictureBoxAboutMe_SYV.Name = "pictureBoxAboutMe_SYV";
            pictureBoxAboutMe_SYV.Size = new Size(335, 291);
            pictureBoxAboutMe_SYV.TabIndex = 0;
            pictureBoxAboutMe_SYV.TabStop = false;
            // 
            // labelAbout_SYV
            // 
            labelAbout_SYV.Location = new Point(343, 9);
            labelAbout_SYV.Name = "labelAbout_SYV";
            labelAbout_SYV.Size = new Size(292, 206);
            labelAbout_SYV.TabIndex = 1;
            labelAbout_SYV.Text = resources.GetString("labelAbout_SYV.Text");
            // 
            // buttonOK_SYV
            // 
            buttonOK_SYV.Location = new Point(532, 242);
            buttonOK_SYV.Name = "buttonOK_SYV";
            buttonOK_SYV.Size = new Size(94, 29);
            buttonOK_SYV.TabIndex = 2;
            buttonOK_SYV.Text = "OK";
            buttonOK_SYV.UseVisualStyleBackColor = true;
            buttonOK_SYV.Click += buttonOK_SYV_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(638, 294);
            Controls.Add(buttonOK_SYV);
            Controls.Add(labelAbout_SYV);
            Controls.Add(pictureBoxAboutMe_SYV);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxAboutMe_SYV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBoxAboutMe_SYV;
        private Label labelAbout_SYV;
        private Button buttonOK_SYV;
    }
}
