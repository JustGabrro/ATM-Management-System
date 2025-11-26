namespace ATM
{
    partial class ChangePin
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
            button25 = new Button();
            button15 = new Button();
            Pin2Tb = new TextBox();
            label4 = new Label();
            Pin1Tb = new TextBox();
            label3 = new Label();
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
            panel1.Size = new Size(800, 100);
            panel1.TabIndex = 10;
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Gray;
            label12.Location = new Point(762, 7);
            label12.Name = "label12";
            label12.Size = new Size(31, 31);
            label12.TabIndex = 20;
            label12.Text = "X";
            label12.TextAlign = ContentAlignment.TopCenter;
            label12.Click += label12_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.Font = new Font("Microsoft YaHei UI", 32.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 18);
            label1.Name = "label1";
            label1.Size = new Size(800, 62);
            label1.TabIndex = 1;
            label1.Text = "ATM MANAGEMENT SYSTEM";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // button25
            // 
            button25.AutoSize = true;
            button25.BackColor = Color.FromArgb(35, 71, 102);
            button25.FlatStyle = FlatStyle.Flat;
            button25.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button25.ForeColor = Color.White;
            button25.Location = new Point(430, 369);
            button25.Name = "button25";
            button25.Size = new Size(185, 59);
            button25.TabIndex = 18;
            button25.Text = "Back";
            button25.UseVisualStyleBackColor = false;
            button25.Click += button25_Click;
            // 
            // button15
            // 
            button15.AutoSize = true;
            button15.BackColor = Color.FromArgb(35, 71, 102);
            button15.FlatStyle = FlatStyle.Flat;
            button15.Font = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button15.ForeColor = Color.White;
            button15.Location = new Point(181, 369);
            button15.Name = "button15";
            button15.Size = new Size(185, 59);
            button15.TabIndex = 17;
            button15.Text = "Change";
            button15.UseVisualStyleBackColor = false;
            button15.Click += button15_Click;
            // 
            // Pin2Tb
            // 
            Pin2Tb.Font = new Font("Microsoft YaHei UI", 20.25F);
            Pin2Tb.Location = new Point(123, 265);
            Pin2Tb.Multiline = true;
            Pin2Tb.Name = "Pin2Tb";
            Pin2Tb.Size = new Size(557, 40);
            Pin2Tb.TabIndex = 16;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft YaHei UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(35, 71, 102);
            label4.Location = new Point(123, 221);
            label4.Name = "label4";
            label4.Size = new Size(205, 41);
            label4.TabIndex = 15;
            label4.Text = "Confirm PIN";
            label4.TextAlign = ContentAlignment.TopCenter;
            // 
            // Pin1Tb
            // 
            Pin1Tb.Font = new Font("Microsoft YaHei UI", 20.25F);
            Pin1Tb.Location = new Point(123, 178);
            Pin1Tb.Multiline = true;
            Pin1Tb.Name = "Pin1Tb";
            Pin1Tb.Size = new Size(557, 40);
            Pin1Tb.TabIndex = 14;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(35, 71, 102);
            label3.Location = new Point(123, 134);
            label3.Name = "label3";
            label3.Size = new Size(151, 41);
            label3.TabIndex = 13;
            label3.Text = "New PIN";
            label3.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(27, 58, 87);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 434);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 16);
            panel2.TabIndex = 31;
            // 
            // ChangePin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(button25);
            Controls.Add(button15);
            Controls.Add(Pin2Tb);
            Controls.Add(label4);
            Controls.Add(Pin1Tb);
            Controls.Add(label3);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ChangePin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ChangePin";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button button25;
        private Button button15;
        private TextBox Pin2Tb;
        private Label label4;
        private TextBox Pin1Tb;
        private Label label3;
        private Panel panel2;
        private Label label12;
    }
}