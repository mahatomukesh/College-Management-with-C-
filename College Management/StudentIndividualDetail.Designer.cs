namespace College_Management
{
    partial class StudentIndividualDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentIndividualDetail));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            btnShowDetails = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            labelFullName = new Label();
            labelMName = new Label();
            labelGender = new Label();
            labelDOB = new Label();
            labelMobile = new Label();
            labelEmail = new Label();
            labelStandard = new Label();
            labelMedium = new Label();
            labelSName = new Label();
            labelYear = new Label();
            labelAddress = new Label();
            btnReset = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(22, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(248, 247);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DeepSkyBlue;
            label1.Location = new Point(609, 65);
            label1.Name = "label1";
            label1.Size = new Size(688, 59);
            label1.TabIndex = 1;
            label1.Text = "Search Individual Student Details";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(479, 173);
            label2.Name = "label2";
            label2.Size = new Size(213, 39);
            label2.TabIndex = 2;
            label2.Text = "Registration ID";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(758, 162);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(577, 50);
            textBox1.TabIndex = 3;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // btnShowDetails
            // 
            btnShowDetails.Font = new Font("Calibri", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowDetails.Location = new Point(1459, 165);
            btnShowDetails.Name = "btnShowDetails";
            btnShowDetails.Size = new Size(263, 46);
            btnShowDetails.TabIndex = 4;
            btnShowDetails.Text = "Show Details";
            btnShowDetails.UseVisualStyleBackColor = true;
            btnShowDetails.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label3.Location = new Point(294, 349);
            label3.Name = "label3";
            label3.Size = new Size(151, 39);
            label3.TabIndex = 5;
            label3.Text = "Full Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label4.Location = new Point(294, 444);
            label4.Name = "label4";
            label4.Size = new Size(203, 39);
            label4.TabIndex = 6;
            label4.Text = "Mother Name";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label5.Location = new Point(294, 533);
            label5.Name = "label5";
            label5.Size = new Size(114, 39);
            label5.TabIndex = 7;
            label5.Text = "Gender";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label6.Location = new Point(294, 648);
            label6.Name = "label6";
            label6.Size = new Size(191, 39);
            label6.TabIndex = 8;
            label6.Text = "Date Of Birth";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label7.Location = new Point(294, 721);
            label7.Name = "label7";
            label7.Size = new Size(111, 39);
            label7.TabIndex = 9;
            label7.Text = "Mobile";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label8.Location = new Point(294, 814);
            label8.Name = "label8";
            label8.Size = new Size(91, 39);
            label8.TabIndex = 10;
            label8.Text = "Email";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label9.Location = new Point(1070, 338);
            label9.Name = "label9";
            label9.Size = new Size(137, 39);
            label9.TabIndex = 11;
            label9.Text = "Standard";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label10.Location = new Point(1070, 433);
            label10.Name = "label10";
            label10.Size = new Size(129, 39);
            label10.TabIndex = 12;
            label10.Text = "Medium";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label11.Location = new Point(1070, 533);
            label11.Name = "label11";
            label11.Size = new Size(190, 39);
            label11.TabIndex = 13;
            label11.Text = "School Name";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label12.Location = new Point(1070, 648);
            label12.Name = "label12";
            label12.Size = new Size(74, 39);
            label12.TabIndex = 14;
            label12.Text = "Year";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Calibri", 12F, FontStyle.Bold);
            label13.Location = new Point(1070, 721);
            label13.Name = "label13";
            label13.Size = new Size(123, 39);
            label13.TabIndex = 15;
            label13.Text = "Address";
            // 
            // labelFullName
            // 
            labelFullName.AutoSize = true;
            labelFullName.Font = new Font("Calibri", 12F);
            labelFullName.Location = new Point(558, 353);
            labelFullName.Name = "labelFullName";
            labelFullName.Size = new Size(209, 39);
            labelFullName.TabIndex = 16;
            labelFullName.Text = "____________";
            // 
            // labelMName
            // 
            labelMName.AutoSize = true;
            labelMName.Font = new Font("Calibri", 12F);
            labelMName.Location = new Point(558, 448);
            labelMName.Name = "labelMName";
            labelMName.Size = new Size(177, 39);
            labelMName.TabIndex = 17;
            labelMName.Text = "__________";
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Font = new Font("Calibri", 12F);
            labelGender.Location = new Point(558, 537);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(177, 39);
            labelGender.TabIndex = 18;
            labelGender.Text = "__________";
            // 
            // labelDOB
            // 
            labelDOB.AutoSize = true;
            labelDOB.Font = new Font("Calibri", 12F);
            labelDOB.Location = new Point(558, 652);
            labelDOB.Name = "labelDOB";
            labelDOB.Size = new Size(177, 39);
            labelDOB.TabIndex = 19;
            labelDOB.Text = "__________";
            // 
            // labelMobile
            // 
            labelMobile.AutoSize = true;
            labelMobile.Font = new Font("Calibri", 12F);
            labelMobile.Location = new Point(558, 725);
            labelMobile.Name = "labelMobile";
            labelMobile.Size = new Size(177, 39);
            labelMobile.TabIndex = 20;
            labelMobile.Text = "__________";
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Font = new Font("Calibri", 12F);
            labelEmail.Location = new Point(558, 818);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(177, 39);
            labelEmail.TabIndex = 21;
            labelEmail.Text = "__________";
            // 
            // labelStandard
            // 
            labelStandard.AutoSize = true;
            labelStandard.Font = new Font("Calibri", 12F);
            labelStandard.Location = new Point(1295, 342);
            labelStandard.Name = "labelStandard";
            labelStandard.Size = new Size(177, 39);
            labelStandard.TabIndex = 22;
            labelStandard.Text = "__________";
            // 
            // labelMedium
            // 
            labelMedium.AutoSize = true;
            labelMedium.Font = new Font("Calibri", 12F);
            labelMedium.Location = new Point(1295, 437);
            labelMedium.Name = "labelMedium";
            labelMedium.Size = new Size(177, 39);
            labelMedium.TabIndex = 23;
            labelMedium.Text = "__________";
            // 
            // labelSName
            // 
            labelSName.AutoSize = true;
            labelSName.Font = new Font("Calibri", 12F);
            labelSName.Location = new Point(1295, 537);
            labelSName.Name = "labelSName";
            labelSName.Size = new Size(177, 39);
            labelSName.TabIndex = 24;
            labelSName.Text = "__________";
            // 
            // labelYear
            // 
            labelYear.AutoSize = true;
            labelYear.Font = new Font("Calibri", 12F);
            labelYear.Location = new Point(1295, 652);
            labelYear.Name = "labelYear";
            labelYear.Size = new Size(177, 39);
            labelYear.TabIndex = 25;
            labelYear.Text = "__________";
            // 
            // labelAddress
            // 
            labelAddress.AutoSize = true;
            labelAddress.Font = new Font("Calibri", 12F);
            labelAddress.Location = new Point(1295, 725);
            labelAddress.Name = "labelAddress";
            labelAddress.Size = new Size(177, 39);
            labelAddress.TabIndex = 26;
            labelAddress.Text = "__________";
            // 
            // btnReset
            // 
            btnReset.Location = new Point(866, 912);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(150, 46);
            btnReset.TabIndex = 27;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // StudentIndividualDetail
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1865, 1006);
            Controls.Add(btnReset);
            Controls.Add(labelAddress);
            Controls.Add(labelYear);
            Controls.Add(labelSName);
            Controls.Add(labelMedium);
            Controls.Add(labelStandard);
            Controls.Add(labelEmail);
            Controls.Add(labelMobile);
            Controls.Add(labelDOB);
            Controls.Add(labelGender);
            Controls.Add(labelMName);
            Controls.Add(labelFullName);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnShowDetails);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "StudentIndividualDetail";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StudentIndividualDetail";
            Load += StudentIndividualDetail_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private Button btnShowDetails;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label labelFullName;
        private Label labelMName;
        private Label labelGender;
        private Label labelDOB;
        private Label labelMobile;
        private Label labelEmail;
        private Label labelStandard;
        private Label labelMedium;
        private Label labelSName;
        private Label labelYear;
        private Label labelAddress;
        private Button btnReset;
    }
}