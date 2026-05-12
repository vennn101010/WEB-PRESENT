namespace CRUD_APP
{
    partial class RegisterStudent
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
            label1 = new Label();
            label2 = new Label();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            label3 = new Label();
            label4 = new Label();
            cmbCourse = new ComboBox();
            cmbSection = new ComboBox();
            label5 = new Label();
            txtAge = new TextBox();
            label6 = new Label();
            btnSave = new Button();
            pictureBox1 = new PictureBox();
            label7 = new Label();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Highlight;
            label1.Location = new Point(94, 80);
            label1.Name = "label1";
            label1.Size = new Size(275, 21);
            label1.TabIndex = 0;
            label1.Text = "REGISTER STUDENT INFORMATION";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.Highlight;
            label2.Location = new Point(12, 131);
            label2.Name = "label2";
            label2.Size = new Size(96, 21);
            label2.TabIndex = 1;
            label2.Text = "First Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.BackColor = SystemColors.Menu;
            txtFirstName.Location = new Point(116, 128);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(237, 29);
            txtFirstName.TabIndex = 2;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(116, 168);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(237, 29);
            txtLastName.TabIndex = 4;
            txtLastName.TextChanged += txtLastName_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Highlight;
            label3.Location = new Point(12, 171);
            label3.Name = "label3";
            label3.Size = new Size(94, 21);
            label3.TabIndex = 3;
            label3.Text = "Last Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.Highlight;
            label4.Location = new Point(40, 213);
            label4.Name = "label4";
            label4.Size = new Size(66, 21);
            label4.TabIndex = 5;
            label4.Text = "Course:";
            // 
            // cmbCourse
            // 
            cmbCourse.FormattingEnabled = true;
            cmbCourse.Location = new Point(116, 210);
            cmbCourse.Name = "cmbCourse";
            cmbCourse.Size = new Size(237, 29);
            cmbCourse.TabIndex = 6;
            // 
            // cmbSection
            // 
            cmbSection.FormattingEnabled = true;
            cmbSection.Location = new Point(116, 255);
            cmbSection.Name = "cmbSection";
            cmbSection.Size = new Size(237, 29);
            cmbSection.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.Highlight;
            label5.Location = new Point(35, 258);
            label5.Name = "label5";
            label5.Size = new Size(71, 21);
            label5.TabIndex = 7;
            label5.Text = "Section:";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(116, 299);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(237, 29);
            txtAge.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.Highlight;
            label6.Location = new Point(62, 302);
            label6.Name = "label6";
            label6.Size = new Size(44, 21);
            label6.TabIndex = 9;
            label6.Text = "Age:";
            // 
            // btnSave
            // 
            btnSave.BackColor = SystemColors.Highlight;
            btnSave.Location = new Point(116, 343);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(237, 43);
            btnSave.TabIndex = 11;
            btnSave.Text = "SAVE RECORD";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.Highlight;
            pictureBox1.Image = Properties.Resources.CCST_LOGO___NEW__1_;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(53, 50);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.Highlight;
            label7.Font = new Font("Bahnschrift Condensed", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(71, 12);
            label7.Name = "label7";
            label7.Size = new Size(127, 50);
            label7.TabIndex = 13;
            label7.Text = "CLARK  COLLEGE \r\n\r\n";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = SystemColors.Highlight;
            label8.Font = new Font("Bahnschrift Condensed", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.WindowText;
            label8.Location = new Point(71, 46);
            label8.Name = "label8";
            label8.Size = new Size(133, 16);
            label8.TabIndex = 14;
            label8.Text = "OF SCIENCE AND TECHNOLOGY";
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(434, 446);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(pictureBox1);
            Controls.Add(btnSave);
            Controls.Add(txtAge);
            Controls.Add(label6);
            Controls.Add(cmbSection);
            Controls.Add(label5);
            Controls.Add(cmbCourse);
            Controls.Add(label4);
            Controls.Add(txtLastName);
            Controls.Add(label3);
            Controls.Add(txtFirstName);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Margin = new Padding(4);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            Load += RegisterStudent_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private Label label3;
        private Label label4;
        private ComboBox cmbCourse;
        private ComboBox cmbSection;
        private Label label5;
        private TextBox txtAge;
        private Label label6;
        private Button btnSave;
        private PictureBox pictureBox1;
        private Label label7;
        private Label label8;
    }
}