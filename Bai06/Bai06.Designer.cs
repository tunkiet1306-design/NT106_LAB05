namespace LAB05.Bai06
{
    partial class Bai06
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
            grpLogin = new GroupBox();
            lblAccount = new Label();
            txtAccount = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnSendMail = new Button();
            btnRefresh = new Button();
            btnLogout = new Button();
            grpSettings = new GroupBox();
            lblImap = new Label();
            txtImapHost = new TextBox();
            lblImapPort = new Label();
            numImapPort = new NumericUpDown();
            lblSmtp = new Label();
            txtSmtpHost = new TextBox();
            lblSmtpPort = new Label();
            numSmtpPort = new NumericUpDown();
            lvEmails = new ListView();
            colIndex = new ColumnHeader();
            colFrom = new ColumnHeader();
            colSubject = new ColumnHeader();
            colDatetime = new ColumnHeader();

            grpLogin.SuspendLayout();
            grpSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numImapPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSmtpPort).BeginInit();
            SuspendLayout();

            // 
            // grpLogin
            // 
            grpLogin.Controls.Add(btnLogout);
            grpLogin.Controls.Add(btnRefresh);
            grpLogin.Controls.Add(btnSendMail);
            grpLogin.Controls.Add(btnLogin);
            grpLogin.Controls.Add(txtPassword);
            grpLogin.Controls.Add(lblPassword);
            grpLogin.Controls.Add(txtAccount);
            grpLogin.Controls.Add(lblAccount);
            grpLogin.Location = new Point(12, 10);
            grpLogin.Name = "grpLogin";
            grpLogin.Size = new Size(340, 128);
            grpLogin.TabIndex = 0;
            grpLogin.TabStop = false;
            grpLogin.Text = "Đăng nhập";

            // 
            // lblAccount
            // 
            lblAccount.AutoSize = true;
            lblAccount.Location = new Point(12, 26);
            lblAccount.Name = "lblAccount";
            lblAccount.Size = new Size(57, 15);
            lblAccount.TabIndex = 0;
            lblAccount.Text = "Tài khoản";

            // 
            // txtAccount
            // 
            txtAccount.Location = new Point(84, 23);
            txtAccount.Name = "txtAccount";
            txtAccount.Size = new Size(240, 23);
            txtAccount.TabIndex = 1;

            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(12, 57);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(57, 15);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Mật khẩu";

            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(84, 54);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(240, 23);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;

            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(140, 88);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(105, 28);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;

            // 
            // btnSendMail
            // 
            btnSendMail.Location = new Point(14, 88);
            btnSendMail.Name = "btnSendMail";
            btnSendMail.Size = new Size(92, 28);
            btnSendMail.TabIndex = 5;
            btnSendMail.Text = "Gửi mail";
            btnSendMail.UseVisualStyleBackColor = true;
            btnSendMail.Visible = false;
            btnSendMail.Click += btnSendMail_Click;

            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(124, 88);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(92, 28);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Visible = false;
            btnRefresh.Click += btnRefresh_Click;

            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(232, 88);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(92, 28);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Visible = false;
            btnLogout.Click += btnLogout_Click;

            // 
            // grpSettings
            // 
            grpSettings.Controls.Add(numSmtpPort);
            grpSettings.Controls.Add(lblSmtpPort);
            grpSettings.Controls.Add(txtSmtpHost);
            grpSettings.Controls.Add(lblSmtp);
            grpSettings.Controls.Add(numImapPort);
            grpSettings.Controls.Add(lblImapPort);
            grpSettings.Controls.Add(txtImapHost);
            grpSettings.Controls.Add(lblImap);
            grpSettings.Location = new Point(362, 10);
            grpSettings.Name = "grpSettings";
            grpSettings.Size = new Size(496, 128);
            grpSettings.TabIndex = 1;
            grpSettings.TabStop = false;
            grpSettings.Text = "Cài đặt";

            // 
            // lblImap
            // 
            lblImap.AutoSize = true;
            lblImap.Location = new Point(14, 26);
            lblImap.Name = "lblImap";
            lblImap.Size = new Size(36, 15);
            lblImap.TabIndex = 0;
            lblImap.Text = "IMAP";

            // 
            // txtImapHost
            // 
            txtImapHost.Location = new Point(62, 23);
            txtImapHost.Name = "txtImapHost";
            txtImapHost.Size = new Size(170, 23);
            txtImapHost.TabIndex = 1;
            txtImapHost.Text = "imap.gmail.com";

            // 
            // lblImapPort
            // 
            lblImapPort.AutoSize = true;
            lblImapPort.Location = new Point(14, 57);
            lblImapPort.Name = "lblImapPort";
            lblImapPort.Size = new Size(29, 15);
            lblImapPort.TabIndex = 2;
            lblImapPort.Text = "Port";

            // 
            // numImapPort
            // 
            numImapPort.Location = new Point(62, 55);
            numImapPort.Maximum = new decimal([65535, 0, 0, 0]);
            numImapPort.Minimum = new decimal([1, 0, 0, 0]);
            numImapPort.Name = "numImapPort";
            numImapPort.Size = new Size(170, 23);
            numImapPort.TabIndex = 3;
            numImapPort.Value = new decimal([993, 0, 0, 0]);

            // 
            // lblSmtp
            // 
            lblSmtp.AutoSize = true;
            lblSmtp.Location = new Point(252, 26);
            lblSmtp.Name = "lblSmtp";
            lblSmtp.Size = new Size(38, 15);
            lblSmtp.TabIndex = 4;
            lblSmtp.Text = "SMTP";

            // 
            // txtSmtpHost
            // 
            txtSmtpHost.Location = new Point(304, 23);
            txtSmtpHost.Name = "txtSmtpHost";
            txtSmtpHost.Size = new Size(176, 23);
            txtSmtpHost.TabIndex = 5;
            txtSmtpHost.Text = "smtp.gmail.com";

            // 
            // lblSmtpPort
            // 
            lblSmtpPort.AutoSize = true;
            lblSmtpPort.Location = new Point(252, 57);
            lblSmtpPort.Name = "lblSmtpPort";
            lblSmtpPort.Size = new Size(29, 15);
            lblSmtpPort.TabIndex = 6;
            lblSmtpPort.Text = "Port";

            // 
            // numSmtpPort
            // 
            numSmtpPort.Location = new Point(304, 55);
            numSmtpPort.Maximum = new decimal([65535, 0, 0, 0]);
            numSmtpPort.Minimum = new decimal([1, 0, 0, 0]);
            numSmtpPort.Name = "numSmtpPort";
            numSmtpPort.Size = new Size(176, 23);
            numSmtpPort.TabIndex = 7;
            numSmtpPort.Value = new decimal([465, 0, 0, 0]);

            // 
            // lvEmails
            // 
            lvEmails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvEmails.Columns.AddRange([colIndex, colFrom, colSubject, colDatetime]);
            lvEmails.FullRowSelect = true;
            lvEmails.GridLines = true;
            lvEmails.Location = new Point(12, 146);
            lvEmails.Name = "lvEmails";
            lvEmails.Size = new Size(846, 360);
            lvEmails.TabIndex = 2;
            lvEmails.UseCompatibleStateImageBehavior = false;
            lvEmails.View = View.Details;
            lvEmails.DoubleClick += lvEmails_DoubleClick;

            // 
            // colIndex
            // 
            colIndex.Text = "#";
            colIndex.Width = 48;

            // 
            // colFrom
            // 
            colFrom.Text = "From";
            colFrom.Width = 230;

            // 
            // colSubject
            // 
            colSubject.Text = "Subject";
            colSubject.Width = 370;

            // 
            // colDatetime
            // 
            colDatetime.Text = "Datetime";
            colDatetime.Width = 175;

            // 
            // Bai06
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(870, 518);
            Controls.Add(lvEmails);
            Controls.Add(grpSettings);
            Controls.Add(grpLogin);
            MinimumSize = new Size(886, 557);
            Name = "Bai06";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Email Client";

            grpLogin.ResumeLayout(false);
            grpLogin.PerformLayout();
            grpSettings.ResumeLayout(false);
            grpSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numImapPort).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSmtpPort).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpLogin;
        private Label lblAccount;
        private TextBox txtAccount;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnSendMail;
        private Button btnRefresh;
        private Button btnLogout;
        private GroupBox grpSettings;
        private Label lblImap;
        private TextBox txtImapHost;
        private Label lblImapPort;
        private NumericUpDown numImapPort;
        private Label lblSmtp;
        private TextBox txtSmtpHost;
        private Label lblSmtpPort;
        private NumericUpDown numSmtpPort;
        private ListView lvEmails;
        private ColumnHeader colIndex;
        private ColumnHeader colFrom;
        private ColumnHeader colSubject;
        private ColumnHeader colDatetime;
    }
}
