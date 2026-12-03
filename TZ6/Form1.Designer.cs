namespace TZ6
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            genNum = new Button();
            helpText = new Label();
            randomNumber = new Label();
            pbFace = new PictureBox();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pbFace).BeginInit();
            SuspendLayout();
            // 
            // genNum
            // 
            genNum.Font = new Font("Segoe UI", 12F);
            genNum.Location = new Point(56, 180);
            genNum.Margin = new Padding(2);
            genNum.Name = "genNum";
            genNum.Size = new Size(141, 46);
            genNum.TabIndex = 0;
            genNum.Text = "Сгенерировать";
            genNum.UseVisualStyleBackColor = true;
            genNum.Click += genNum_Click;
            // 
            // helpText
            // 
            helpText.AutoSize = true;
            helpText.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            helpText.ForeColor = SystemColors.ControlLightLight;
            helpText.Location = new Point(164, 29);
            helpText.Margin = new Padding(2, 0, 2, 0);
            helpText.Name = "helpText";
            helpText.Size = new Size(290, 21);
            helpText.TabIndex = 1;
            helpText.Text = "Нажми на кнопку \"Сгенерировать\"";
            // 
            // randomNumber
            // 
            randomNumber.AutoSize = true;
            randomNumber.Font = new Font("Segoe UI", 52F, FontStyle.Bold, GraphicsUnit.Point, 204);
            randomNumber.ForeColor = Color.DeepSkyBlue;
            randomNumber.Location = new Point(86, 62);
            randomNumber.Margin = new Padding(2, 0, 2, 0);
            randomNumber.Name = "randomNumber";
            randomNumber.Size = new Size(80, 93);
            randomNumber.TabIndex = 2;
            randomNumber.Text = "1";
            // 
            // pbFace
            // 
            pbFace.Image = (Image)resources.GetObject("pbFace.Image");
            pbFace.Location = new Point(341, 62);
            pbFace.Margin = new Padding(2);
            pbFace.Name = "pbFace";
            pbFace.Size = new Size(286, 164);
            pbFace.SizeMode = PictureBoxSizeMode.StretchImage;
            pbFace.TabIndex = 3;
            pbFace.TabStop = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.DarkRed;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.Red;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(646, 7);
            btnClose.Margin = new Padding(2);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(28, 30);
            btnClose.TabIndex = 4;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlText;
            ClientSize = new Size(685, 257);
            ControlBox = false;
            Controls.Add(btnClose);
            Controls.Add(pbFace);
            Controls.Add(randomNumber);
            Controls.Add(helpText);
            Controls.Add(genNum);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pbFace).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button genNum;
        private Label helpText;
        private Label randomNumber;
        private PictureBox pbFace;
        private Button btnClose;
    }
}
