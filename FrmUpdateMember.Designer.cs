namespace ClubRegistration
{
    partial class FrmUpdateMember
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
            lbStudentNo = new Label();
            txtLastName = new TextBox();
            lbLastName = new Label();
            txtAge = new TextBox();
            lbAge = new Label();
            txtFirstName = new TextBox();
            lbFirstName = new Label();
            txtMiddleInitial = new TextBox();
            lbMiddleName = new Label();
            lbProgram = new Label();
            cbPrograms = new ComboBox();
            panel1 = new Panel();
            lbHeader = new Label();
            btnRegister = new Button();
            cbGender = new ComboBox();
            lbGender = new Label();
            cbStudentNo = new ComboBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lbStudentNo
            // 
            lbStudentNo.AutoSize = true;
            lbStudentNo.Font = new Font("Segoe UI", 14.25F);
            lbStudentNo.ForeColor = Color.White;
            lbStudentNo.Location = new Point(66, 129);
            lbStudentNo.Name = "lbStudentNo";
            lbStudentNo.Size = new Size(106, 25);
            lbStudentNo.TabIndex = 0;
            lbStudentNo.Text = "Student No";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(178, 218);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(317, 25);
            txtLastName.TabIndex = 3;
            // 
            // lbLastName
            // 
            lbLastName.AutoSize = true;
            lbLastName.Font = new Font("Segoe UI", 14.25F);
            lbLastName.ForeColor = Color.White;
            lbLastName.Location = new Point(72, 215);
            lbLastName.Name = "lbLastName";
            lbLastName.Size = new Size(100, 25);
            lbLastName.TabIndex = 2;
            lbLastName.Text = "Last Name";
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(178, 339);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(317, 25);
            txtAge.TabIndex = 5;
            // 
            // lbAge
            // 
            lbAge.AutoSize = true;
            lbAge.Font = new Font("Segoe UI", 14.25F);
            lbAge.ForeColor = Color.White;
            lbAge.Location = new Point(127, 336);
            lbAge.Name = "lbAge";
            lbAge.Size = new Size(45, 25);
            lbAge.TabIndex = 4;
            lbAge.Text = "Age";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(178, 259);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(317, 25);
            txtFirstName.TabIndex = 11;
            // 
            // lbFirstName
            // 
            lbFirstName.AutoSize = true;
            lbFirstName.Font = new Font("Segoe UI", 14.25F);
            lbFirstName.ForeColor = Color.White;
            lbFirstName.Location = new Point(70, 259);
            lbFirstName.Name = "lbFirstName";
            lbFirstName.Size = new Size(102, 25);
            lbFirstName.TabIndex = 10;
            lbFirstName.Text = "First Name";
            // 
            // txtMiddleInitial
            // 
            txtMiddleInitial.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleInitial.Location = new Point(178, 300);
            txtMiddleInitial.Name = "txtMiddleInitial";
            txtMiddleInitial.Size = new Size(317, 25);
            txtMiddleInitial.TabIndex = 13;
            // 
            // lbMiddleName
            // 
            lbMiddleName.AutoSize = true;
            lbMiddleName.Font = new Font("Segoe UI", 14.25F);
            lbMiddleName.ForeColor = Color.White;
            lbMiddleName.Location = new Point(43, 300);
            lbMiddleName.Name = "lbMiddleName";
            lbMiddleName.Size = new Size(126, 25);
            lbMiddleName.TabIndex = 12;
            lbMiddleName.Text = "Middle Name";
            // 
            // lbProgram
            // 
            lbProgram.AutoSize = true;
            lbProgram.Font = new Font("Segoe UI", 14.25F);
            lbProgram.ForeColor = Color.White;
            lbProgram.Location = new Point(87, 175);
            lbProgram.Name = "lbProgram";
            lbProgram.Size = new Size(85, 25);
            lbProgram.TabIndex = 14;
            lbProgram.Text = "Program";
            // 
            // cbPrograms
            // 
            cbPrograms.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPrograms.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbPrograms.FormattingEnabled = true;
            cbPrograms.Location = new Point(178, 175);
            cbPrograms.Name = "cbPrograms";
            cbPrograms.Size = new Size(317, 25);
            cbPrograms.TabIndex = 15;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(lbHeader);
            panel1.Location = new Point(1, -7);
            panel1.Name = "panel1";
            panel1.Size = new Size(560, 97);
            panel1.TabIndex = 16;
            // 
            // lbHeader
            // 
            lbHeader.AutoSize = true;
            lbHeader.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbHeader.ForeColor = Color.White;
            lbHeader.Location = new Point(31, 29);
            lbHeader.Name = "lbHeader";
            lbHeader.Size = new Size(366, 47);
            lbHeader.TabIndex = 17;
            lbHeader.Text = "Update Member info";
            // 
            // btnRegister
            // 
            btnRegister.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.Location = new Point(188, 443);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(201, 59);
            btnRegister.TabIndex = 17;
            btnRegister.Text = "Next";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // cbGender
            // 
            cbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cbGender.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbGender.FormattingEnabled = true;
            cbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cbGender.Location = new Point(178, 378);
            cbGender.Name = "cbGender";
            cbGender.Size = new Size(317, 25);
            cbGender.TabIndex = 19;
            // 
            // lbGender
            // 
            lbGender.AutoSize = true;
            lbGender.Font = new Font("Segoe UI", 14.25F);
            lbGender.ForeColor = Color.White;
            lbGender.Location = new Point(98, 375);
            lbGender.Name = "lbGender";
            lbGender.Size = new Size(74, 25);
            lbGender.TabIndex = 18;
            lbGender.Text = "Gender";
            // 
            // cbStudentNo
            // 
            cbStudentNo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbStudentNo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbStudentNo.FormattingEnabled = true;
            cbStudentNo.Location = new Point(178, 132);
            cbStudentNo.Name = "cbStudentNo";
            cbStudentNo.Size = new Size(317, 25);
            cbStudentNo.TabIndex = 20;
            cbStudentNo.SelectedIndexChanged += cbStudentNo_SelectedIndexChanged;
            // 
            // FrmUpdateMember
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(560, 541);
            Controls.Add(cbStudentNo);
            Controls.Add(cbGender);
            Controls.Add(lbGender);
            Controls.Add(btnRegister);
            Controls.Add(panel1);
            Controls.Add(cbPrograms);
            Controls.Add(lbProgram);
            Controls.Add(txtMiddleInitial);
            Controls.Add(lbMiddleName);
            Controls.Add(txtFirstName);
            Controls.Add(lbFirstName);
            Controls.Add(txtAge);
            Controls.Add(lbAge);
            Controls.Add(txtLastName);
            Controls.Add(lbLastName);
            Controls.Add(lbStudentNo);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmUpdateMember";
            Text = "Registration Form";
            Load += frmRegistration_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbStudentNo;
        private TextBox txtLastName;
        private Label lbLastName;
        private TextBox txtAge;
        private Label lbAge;
        private TextBox txtFirstName;
        private Label lbFirstName;
        private TextBox txtMiddleInitial;
        private Label lbMiddleName;
        private Label lbProgram;
        private ComboBox cbPrograms;
        private Panel panel1;
        private Label lbHeader;
        private Button btnRegister;
        private ComboBox cbGender;
        private Label lbGender;
        private ComboBox cbStudentNo;
    }
}
