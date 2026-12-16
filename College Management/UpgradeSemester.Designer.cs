namespace College_Management
{
    partial class UpgradeSemester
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpgradeSemester));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            comboBoxFrom = new ComboBox();
            comboBoxTo = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            btnUpgrade = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(129, 54);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1053, 266);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(315, 344);
            label1.Name = "label1";
            label1.Size = new Size(692, 45);
            label1.TabIndex = 1;
            label1.Text = "Select Semester for Old Studenst Admission";
            // 
            // comboBoxFrom
            // 
            comboBoxFrom.FormattingEnabled = true;
            comboBoxFrom.Items.AddRange(new object[] { "1st Semester", "2nd Semester", "3rd Semester", "4th Semester", "5th Semester", "6th Semester", "7th Semester", "8th Semester" });
            comboBoxFrom.Location = new Point(422, 482);
            comboBoxFrom.Name = "comboBoxFrom";
            comboBoxFrom.Size = new Size(523, 40);
            comboBoxFrom.TabIndex = 2;
            comboBoxFrom.Text = "--Select";
            // 
            // comboBoxTo
            // 
            comboBoxTo.FormattingEnabled = true;
            comboBoxTo.Items.AddRange(new object[] { "1st Semester", "2nd Semester", "3rd Semester", "4th Semester", "5th Semester", "6th Semester", "7th Semester", "8th Semester" });
            comboBoxTo.Location = new Point(422, 602);
            comboBoxTo.Name = "comboBoxTo";
            comboBoxTo.Size = new Size(523, 40);
            comboBoxTo.TabIndex = 3;
            comboBoxTo.Text = "--Select";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(211, 482);
            label2.Name = "label2";
            label2.Size = new Size(118, 45);
            label2.TabIndex = 4;
            label2.Text = "From :";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(211, 596);
            label3.Name = "label3";
            label3.Size = new Size(73, 45);
            label3.TabIndex = 5;
            label3.Text = "To :";
            // 
            // btnUpgrade
            // 
            btnUpgrade.Location = new Point(504, 779);
            btnUpgrade.Name = "btnUpgrade";
            btnUpgrade.Size = new Size(260, 75);
            btnUpgrade.TabIndex = 6;
            btnUpgrade.Text = "Upgrade";
            btnUpgrade.UseVisualStyleBackColor = true;
            btnUpgrade.Click += btnUpgrade_Click;
            // 
            // UpgradeSemester
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1230, 992);
            Controls.Add(btnUpgrade);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(comboBoxTo);
            Controls.Add(comboBoxFrom);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "UpgradeSemester";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UpgradeSemester";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private ComboBox comboBoxFrom;
        private ComboBox comboBoxTo;
        private Label label2;
        private Label label3;
        private Button btnUpgrade;
    }
}