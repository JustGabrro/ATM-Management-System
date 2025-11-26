namespace ATM
{
    partial class Account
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
            panel1 = new Panel();
            label12 = new Label();
            label1 = new Label();
            AccNumTb = new TextBox();
            label3 = new Label();
            AccNameTb = new TextBox();
            label2 = new Label();
            AccLnameTb = new TextBox();
            label4 = new Label();
            AddressTb = new TextBox();
            label5 = new Label();
            PhoneTb = new TextBox();
            label6 = new Label();
            label7 = new Label();
            PinTb = new TextBox();
            label9 = new Label();
            EducationCb = new ComboBox();
            label10 = new Label();
            DOBdate = new DateTimePicker();
            label11 = new Label();
            LogoutBtn = new Button();
            LoginBtn = new Button();
            OccupationTb = new TextBox();
            panel2 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(27, 58, 87);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1000, 100);
            panel1.TabIndex = 1;
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Gray;
            label12.Location = new Point(962, 7);
            label12.Name = "label12";
            label12.Size = new Size(31, 31);
            label12.TabIndex = 18;
            label12.Text = "X";
            label12.TextAlign = ContentAlignment.TopCenter;
            label12.Click += label12_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.Font = new Font("Microsoft YaHei UI", 32.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 20);
            label1.Name = "label1";
            label1.Size = new Size(1000, 62);
            label1.TabIndex = 1;
            label1.Text = "ATM MANAGEMENT SYSTEM";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // AccNumTb
            // 
            AccNumTb.Font = new Font("Microsoft YaHei UI", 20.25F);
            AccNumTb.Location = new Point(41, 174);
            AccNumTb.Multiline = true;
            AccNumTb.Name = "AccNumTb";
            AccNumTb.Size = new Size(381, 42);
            AccNumTb.TabIndex = 8;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(35, 71, 102);
            label3.Location = new Point(41, 136);
            label3.Name = "label3";
            label3.Size = new Size(237, 35);
            label3.TabIndex = 7;
            label3.Text = "Account Number";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // AccNameTb
            // 
            AccNameTb.Font = new Font("Microsoft YaHei UI", 20.25F);
            AccNameTb.Location = new Point(41, 257);
            AccNameTb.Multiline = true;
            AccNameTb.Name = "AccNameTb";
            AccNameTb.Size = new Size(381, 42);
            AccNameTb.TabIndex = 10;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(35, 71, 102);
            label2.Location = new Point(41, 219);
            label2.Name = "label2";
            label2.Size = new Size(154, 35);
            label2.TabIndex = 9;
            label2.Text = "First Name";
            label2.TextAlign = ContentAlignment.TopCenter;
            // 
            // AccLnameTb
            // 
            AccLnameTb.Font = new Font("Microsoft YaHei UI", 20.25F);
            AccLnameTb.Location = new Point(41, 340);
            AccLnameTb.Multiline = true;
            AccLnameTb.Name = "AccLnameTb";
            AccLnameTb.Size = new Size(381, 42);
            AccLnameTb.TabIndex = 12;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft YaHei UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(35, 71, 102);
            label4.Location = new Point(41, 302);
            label4.Name = "label4";
            label4.Size = new Size(152, 35);
            label4.TabIndex = 11;
            label4.Text = "Last Name";
            label4.TextAlign = ContentAlignment.TopCenter;
            // 
            // AddressTb
            // 
            AddressTb.Font = new Font("Microsoft YaHei UI", 20.25F);
            AddressTb.Location = new Point(41, 423);
            AddressTb.Multiline = true;
            AddressTb.Name = "AddressTb";
            AddressTb.Size = new Size(381, 124);
            AddressTb.TabIndex = 14;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft YaHei UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(35, 71, 102);
            label5.Location = new Point(41, 385);
            label5.Name = "label5";
            label5.Size = new Size(119, 35);
            label5.TabIndex = 13;
            label5.Text = "Address";
            label5.TextAlign = ContentAlignment.TopCenter;
            // 
            // PhoneTb
            // 
            PhoneTb.Font = new Font("Microsoft YaHei UI", 20.25F);
            PhoneTb.Location = new Point(577, 423);
            PhoneTb.Multiline = true;
            PhoneTb.Name = "PhoneTb";
            PhoneTb.Size = new Size(381, 42);
            PhoneTb.TabIndex = 16;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft YaHei UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(35, 71, 102);
            label6.Location = new Point(577, 385);
            label6.Name = "label6";
            label6.Size = new Size(98, 35);
            label6.TabIndex = 15;
            label6.Text = "Phone";
            label6.TextAlign = ContentAlignment.TopCenter;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft YaHei UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(35, 71, 102);
            label7.Location = new Point(577, 219);
            label7.Name = "label7";
            label7.Size = new Size(144, 35);
            label7.TabIndex = 21;
            label7.Text = "Education";
            label7.TextAlign = ContentAlignment.TopCenter;
            // 
            // PinTb
            // 
            PinTb.Font = new Font("Microsoft YaHei UI", 20.25F);
            PinTb.Location = new Point(577, 174);
            PinTb.Multiline = true;
            PinTb.Name = "PinTb";
            PinTb.Size = new Size(381, 42);
            PinTb.TabIndex = 18;
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft YaHei UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(35, 71, 102);
            label9.Location = new Point(577, 136);
            label9.Name = "label9";
            label9.Size = new Size(62, 35);
            label9.TabIndex = 17;
            label9.Text = "PIN";
            label9.TextAlign = ContentAlignment.TopCenter;
            // 
            // EducationCb
            // 
            EducationCb.Font = new Font("Microsoft YaHei UI", 20.25F);
            EducationCb.FormattingEnabled = true;
            EducationCb.Items.AddRange(new object[] { "Non Graduate", "Under Graduate", "Post Graduate" });
            EducationCb.Location = new Point(577, 257);
            EducationCb.Name = "EducationCb";
            EducationCb.Size = new Size(381, 43);
            EducationCb.TabIndex = 23;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft YaHei UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.FromArgb(35, 71, 102);
            label10.Location = new Point(577, 302);
            label10.Name = "label10";
            label10.Size = new Size(165, 35);
            label10.TabIndex = 24;
            label10.Text = "Occupation";
            label10.TextAlign = ContentAlignment.TopCenter;
            // 
            // DOBdate
            // 
            DOBdate.Font = new Font("Microsoft YaHei UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            DOBdate.Location = new Point(577, 509);
            DOBdate.Name = "DOBdate";
            DOBdate.Size = new Size(381, 34);
            DOBdate.TabIndex = 26;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft YaHei UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(35, 71, 102);
            label11.Location = new Point(577, 468);
            label11.Name = "label11";
            label11.Size = new Size(75, 35);
            label11.TabIndex = 27;
            label11.Text = "DOB";
            label11.TextAlign = ContentAlignment.TopCenter;
            // 
            // LogoutBtn
            // 
            LogoutBtn.AutoSize = true;
            LogoutBtn.BackColor = Color.FromArgb(35, 71, 102);
            LogoutBtn.FlatStyle = FlatStyle.Flat;
            LogoutBtn.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LogoutBtn.ForeColor = Color.White;
            LogoutBtn.Location = new Point(577, 585);
            LogoutBtn.Name = "LogoutBtn";
            LogoutBtn.Size = new Size(144, 43);
            LogoutBtn.TabIndex = 29;
            LogoutBtn.Text = "Logout";
            LogoutBtn.UseVisualStyleBackColor = false;
            LogoutBtn.Click += LogoutBtn_Click;
            // 
            // LoginBtn
            // 
            LoginBtn.AutoSize = true;
            LoginBtn.BackColor = Color.FromArgb(35, 71, 102);
            LoginBtn.FlatStyle = FlatStyle.Flat;
            LoginBtn.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LoginBtn.ForeColor = Color.White;
            LoginBtn.Location = new Point(269, 585);
            LoginBtn.Name = "LoginBtn";
            LoginBtn.Size = new Size(153, 43);
            LoginBtn.TabIndex = 28;
            LoginBtn.Text = "Submit";
            LoginBtn.UseVisualStyleBackColor = false;
            LoginBtn.Click += LoginBtn_Click;
            // 
            // OccupationTb
            // 
            OccupationTb.Font = new Font("Microsoft YaHei UI", 15.75F);
            OccupationTb.Location = new Point(577, 340);
            OccupationTb.Multiline = true;
            OccupationTb.Name = "OccupationTb";
            OccupationTb.Size = new Size(381, 42);
            OccupationTb.TabIndex = 30;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(27, 58, 87);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 634);
            panel2.Name = "panel2";
            panel2.Size = new Size(1000, 16);
            panel2.TabIndex = 31;
            // 
            // Account
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 650);
            Controls.Add(panel2);
            Controls.Add(OccupationTb);
            Controls.Add(LogoutBtn);
            Controls.Add(LoginBtn);
            Controls.Add(label11);
            Controls.Add(DOBdate);
            Controls.Add(label10);
            Controls.Add(EducationCb);
            Controls.Add(label7);
            Controls.Add(PinTb);
            Controls.Add(label9);
            Controls.Add(PhoneTb);
            Controls.Add(label6);
            Controls.Add(AddressTb);
            Controls.Add(label5);
            Controls.Add(AccLnameTb);
            Controls.Add(label4);
            Controls.Add(AccNameTb);
            Controls.Add(label2);
            Controls.Add(AccNumTb);
            Controls.Add(label3);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Account";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Account";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TextBox AccNumTb;
        private Label label3;
        private TextBox AccNameTb;
        private Label label2;
        private TextBox AccLnameTb;
        private Label label4;
        private TextBox AddressTb;
        private Label label5;
        private TextBox PhoneTb;
        private Label label6;
        private Label label7;
        private TextBox PinTb;
        private Label label9;
        private ComboBox EducationCb;
        private Label label10;
        private DateTimePicker DOBdate;
        private Label label11;
        private Button LogoutBtn;
        private Button LoginBtn;
        private Label label12;
        private TextBox OccupationTb;
        private Panel panel2;
    }
}