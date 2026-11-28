namespace ClubRegistration
{
    partial class FrmClubRegistration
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
            lbStudentID = new Label();
            txtStudentNo = new TextBox();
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
            cbGender = new ComboBox();
            lbGender = new Label();
            btnRefresh = new Button();
            dataGridView1 = new DataGridView();
            lbList = new Label();
            btnRegister = new Button();
            btnUpdate = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lbStudentID
            // 
            lbStudentID.AutoSize = true;
            lbStudentID.Font = new Font("Segoe UI", 14.25F);
            lbStudentID.ForeColor = Color.White;
            lbStudentID.Location = new Point(365, 142);
            lbStudentID.Name = "lbStudentID";
            lbStudentID.Size = new Size(99, 25);
            lbStudentID.TabIndex = 0;
            lbStudentID.Text = "Student ID";
            // 
            // txtStudentNo
            // 
            txtStudentNo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStudentNo.Location = new Point(470, 142);
            txtStudentNo.Name = "txtStudentNo";
            txtStudentNo.Size = new Size(382, 25);
            txtStudentNo.TabIndex = 1;
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(158, 142);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(190, 25);
            txtLastName.TabIndex = 3;
            // 
            // lbLastName
            // 
            lbLastName.AutoSize = true;
            lbLastName.Font = new Font("Segoe UI", 14.25F);
            lbLastName.ForeColor = Color.White;
            lbLastName.Location = new Point(43, 142);
            lbLastName.Name = "lbLastName";
            lbLastName.Size = new Size(100, 25);
            lbLastName.TabIndex = 2;
            lbLastName.Text = "Last Name";
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(758, 194);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(94, 25);
            txtAge.TabIndex = 5;
            // 
            // lbAge
            // 
            lbAge.AutoSize = true;
            lbAge.Font = new Font("Segoe UI", 14.25F);
            lbAge.ForeColor = Color.White;
            lbAge.Location = new Point(707, 194);
            lbAge.Name = "lbAge";
            lbAge.Size = new Size(45, 25);
            lbAge.TabIndex = 4;
            lbAge.Text = "Age";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(157, 191);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(191, 25);
            txtFirstName.TabIndex = 11;
            // 
            // lbFirstName
            // 
            lbFirstName.AutoSize = true;
            lbFirstName.Font = new Font("Segoe UI", 14.25F);
            lbFirstName.ForeColor = Color.White;
            lbFirstName.Location = new Point(49, 191);
            lbFirstName.Name = "lbFirstName";
            lbFirstName.Size = new Size(102, 25);
            lbFirstName.TabIndex = 10;
            lbFirstName.Text = "First Name";
            // 
            // txtMiddleInitial
            // 
            txtMiddleInitial.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleInitial.Location = new Point(157, 242);
            txtMiddleInitial.Name = "txtMiddleInitial";
            txtMiddleInitial.Size = new Size(191, 25);
            txtMiddleInitial.TabIndex = 13;
            // 
            // lbMiddleName
            // 
            lbMiddleName.AutoSize = true;
            lbMiddleName.Font = new Font("Segoe UI", 14.25F);
            lbMiddleName.ForeColor = Color.White;
            lbMiddleName.Location = new Point(25, 242);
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
            lbProgram.Location = new Point(379, 239);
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
            cbPrograms.Location = new Point(470, 242);
            cbPrograms.Name = "cbPrograms";
            cbPrograms.Size = new Size(382, 25);
            cbPrograms.TabIndex = 15;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(lbHeader);
            panel1.Location = new Point(1, -7);
            panel1.Name = "panel1";
            panel1.Size = new Size(1021, 92);
            panel1.TabIndex = 16;
            // 
            // lbHeader
            // 
            lbHeader.AutoSize = true;
            lbHeader.Font = new Font("Segoe UI", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbHeader.ForeColor = Color.White;
            lbHeader.Location = new Point(30, 23);
            lbHeader.Name = "lbHeader";
            lbHeader.Size = new Size(306, 47);
            lbHeader.TabIndex = 17;
            lbHeader.Text = "Club Registration";
            // 
            // cbGender
            // 
            cbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cbGender.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbGender.FormattingEnabled = true;
            cbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cbGender.Location = new Point(470, 194);
            cbGender.Name = "cbGender";
            cbGender.Size = new Size(219, 25);
            cbGender.TabIndex = 19;
            // 
            // lbGender
            // 
            lbGender.AutoSize = true;
            lbGender.Font = new Font("Segoe UI", 14.25F);
            lbGender.ForeColor = Color.White;
            lbGender.Location = new Point(390, 194);
            lbGender.Name = "lbGender";
            lbGender.Size = new Size(74, 25);
            lbGender.TabIndex = 18;
            lbGender.Text = "Gender";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.Black;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(869, 354);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(136, 42);
            btnRefresh.TabIndex = 22;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(40, 352);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(812, 180);
            dataGridView1.TabIndex = 23;
            // 
            // lbList
            // 
            lbList.AutoSize = true;
            lbList.Font = new Font("Segoe UI", 14.25F);
            lbList.ForeColor = Color.White;
            lbList.Location = new Point(40, 313);
            lbList.Name = "lbList";
            lbList.Size = new Size(190, 25);
            lbList.TabIndex = 24;
            lbList.Text = "List of Club Members";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.Black;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(869, 142);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(136, 42);
            btnRegister.TabIndex = 25;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click_1;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Black;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(869, 194);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(136, 42);
            btnUpdate.TabIndex = 26;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // FrmClubRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(1021, 555);
            Controls.Add(btnUpdate);
            Controls.Add(btnRegister);
            Controls.Add(lbList);
            Controls.Add(dataGridView1);
            Controls.Add(btnRefresh);
            Controls.Add(cbGender);
            Controls.Add(lbGender);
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
            Controls.Add(txtStudentNo);
            Controls.Add(lbStudentID);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmClubRegistration";
            Text = "Registration Form";
            Load += frmRegistration_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbStudentID;
        private TextBox txtStudentNo;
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
        private ComboBox cbGender;
        private Label lbGender;
        private Button btnRefresh;
        private DataGridView dataGridView1;
        private Label lbList;
        private Button btnRegister;
        private Button btnUpdate;
    }
}
