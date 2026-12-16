namespace College_Management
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
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            btnLogin = new Button();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label8 = new Label();
            label7 = new Label();
            menuStrip1 = new MenuStrip();
            admissionToolStripMenuItem = new ToolStripMenuItem();
            newAdmissionToolStripMenuItem = new ToolStripMenuItem();
            updateCourseToolStripMenuItem = new ToolStripMenuItem();
            feeToolStripMenuItem = new ToolStripMenuItem();
            studentDetailsToolStripMenuItem = new ToolStripMenuItem();
            searchStuToolStripMenuItem = new ToolStripMenuItem();
            individualDetailsToolStripMenuItem = new ToolStripMenuItem();
            teachersToolStripMenuItem = new ToolStripMenuItem();
            addTeachersInformationToolStripMenuItem = new ToolStripMenuItem();
            searchToolStripMenuItem = new ToolStripMenuItem();
            removeStudentsToolStripMenuItem = new ToolStripMenuItem();
            aboutUsToolStripMenuItem = new ToolStripMenuItem();
            exitSystemToolStripMenuItem = new ToolStripMenuItem();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("MV Boli", 28.125F, FontStyle.Bold);
            label4.Location = new Point(527, 994);
            label4.Name = "label4";
            label4.Size = new Size(376, 98);
            label4.TabIndex = 0;
            label4.Text = "COLLEGE";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("MV Boli", 28.125F, FontStyle.Bold);
            label5.Location = new Point(613, 1092);
            label5.Name = "label5";
            label5.Size = new Size(595, 98);
            label5.TabIndex = 1;
            label5.Text = "MANAGEMENT";
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("MV Boli", 28.125F, FontStyle.Bold);
            label6.Location = new Point(887, 1190);
            label6.Name = "label6";
            label6.Size = new Size(349, 98);
            label6.TabIndex = 2;
            label6.Text = "SYSTEM";
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(btnLogin);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Location = new Point(1315, 437);
            panel1.Name = "panel1";
            panel1.Size = new Size(795, 453);
            panel1.TabIndex = 3;
            panel1.Paint += panel1_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(271, 19);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(231, 68);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(352, 319);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(150, 46);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(271, 223);
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.Size = new Size(402, 39);
            textBox2.TabIndex = 3;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(271, 123);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(402, 39);
            textBox1.TabIndex = 2;
            textBox1.MouseDown += textBox1_MouseDown;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(47, 230);
            label8.Name = "label8";
            label8.Size = new Size(111, 32);
            label8.TabIndex = 1;
            label8.Text = "Password";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(47, 126);
            label7.Name = "label7";
            label7.Size = new Size(121, 32);
            label7.TabIndex = 0;
            label7.Text = "Username";
            label7.Click += label7_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(32, 32);
            menuStrip1.Items.AddRange(new ToolStripItem[] { admissionToolStripMenuItem, feeToolStripMenuItem, studentDetailsToolStripMenuItem, teachersToolStripMenuItem, removeStudentsToolStripMenuItem, aboutUsToolStripMenuItem, exitSystemToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(2359, 100);
            menuStrip1.TabIndex = 4;
            menuStrip1.Text = "menuStrip1";
            // 
            // admissionToolStripMenuItem
            // 
            admissionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newAdmissionToolStripMenuItem, updateCourseToolStripMenuItem });
            admissionToolStripMenuItem.Image = (Image)resources.GetObject("admissionToolStripMenuItem.Image");
            admissionToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            admissionToolStripMenuItem.Name = "admissionToolStripMenuItem";
            admissionToolStripMenuItem.Size = new Size(144, 96);
            admissionToolStripMenuItem.Text = "Admission";
            admissionToolStripMenuItem.TextImageRelation = TextImageRelation.TextAboveImage;
            // 
            // newAdmissionToolStripMenuItem
            // 
            newAdmissionToolStripMenuItem.Name = "newAdmissionToolStripMenuItem";
            newAdmissionToolStripMenuItem.Size = new Size(312, 44);
            newAdmissionToolStripMenuItem.Text = "New Admission";
            newAdmissionToolStripMenuItem.Click += newAdmissionToolStripMenuItem_Click;
            // 
            // updateCourseToolStripMenuItem
            // 
            updateCourseToolStripMenuItem.Name = "updateCourseToolStripMenuItem";
            updateCourseToolStripMenuItem.Size = new Size(312, 44);
            updateCourseToolStripMenuItem.Text = "Update Course";
            updateCourseToolStripMenuItem.Click += updateCourseToolStripMenuItem_Click;
            // 
            // feeToolStripMenuItem
            // 
            feeToolStripMenuItem.Image = (Image)resources.GetObject("feeToolStripMenuItem.Image");
            feeToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            feeToolStripMenuItem.Name = "feeToolStripMenuItem";
            feeToolStripMenuItem.Size = new Size(80, 96);
            feeToolStripMenuItem.Text = "Fee";
            feeToolStripMenuItem.TextImageRelation = TextImageRelation.TextAboveImage;
            feeToolStripMenuItem.Click += feeToolStripMenuItem_Click;
            // 
            // studentDetailsToolStripMenuItem
            // 
            studentDetailsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { searchStuToolStripMenuItem, individualDetailsToolStripMenuItem });
            studentDetailsToolStripMenuItem.Image = (Image)resources.GetObject("studentDetailsToolStripMenuItem.Image");
            studentDetailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            studentDetailsToolStripMenuItem.Name = "studentDetailsToolStripMenuItem";
            studentDetailsToolStripMenuItem.Size = new Size(196, 96);
            studentDetailsToolStripMenuItem.Text = "Student Details";
            studentDetailsToolStripMenuItem.TextImageRelation = TextImageRelation.TextAboveImage;
            // 
            // searchStuToolStripMenuItem
            // 
            searchStuToolStripMenuItem.Name = "searchStuToolStripMenuItem";
            searchStuToolStripMenuItem.Size = new Size(330, 44);
            searchStuToolStripMenuItem.Text = "Search Students";
            searchStuToolStripMenuItem.Click += searchStuToolStripMenuItem_Click;
            // 
            // individualDetailsToolStripMenuItem
            // 
            individualDetailsToolStripMenuItem.Name = "individualDetailsToolStripMenuItem";
            individualDetailsToolStripMenuItem.Size = new Size(330, 44);
            individualDetailsToolStripMenuItem.Text = "Individual Details";
            individualDetailsToolStripMenuItem.Click += individualDetailsToolStripMenuItem_Click;
            // 
            // teachersToolStripMenuItem
            // 
            teachersToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addTeachersInformationToolStripMenuItem, searchToolStripMenuItem });
            teachersToolStripMenuItem.Image = (Image)resources.GetObject("teachersToolStripMenuItem.Image");
            teachersToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            teachersToolStripMenuItem.Name = "teachersToolStripMenuItem";
            teachersToolStripMenuItem.Size = new Size(126, 96);
            teachersToolStripMenuItem.Text = "Teachers";
            teachersToolStripMenuItem.TextImageRelation = TextImageRelation.TextAboveImage;
            // 
            // addTeachersInformationToolStripMenuItem
            // 
            addTeachersInformationToolStripMenuItem.Name = "addTeachersInformationToolStripMenuItem";
            addTeachersInformationToolStripMenuItem.Size = new Size(421, 44);
            addTeachersInformationToolStripMenuItem.Text = "Add Teachers Information";
            addTeachersInformationToolStripMenuItem.Click += addTeachersInformationToolStripMenuItem_Click;
            // 
            // searchToolStripMenuItem
            // 
            searchToolStripMenuItem.Name = "searchToolStripMenuItem";
            searchToolStripMenuItem.Size = new Size(421, 44);
            searchToolStripMenuItem.Text = "Search";
            searchToolStripMenuItem.Click += searchToolStripMenuItem_Click;
            // 
            // removeStudentsToolStripMenuItem
            // 
            removeStudentsToolStripMenuItem.Image = (Image)resources.GetObject("removeStudentsToolStripMenuItem.Image");
            removeStudentsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            removeStudentsToolStripMenuItem.Name = "removeStudentsToolStripMenuItem";
            removeStudentsToolStripMenuItem.Size = new Size(220, 96);
            removeStudentsToolStripMenuItem.Text = "Remove Students";
            removeStudentsToolStripMenuItem.TextImageRelation = TextImageRelation.TextAboveImage;
            removeStudentsToolStripMenuItem.Click += removeStudentsToolStripMenuItem_Click;
            // 
            // aboutUsToolStripMenuItem
            // 
            aboutUsToolStripMenuItem.Image = (Image)resources.GetObject("aboutUsToolStripMenuItem.Image");
            aboutUsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            aboutUsToolStripMenuItem.Name = "aboutUsToolStripMenuItem";
            aboutUsToolStripMenuItem.Size = new Size(132, 96);
            aboutUsToolStripMenuItem.Text = "About Us";
            aboutUsToolStripMenuItem.TextImageRelation = TextImageRelation.TextAboveImage;
            aboutUsToolStripMenuItem.Click += aboutUsToolStripMenuItem_Click;
            // 
            // exitSystemToolStripMenuItem
            // 
            exitSystemToolStripMenuItem.Image = (Image)resources.GetObject("exitSystemToolStripMenuItem.Image");
            exitSystemToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            exitSystemToolStripMenuItem.Name = "exitSystemToolStripMenuItem";
            exitSystemToolStripMenuItem.Size = new Size(154, 96);
            exitSystemToolStripMenuItem.Text = "Exit System";
            exitSystemToolStripMenuItem.TextImageRelation = TextImageRelation.TextAboveImage;
            exitSystemToolStripMenuItem.Click += exitSystemToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(2359, 1132);
            Controls.Add(panel1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Panel panel1;
        private Label label8;
        private Label label7;
        private PictureBox pictureBox1;
        private Button btnLogin;
        private TextBox textBox2;
        private TextBox textBox1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem admissionToolStripMenuItem;
        private ToolStripMenuItem newAdmissionToolStripMenuItem;
        private ToolStripMenuItem updateCourseToolStripMenuItem;
        private ToolStripMenuItem feeToolStripMenuItem;
        private ToolStripMenuItem studentDetailsToolStripMenuItem;
        private ToolStripMenuItem searchStuToolStripMenuItem;
        private ToolStripMenuItem individualDetailsToolStripMenuItem;
        private ToolStripMenuItem teachersToolStripMenuItem;
        private ToolStripMenuItem addTeachersInformationToolStripMenuItem;
        private ToolStripMenuItem searchToolStripMenuItem;
        private ToolStripMenuItem removeStudentsToolStripMenuItem;
        private ToolStripMenuItem aboutUsToolStripMenuItem;
        private ToolStripMenuItem exitSystemToolStripMenuItem;
    }
}
