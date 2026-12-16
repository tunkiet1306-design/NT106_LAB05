namespace LAB05.Bai03
{
    partial class Bai03
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpLogin = new System.Windows.Forms.GroupBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblLimit = new System.Windows.Forms.Label();
            this.nudLimit = new System.Windows.Forms.NumericUpDown();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.lblProtocolTitle = new System.Windows.Forms.Label();
            this.lblProtocolValue = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lvEmails = new System.Windows.Forms.ListView();
            this.colSubject = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFrom = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.grpLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLimit)).BeginInit();
            this.SuspendLayout();
            // 
            // grpLogin
            // 
            this.grpLogin.Controls.Add(this.btnLogin);
            this.grpLogin.Controls.Add(this.nudLimit);
            this.grpLogin.Controls.Add(this.lblLimit);
            this.grpLogin.Controls.Add(this.txtPassword);
            this.grpLogin.Controls.Add(this.lblPassword);
            this.grpLogin.Controls.Add(this.txtEmail);
            this.grpLogin.Controls.Add(this.lblEmail);
            this.grpLogin.Location = new System.Drawing.Point(20, 15);
            this.grpLogin.Name = "grpLogin";
            this.grpLogin.Size = new System.Drawing.Size(780, 95);
            this.grpLogin.TabIndex = 0;
            this.grpLogin.TabStop = false;
            this.grpLogin.Text = "Thông tin đăng nhập POP3 (pop.gmail.com : 995)";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(20, 32);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(44, 16);
            this.lblEmail.TabIndex = 0;
            this.lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(125, 29);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(270, 22);
            this.txtEmail.TabIndex = 1;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(20, 63);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(96, 16);
            this.lblPassword.TabIndex = 2;
            this.lblPassword.Text = "App Password:";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(125, 60);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(270, 22);
            this.txtPassword.TabIndex = 3;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // lblLimit
            // 
            this.lblLimit.AutoSize = true;
            this.lblLimit.Location = new System.Drawing.Point(425, 32);
            this.lblLimit.Name = "lblLimit";
            this.lblLimit.Size = new System.Drawing.Size(89, 16);
            this.lblLimit.TabIndex = 4;
            this.lblLimit.Text = "Số thư tải về:";
            // 
            // nudLimit
            // 
            this.nudLimit.Location = new System.Drawing.Point(520, 30);
            this.nudLimit.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.nudLimit.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            this.nudLimit.Name = "nudLimit";
            this.nudLimit.Size = new System.Drawing.Size(75, 22);
            this.nudLimit.TabIndex = 5;
            this.nudLimit.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // btnLogin
            // 
            this.btnLogin.Location = new System.Drawing.Point(625, 28);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(130, 54);
            this.btnLogin.TabIndex = 6;
            this.btnLogin.Text = "Login && Tải Mail";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lblTotalTitle
            // 
            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.Location = new System.Drawing.Point(22, 122);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(42, 15);
            this.lblTotalTitle.TabIndex = 1;
            this.lblTotalTitle.Text = "Total:";
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.AutoSize = true;
            this.lblTotalValue.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblTotalValue.Location = new System.Drawing.Point(70, 122);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(14, 16);
            this.lblTotalValue.TabIndex = 2;
            this.lblTotalValue.Text = "0";
            // 
            // lblProtocolTitle
            // 
            this.lblProtocolTitle.AutoSize = true;
            this.lblProtocolTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProtocolTitle.Location = new System.Drawing.Point(145, 122);
            this.lblProtocolTitle.Name = "lblProtocolTitle";
            this.lblProtocolTitle.Size = new System.Drawing.Size(65, 15);
            this.lblProtocolTitle.TabIndex = 3;
            this.lblProtocolTitle.Text = "Protocol:";
            // 
            // lblProtocolValue
            // 
            this.lblProtocolValue.AutoSize = true;
            this.lblProtocolValue.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblProtocolValue.Location = new System.Drawing.Point(215, 122);
            this.lblProtocolValue.Name = "lblProtocolValue";
            this.lblProtocolValue.Size = new System.Drawing.Size(75, 16);
            this.lblProtocolValue.TabIndex = 4;
            this.lblProtocolValue.Text = "POP3 (SSL)";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(320, 122);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(344, 16);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.Text = "Sẵn sàng. Nhấp đúp vào một dòng thư để xem chi tiết.";
            // 
            // lvEmails
            // 
            this.lvEmails.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colSubject,
            this.colFrom,
            this.colDate});
            this.lvEmails.FullRowSelect = true;
            this.lvEmails.GridLines = true;
            this.lvEmails.HideSelection = false;
            this.lvEmails.Location = new System.Drawing.Point(20, 148);
            this.lvEmails.Name = "lvEmails";
            this.lvEmails.Size = new System.Drawing.Size(780, 345);
            this.lvEmails.TabIndex = 6;
            this.lvEmails.UseCompatibleStateImageBehavior = false;
            this.lvEmails.View = System.Windows.Forms.View.Details;
            this.lvEmails.DoubleClick += new System.EventHandler(this.lvEmails_DoubleClick);
            // 
            // colSubject
            // 
            this.colSubject.Text = "Email (Subject)";
            this.colSubject.Width = 365;
            // 
            // colFrom
            // 
            this.colFrom.Text = "From";
            this.colFrom.Width = 235;
            // 
            // colDate
            // 
            this.colDate.Text = "Thời gian";
            this.colDate.Width = 155;
            // 
            // Bai03
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 510);
            this.Controls.Add(this.lvEmails);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblProtocolValue);
            this.Controls.Add(this.lblProtocolTitle);
            this.Controls.Add(this.lblTotalValue);
            this.Controls.Add(this.lblTotalTitle);
            this.Controls.Add(this.grpLogin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Bai03";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bài 3 - Đọc Email (POP3)";
            this.grpLogin.ResumeLayout(false);
            this.grpLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLimit)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox grpLogin;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblLimit;
        private System.Windows.Forms.NumericUpDown nudLimit;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Label lblProtocolTitle;
        private System.Windows.Forms.Label lblProtocolValue;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ListView lvEmails;
        private System.Windows.Forms.ColumnHeader colSubject;
        private System.Windows.Forms.ColumnHeader colFrom;
        private System.Windows.Forms.ColumnHeader colDate;
    }
}