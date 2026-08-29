namespace Account_Registration
{
    partial class FrmRegistration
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistration));
            txtStudentNo = new TextBox();
            lblFormRegistration = new Label();
            pbFormRegistration = new PictureBox();
            lblStudentNo = new Label();
            txtContactNo = new TextBox();
            txtAge = new TextBox();
            txtMiddleName = new TextBox();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            cbProgram = new ComboBox();
            lblProgram = new Label();
            lblLastName = new Label();
            lblMiddleName = new Label();
            lblFirstName = new Label();
            lblContactNo = new Label();
            lblAge = new Label();
            lblPersonalInfo = new Label();
            lblAddress = new Label();
            txtAddress = new TextBox();
            btnNext = new Button();
            ((System.ComponentModel.ISupportInitialize)pbFormRegistration).BeginInit();
            SuspendLayout();
            // 
            // txtStudentNo
            // 
            txtStudentNo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStudentNo.Location = new Point(21, 154);
            txtStudentNo.Name = "txtStudentNo";
            txtStudentNo.Size = new Size(156, 25);
            txtStudentNo.TabIndex = 0;
            // 
            // lblFormRegistration
            // 
            lblFormRegistration.AutoSize = true;
            lblFormRegistration.Font = new Font("Britannic Bold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFormRegistration.ForeColor = Color.Purple;
            lblFormRegistration.Location = new Point(114, 33);
            lblFormRegistration.Name = "lblFormRegistration";
            lblFormRegistration.Size = new Size(232, 27);
            lblFormRegistration.TabIndex = 1;
            lblFormRegistration.Text = "FORM REGISTRATION";
            // 
            // pbFormRegistration
            // 
            pbFormRegistration.Image = (Image)resources.GetObject("pbFormRegistration.Image");
            pbFormRegistration.Location = new Point(21, 12);
            pbFormRegistration.Name = "pbFormRegistration";
            pbFormRegistration.Size = new Size(87, 69);
            pbFormRegistration.SizeMode = PictureBoxSizeMode.StretchImage;
            pbFormRegistration.TabIndex = 2;
            pbFormRegistration.TabStop = false;
            // 
            // lblStudentNo
            // 
            lblStudentNo.AutoSize = true;
            lblStudentNo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStudentNo.ForeColor = Color.Red;
            lblStudentNo.Location = new Point(21, 134);
            lblStudentNo.Name = "lblStudentNo";
            lblStudentNo.Size = new Size(86, 17);
            lblStudentNo.TabIndex = 3;
            lblStudentNo.Text = "Student No.:";
            // 
            // txtContactNo
            // 
            txtContactNo.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContactNo.Location = new Point(183, 265);
            txtContactNo.Name = "txtContactNo";
            txtContactNo.Size = new Size(156, 25);
            txtContactNo.TabIndex = 4;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.Location = new Point(21, 265);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(156, 25);
            txtAge.TabIndex = 5;
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleName.Location = new Point(345, 210);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(156, 25);
            txtMiddleName.TabIndex = 6;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.Location = new Point(183, 210);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(156, 25);
            txtFirstName.TabIndex = 7;
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.Location = new Point(21, 209);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(156, 25);
            txtLastName.TabIndex = 8;
            // 
            // cbProgram
            // 
            cbProgram.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProgram.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbProgram.FormattingEnabled = true;
            cbProgram.Items.AddRange(new object[] { "BS-Information Technology", "BS-Computer Engineering", "BS-Computer Science", "BS-Psychology", "BS-Criminology", "BS-Tourism Management", "BS-Accountancy", "BS-Hospitality Management", "BS-Secondary Education" });
            cbProgram.Location = new Point(183, 154);
            cbProgram.Name = "cbProgram";
            cbProgram.Size = new Size(254, 25);
            cbProgram.TabIndex = 9;
            // 
            // lblProgram
            // 
            lblProgram.AutoSize = true;
            lblProgram.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProgram.ForeColor = Color.Red;
            lblProgram.Location = new Point(183, 134);
            lblProgram.Name = "lblProgram";
            lblProgram.Size = new Size(65, 17);
            lblProgram.TabIndex = 10;
            lblProgram.Text = "Program:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLastName.ForeColor = Color.Red;
            lblLastName.Location = new Point(21, 190);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(77, 17);
            lblLastName.TabIndex = 11;
            lblLastName.Text = "Last Name:";
            // 
            // lblMiddleName
            // 
            lblMiddleName.AutoSize = true;
            lblMiddleName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMiddleName.ForeColor = Color.Red;
            lblMiddleName.Location = new Point(345, 190);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Size = new Size(95, 17);
            lblMiddleName.TabIndex = 12;
            lblMiddleName.Text = "Middle Name:";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFirstName.ForeColor = Color.Red;
            lblFirstName.Location = new Point(183, 190);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(79, 17);
            lblFirstName.TabIndex = 13;
            lblFirstName.Text = "First Name:";
            // 
            // lblContactNo
            // 
            lblContactNo.AutoSize = true;
            lblContactNo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContactNo.ForeColor = Color.Red;
            lblContactNo.Location = new Point(183, 245);
            lblContactNo.Name = "lblContactNo";
            lblContactNo.Size = new Size(85, 17);
            lblContactNo.TabIndex = 14;
            lblContactNo.Text = "Contact No.:";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAge.ForeColor = Color.Red;
            lblAge.Location = new Point(21, 244);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(36, 17);
            lblAge.TabIndex = 15;
            lblAge.Text = "Age:";
            // 
            // lblPersonalInfo
            // 
            lblPersonalInfo.AutoSize = true;
            lblPersonalInfo.Font = new Font("Britannic Bold", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblPersonalInfo.ForeColor = Color.Purple;
            lblPersonalInfo.Location = new Point(21, 102);
            lblPersonalInfo.Name = "lblPersonalInfo";
            lblPersonalInfo.Size = new Size(177, 17);
            lblPersonalInfo.TabIndex = 16;
            lblPersonalInfo.Text = "- Personal Information -";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddress.ForeColor = Color.Red;
            lblAddress.Location = new Point(21, 302);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(61, 17);
            lblAddress.TabIndex = 17;
            lblAddress.Text = "Address:";
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAddress.Location = new Point(21, 322);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(480, 102);
            txtAddress.TabIndex = 18;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.FromArgb(0, 192, 0);
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Font = new Font("Book Antiqua", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNext.Location = new Point(426, 431);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(75, 27);
            btnNext.TabIndex = 19;
            btnNext.Text = "NEXT";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // FrmRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            ClientSize = new Size(523, 474);
            Controls.Add(btnNext);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(lblPersonalInfo);
            Controls.Add(lblAge);
            Controls.Add(lblContactNo);
            Controls.Add(lblFirstName);
            Controls.Add(lblMiddleName);
            Controls.Add(lblLastName);
            Controls.Add(lblProgram);
            Controls.Add(cbProgram);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Controls.Add(txtMiddleName);
            Controls.Add(txtAge);
            Controls.Add(txtContactNo);
            Controls.Add(lblStudentNo);
            Controls.Add(pbFormRegistration);
            Controls.Add(lblFormRegistration);
            Controls.Add(txtStudentNo);
            Name = "FrmRegistration";
            Text = "Form Registration";
            ((System.ComponentModel.ISupportInitialize)pbFormRegistration).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtStudentNo;
        private Label lblFormRegistration;
        private PictureBox pbFormRegistration;
        private Label lblStudentNo;
        private TextBox txtContactNo;
        private TextBox txtAge;
        private TextBox txtMiddleName;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private ComboBox cbProgram;
        private Label lblProgram;
        private Label lblLastName;
        private Label lblMiddleName;
        private Label lblFirstName;
        private Label lblContactNo;
        private Label lblAge;
        private Label lblPersonalInfo;
        private Label lblAddress;
        private TextBox txtAddress;
        private Button btnNext;
    }
}
