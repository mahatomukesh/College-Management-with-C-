namespace College_Management
{
    partial class StudentRemove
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentRemove));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            txtRegID = new TextBox();
            btnDel = new Button();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            dataGridViewDELStudent = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDELStudent).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(307, 124);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(289, 310);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(734, 97);
            label1.Name = "label1";
            label1.Size = new Size(367, 45);
            label1.TabIndex = 1;
            label1.Text = "Delete Student Record";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(793, 220);
            label2.Name = "label2";
            label2.Size = new Size(247, 45);
            label2.TabIndex = 2;
            label2.Text = "Registration ID";
            // 
            // btnDel
            // 
            btnDel.Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDel.ForeColor = Color.Red;
            btnDel.Location = new Point(890, 388);
            btnDel.Name = "btnDel";
            btnDel.Size = new Size(150, 46);
            btnDel.TabIndex = 4;
            btnDel.Text = "Delete";
            btnDel.UseVisualStyleBackColor = true;
            btnDel.Click += btnDel_Click;
            // 
            // dataGridViewDELStudent
            // 
            dataGridViewDELStudent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewDELStudent.Location = new Point(12, 461);
            dataGridViewDELStudent.Name = "dataGridViewDELStudent";
            dataGridViewDELStudent.RowHeadersWidth = 82;
            dataGridViewDELStudent.Size = new Size(1676, 447);
            dataGridViewDELStudent.TabIndex = 5;
            // 
            // StudentRemove
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1716, 940);
            Controls.Add(dataGridViewDELStudent);
            Controls.Add(btnDel);
            Controls.Add(txtRegID);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "StudentRemove";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StudentRemove";
            Load += StudentRemove_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDELStudent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private TextBox txtRegID;
        private Button btnDel;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private DataGridView dataGridViewDELStudent;
    }
}