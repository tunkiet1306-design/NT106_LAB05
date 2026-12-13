namespace LAB05
{
    partial class DashBoard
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            btnBai01 = new Button();
            btnBai02 = new Button();
            btnBai03 = new Button();
            btnBai04 = new Button();
            btnBai05 = new Button();
            btnBai06 = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(40, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(480, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "NT106 - LAB 05";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitle.Location = new Point(40, 70);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(480, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Gửi và Nhận Mail trong C# — Chọn bài thực hành để mở";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnBai01
            // 
            btnBai01.BackColor = Color.White;
            btnBai01.Cursor = Cursors.Hand;
            btnBai01.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBai01.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 231, 255);
            btnBai01.FlatStyle = FlatStyle.Flat;
            btnBai01.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBai01.ForeColor = Color.FromArgb(30, 41, 59);
            btnBai01.Location = new Point(45, 115);
            btnBai01.Name = "btnBai01";
            btnBai01.Size = new Size(220, 62);
            btnBai01.TabIndex = 2;
            btnBai01.Text = "Bài 01\r\nGửi Mail (SMTP)";
            btnBai01.UseVisualStyleBackColor = false;
            btnBai01.Click += btnBai01_Click;
            // 
            // btnBai02
            // 
            btnBai02.BackColor = Color.White;
            btnBai02.Cursor = Cursors.Hand;
            btnBai02.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBai02.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 231, 255);
            btnBai02.FlatStyle = FlatStyle.Flat;
            btnBai02.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBai02.ForeColor = Color.FromArgb(30, 41, 59);
            btnBai02.Location = new Point(295, 115);
            btnBai02.Name = "btnBai02";
            btnBai02.Size = new Size(220, 62);
            btnBai02.TabIndex = 3;
            btnBai02.Text = "Bài 02\r\nĐọc Mail (IMAP)";
            btnBai02.UseVisualStyleBackColor = false;
            btnBai02.Click += btnBai02_Click;
            // 
            // btnBai03
            // 
            btnBai03.BackColor = Color.White;
            btnBai03.Cursor = Cursors.Hand;
            btnBai03.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBai03.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 231, 255);
            btnBai03.FlatStyle = FlatStyle.Flat;
            btnBai03.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBai03.ForeColor = Color.FromArgb(30, 41, 59);
            btnBai03.Location = new Point(45, 192);
            btnBai03.Name = "btnBai03";
            btnBai03.Size = new Size(220, 62);
            btnBai03.TabIndex = 4;
            btnBai03.Text = "Bài 03\r\nĐọc Mail (POP3)";
            btnBai03.UseVisualStyleBackColor = false;
            btnBai03.Click += btnBai03_Click;
            // 
            // btnBai04
            // 
            btnBai04.BackColor = Color.White;
            btnBai04.Cursor = Cursors.Hand;
            btnBai04.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBai04.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 231, 255);
            btnBai04.FlatStyle = FlatStyle.Flat;
            btnBai04.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBai04.ForeColor = Color.FromArgb(30, 41, 59);
            btnBai04.Location = new Point(295, 192);
            btnBai04.Name = "btnBai04";
            btnBai04.Size = new Size(220, 62);
            btnBai04.TabIndex = 5;
            btnBai04.Text = "Bài 04\r\nQuản lý phòng vé";
            btnBai04.UseVisualStyleBackColor = false;
            btnBai04.Click += btnBai04_Click;
            // 
            // btnBai05
            // 
            btnBai05.BackColor = Color.White;
            btnBai05.Cursor = Cursors.Hand;
            btnBai05.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBai05.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 231, 255);
            btnBai05.FlatStyle = FlatStyle.Flat;
            btnBai05.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBai05.ForeColor = Color.FromArgb(30, 41, 59);
            btnBai05.Location = new Point(45, 269);
            btnBai05.Name = "btnBai05";
            btnBai05.Size = new Size(220, 62);
            btnBai05.TabIndex = 6;
            btnBai05.Text = "Bài 05\r\nHôm nay ăn gì?";
            btnBai05.UseVisualStyleBackColor = false;
            btnBai05.Click += btnBai05_Click;
            // 
            // btnBai06
            // 
            btnBai06.BackColor = Color.White;
            btnBai06.Cursor = Cursors.Hand;
            btnBai06.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBai06.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 231, 255);
            btnBai06.FlatStyle = FlatStyle.Flat;
            btnBai06.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnBai06.ForeColor = Color.FromArgb(30, 41, 59);
            btnBai06.Location = new Point(295, 269);
            btnBai06.Name = "btnBai06";
            btnBai06.Size = new Size(220, 62);
            btnBai06.TabIndex = 7;
            btnBai06.Text = "Bài 06\r\nEmail Client";
            btnBai06.UseVisualStyleBackColor = false;
            btnBai06.Click += btnBai06_Click;
            // 
            // DashBoard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(560, 368);
            Controls.Add(btnBai06);
            Controls.Add(btnBai05);
            Controls.Add(btnBai04);
            Controls.Add(btnBai03);
            Controls.Add(btnBai02);
            Controls.Add(btnBai01);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "DashBoard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LAB05 - Dashboard";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Button btnBai01 = null!;
        private Button btnBai02 = null!;
        private Button btnBai03 = null!;
        private Button btnBai04 = null!;
        private Button btnBai05 = null!;
        private Button btnBai06 = null!;
    }
}
