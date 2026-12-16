namespace College_Management
{
    partial class AddTeacher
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddTeacher));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtFName = new TextBox();
            txtMobile = new TextBox();
            txtEmail = new TextBox();
            radioMale = new RadioButton();
            radioFemale = new RadioButton();
            dateTimePickerDOB = new DateTimePicker();
            txtSemester = new ComboBox();
            txtProgramming = new ComboBox();
            txtDuration = new ComboBox();
            txtAddress = new RichTextBox();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(399, 81);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(343, 233);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(798, 184);
            label1.Name = "label1";
            label1.Size = new Size(353, 53);
            label1.TabIndex = 1;
            label1.Text = "Basic Informations";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            label2.Location = new Point(132, 430);
            label2.Name = "label2";
            label2.Size = new Size(128, 33);
            label2.TabIndex = 2;
            label2.Text = "Full Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            label3.Location = new Point(132, 520);
            label3.Name = "label3";
            label3.Size = new Size(98, 33);
            label3.TabIndex = 3;
            label3.Text = "Gender";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            label4.Location = new Point(132, 640);
            label4.Name = "label4";
            label4.Size = new Size(159, 33);
            label4.TabIndex = 4;
            label4.Text = "Date of Birth";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            label5.Location = new Point(132, 724);
            label5.Name = "label5";
            label5.Size = new Size(142, 33);
            label5.TabIndex = 5;
            label5.Text = "Mobile No:";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            label6.Location = new Point(132, 818);
            label6.Name = "label6";
            label6.Size = new Size(107, 33);
            label6.TabIndex = 6;
            label6.Text = "Email ID";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            label7.Location = new Point(925, 430);
            label7.Name = "label7";
            label7.Size = new Size(122, 33);
            label7.TabIndex = 7;
            label7.Text = "Semester";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            label8.Location = new Point(925, 520);
            label8.Name = "label8";
            label8.Size = new Size(167, 33);
            label8.TabIndex = 8;
            label8.Text = "Programming";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            label9.Location = new Point(925, 640);
            label9.Name = "label9";
            label9.Size = new Size(113, 33);
            label9.TabIndex = 9;
            label9.Text = "Duration";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Calibri", 10.125F, FontStyle.Bold);
            label10.Location = new Point(925, 739);
            label10.Name = "label10";
            label10.Size = new Size(105, 33);
            label10.TabIndex = 10;
            label10.Text = "Address";
            // 
            // txtFName
            // 
            txtFName.Location = new Point(336, 430);
            txtFName.Name = "txtFName";
            txtFName.Size = new Size(297, 39);
            txtFName.TabIndex = 11;
            txtFName.KeyDown += txtFName_KeyDown;
            txtFName.KeyPress += txtFName_KeyPress;
            // 
            // txtMobile
            // 
            txtMobile.Location = new Point(336, 715);
            txtMobile.Name = "txtMobile";
            txtMobile.Size = new Size(267, 39);
            txtMobile.TabIndex = 12;
            txtMobile.KeyDown += txtMobile_KeyDown;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(336, 809);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(267, 39);
            txtEmail.TabIndex = 13;
            txtEmail.KeyDown += txtEmail_KeyDown;
            // 
            // radioMale
            // 
            radioMale.AutoSize = true;
            radioMale.Location = new Point(336, 520);
            radioMale.Name = "radioMale";
            radioMale.Size = new Size(98, 36);
            radioMale.TabIndex = 14;
            radioMale.TabStop = true;
            radioMale.Text = "Male";
            radioMale.UseVisualStyleBackColor = true;
            radioMale.KeyDown += radioMale_KeyDown;
            // 
            // radioFemale
            // 
            radioFemale.AutoSize = true;
            radioFemale.Location = new Point(481, 520);
            radioFemale.Name = "radioFemale";
            radioFemale.Size = new Size(122, 36);
            radioFemale.TabIndex = 15;
            radioFemale.TabStop = true;
            radioFemale.Text = "Female";
            radioFemale.UseVisualStyleBackColor = true;
            radioFemale.KeyDown += radioFemale_KeyDown;
            // 
            // dateTimePickerDOB
            // 
            dateTimePickerDOB.Format = DateTimePickerFormat.Short;
            dateTimePickerDOB.Location = new Point(336, 638);
            dateTimePickerDOB.Name = "dateTimePickerDOB";
            dateTimePickerDOB.Size = new Size(267, 39);
            dateTimePickerDOB.TabIndex = 16;
            dateTimePickerDOB.KeyDown += dateTimePickerDOB_KeyDown;
            // 
            // txtSemester
            // 
            txtSemester.Items.AddRange(new object[] { "1st Semester", "2nd Semester", "3rd Semester", "4th Semester", "5th Semester", "6th Semester", "7th Semester", "8th Semester" });
            txtSemester.Location = new Point(1143, 427);
            txtSemester.Name = "txtSemester";
            txtSemester.Size = new Size(242, 40);
            txtSemester.TabIndex = 0;
            txtSemester.Text = "---Select---";
            txtSemester.KeyDown += txtSemester_KeyDown;
            // 
            // txtProgramming
            // 
            txtProgramming.FormattingEnabled = true;
            txtProgramming.Items.AddRange(new object[] { "C", "C++", "Java", "Python", "JavaScript", "PHP", "C#", "Ruby", "Go", "Kotlin" });
            txtProgramming.Location = new Point(1143, 513);
            txtProgramming.Name = "txtProgramming";
            txtProgramming.Size = new Size(242, 40);
            txtProgramming.TabIndex = 18;
            txtProgramming.Text = "---Select---";
            txtProgramming.KeyDown += txtProgramming_KeyDown;
            // 
            // txtDuration
            // 
            txtDuration.FormattingEnabled = true;
            txtDuration.Items.AddRange(new object[] { "2020–2024", "2021–2025", "2022–2026", "2023–2027", "2024–2028" });
            txtDuration.Location = new Point(1143, 633);
            txtDuration.Name = "txtDuration";
            txtDuration.Size = new Size(242, 40);
            txtDuration.TabIndex = 19;
            txtDuration.Text = "---Select---";
            txtDuration.SelectedIndexChanged += comboBox3_SelectedIndexChanged;
            txtDuration.KeyDown += txtDuration_KeyDown;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(1143, 739);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(310, 152);
            txtAddress.TabIndex = 20;
            txtAddress.Text = "";
            txtAddress.KeyDown += txtAddress_KeyDown;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(669, 935);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 46);
            btnSave.TabIndex = 0;
            btnSave.Text = "Submit";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // AddTeacher
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1566, 1036);
            Controls.Add(btnSave);
            Controls.Add(txtAddress);
            Controls.Add(txtDuration);
            Controls.Add(txtProgramming);
            Controls.Add(txtSemester);
            Controls.Add(dateTimePickerDOB);
            Controls.Add(radioFemale);
            Controls.Add(radioMale);
            Controls.Add(txtEmail);
            Controls.Add(txtMobile);
            Controls.Add(txtFName);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "AddTeacher";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddTeacher";
            Load += AddTeacher_Load;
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
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox txtFName;
        private TextBox txtMobile;
        private TextBox txtEmail;
        private RadioButton radioMale;
        private RadioButton radioFemale;
        private DateTimePicker dateTimePickerDOB;
        private ComboBox txtSemester;
        private ComboBox txtProgramming;
        private ComboBox txtDuration;
        private RichTextBox txtAddress;
        private Button btnSave;
    }
}