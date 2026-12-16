namespace College_Management
{
    partial class Fees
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Fees));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            fnameLabel = new Label();
            mnameLabel = new Label();
            durationLabel = new Label();
            txtRegNumber = new TextBox();
            txtFees = new TextBox();
            btnSubmit = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(239, 25);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(715, 184);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 16.125F, FontStyle.Bold);
            label1.Location = new Point(125, 306);
            label1.Name = "label1";
            label1.Size = new Size(393, 53);
            label1.TabIndex = 1;
            label1.Text = "Registration Number";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 16.125F, FontStyle.Bold);
            label2.Location = new Point(196, 407);
            label2.Name = "label2";
            label2.Size = new Size(204, 53);
            label2.TabIndex = 2;
            label2.Text = "Full Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 16.125F, FontStyle.Bold);
            label3.Location = new Point(196, 504);
            label3.Name = "label3";
            label3.Size = new Size(275, 53);
            label3.TabIndex = 3;
            label3.Text = "Mother Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 16.125F, FontStyle.Bold);
            label4.Location = new Point(196, 587);
            label4.Name = "label4";
            label4.Size = new Size(179, 53);
            label4.TabIndex = 4;
            label4.Text = "Duration";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 16.125F, FontStyle.Bold);
            label5.Location = new Point(196, 689);
            label5.Name = "label5";
            label5.Size = new Size(103, 53);
            label5.TabIndex = 5;
            label5.Text = "Fees";
            // 
            // fnameLabel
            // 
            fnameLabel.AutoSize = true;
            fnameLabel.Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            fnameLabel.Location = new Point(616, 422);
            fnameLabel.Name = "fnameLabel";
            fnameLabel.Size = new Size(158, 33);
            fnameLabel.TabIndex = 6;
            fnameLabel.Text = "___________";
            // 
            // mnameLabel
            // 
            mnameLabel.AutoSize = true;
            mnameLabel.Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            mnameLabel.Location = new Point(616, 519);
            mnameLabel.Name = "mnameLabel";
            mnameLabel.Size = new Size(158, 33);
            mnameLabel.TabIndex = 7;
            mnameLabel.Text = "___________";
            mnameLabel.Click += label7_Click;
            // 
            // durationLabel
            // 
            durationLabel.AutoSize = true;
            durationLabel.Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            durationLabel.Location = new Point(616, 607);
            durationLabel.Name = "durationLabel";
            durationLabel.Size = new Size(158, 33);
            durationLabel.TabIndex = 8;
            durationLabel.Text = "___________";
            // 
            // txtRegNumber
            // 
            txtRegNumber.Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            txtRegNumber.Location = new Point(569, 318);
            txtRegNumber.Name = "txtRegNumber";
            txtRegNumber.Size = new Size(545, 40);
            txtRegNumber.TabIndex = 9;
            txtRegNumber.TextChanged += txtRegNumber_TextChanged;
            // 
            // txtFees
            // 
            txtFees.Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            txtFees.Location = new Point(569, 701);
            txtFees.Name = "txtFees";
            txtFees.Size = new Size(545, 40);
            txtFees.TabIndex = 10;
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(535, 841);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(200, 72);
            btnSubmit.TabIndex = 11;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // Fees
            // 
            AutoScaleDimensions = new SizeF(14F, 33F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1325, 1023);
            Controls.Add(btnSubmit);
            Controls.Add(txtFees);
            Controls.Add(txtRegNumber);
            Controls.Add(durationLabel);
            Controls.Add(mnameLabel);
            Controls.Add(fnameLabel);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            Name = "Fees";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fees";
            Load += Fees_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label fnameLabel;
        private Label mnameLabel;
        private Label durationLabel;
        private TextBox txtRegNumber;
        private TextBox txtFees;
        private Button btnSubmit;
    }
}