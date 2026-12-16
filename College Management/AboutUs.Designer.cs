namespace College_Management
{
    partial class AboutUs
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutUs));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            richTextBox1 = new RichTextBox();
            richTextBox2 = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(4, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1673, 620);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 13.875F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(171, 734);
            label1.Name = "label1";
            label1.Size = new Size(225, 45);
            label1.TabIndex = 1;
            label1.Text = "College Hours";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 13.875F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Red;
            label2.Location = new Point(967, 734);
            label2.Name = "label2";
            label2.Size = new Size(180, 45);
            label2.TabIndex = 2;
            label2.Text = "Contact Us";
            // 
            // richTextBox1
            // 
            richTextBox1.Font = new Font("Calibri", 13.85F, FontStyle.Bold, GraphicsUnit.Point, 0);
            richTextBox1.Location = new Point(171, 801);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(740, 301);
            richTextBox1.TabIndex = 3;
            richTextBox1.Text = "Opening Hours:\n 7:00 AM To 12:00 PM\n\nPrincipal Meeting hours:\n  Monday, Thursday 2:00- 3:00 PM";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // richTextBox2
            // 
            richTextBox2.Font = new Font("Calibri", 13.85F, FontStyle.Bold, GraphicsUnit.Point, 0);
            richTextBox2.Location = new Point(949, 801);
            richTextBox2.Name = "richTextBox2";
            richTextBox2.Size = new Size(696, 301);
            richTextBox2.TabIndex = 4;
            richTextBox2.Text = "Himalayan Pyramid College\nBirjung,Parsa\nNepal\n\nPhone No: +977-9807149030\nEmail       : itsmemukesh267@gmail.com";
            // 
            // AboutUs
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1689, 1141);
            Controls.Add(richTextBox2);
            Controls.Add(richTextBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "AboutUs";
            Text = "AboutUs";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private RichTextBox richTextBox1;
        private RichTextBox richTextBox2;
    }
}