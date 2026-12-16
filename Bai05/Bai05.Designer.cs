namespace LAB05.Bai05
{
    partial class Bai05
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
            grpImap = new GroupBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblImapHost = new Label();
            txtImapHost = new TextBox();
            lblImapPort = new Label();
            numImapPort = new NumericUpDown();
            btnSync = new Button();
            grpList = new GroupBox();
            lvFoods = new ListView();
            colName = new ColumnHeader();
            colContributor = new ColumnHeader();
            colImageSource = new ColumnHeader();
            btnRandom = new Button();
            grpResult = new GroupBox();
            picFood = new PictureBox();
            lblFoodNameTitle = new Label();
            lblFoodNameValue = new Label();
            lblContributorTitle = new Label();
            lblContributorValue = new Label();
            lblStatus = new Label();

            grpImap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numImapPort).BeginInit();
            grpList.SuspendLayout();
            grpResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFood).BeginInit();
            SuspendLayout();

            // 
            // grpImap
            // 
            grpImap.Controls.Add(btnSync);
            grpImap.Controls.Add(numImapPort);
            grpImap.Controls.Add(lblImapPort);
            grpImap.Controls.Add(txtImapHost);
            grpImap.Controls.Add(lblImapHost);
            grpImap.Controls.Add(txtPassword);
            grpImap.Controls.Add(lblPassword);
            grpImap.Controls.Add(txtEmail);
            grpImap.Controls.Add(lblEmail);
            grpImap.ForeColor = Color.Black;
            grpImap.Location = new Point(16, 12);
            grpImap.Name = "grpImap";
            grpImap.Size = new Size(852, 92);
            grpImap.TabIndex = 0;
            grpImap.TabStop = false;
            grpImap.Text = "Kết nối Email";

            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(14, 28);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 15);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email:";

            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(82, 25);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(250, 23);
            txtEmail.TabIndex = 1;

            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(14, 59);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(60, 15);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Mật khẩu:";

            // 
            // txtPassword
            // 
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Location = new Point(82, 56);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(250, 23);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;

            // 
            // lblImapHost
            // 
            lblImapHost.AutoSize = true;
            lblImapHost.Location = new Point(358, 28);
            lblImapHost.Name = "lblImapHost";
            lblImapHost.Size = new Size(39, 15);
            lblImapHost.TabIndex = 4;
            lblImapHost.Text = "IMAP:";

            // 
            // txtImapHost
            // 
            txtImapHost.BorderStyle = BorderStyle.FixedSingle;
            txtImapHost.Location = new Point(406, 25);
            txtImapHost.Name = "txtImapHost";
            txtImapHost.Size = new Size(180, 23);
            txtImapHost.TabIndex = 5;
            txtImapHost.Text = "imap.gmail.com";

            // 
            // lblImapPort
            // 
            lblImapPort.AutoSize = true;
            lblImapPort.Location = new Point(358, 59);
            lblImapPort.Name = "lblImapPort";
            lblImapPort.Size = new Size(32, 15);
            lblImapPort.TabIndex = 6;
            lblImapPort.Text = "Port:";

            // 
            // numImapPort
            // 
            numImapPort.BorderStyle = BorderStyle.FixedSingle;
            numImapPort.Location = new Point(406, 56);
            numImapPort.Maximum = new decimal([65535, 0, 0, 0]);
            numImapPort.Minimum = new decimal([1, 0, 0, 0]);
            numImapPort.Name = "numImapPort";
            numImapPort.Size = new Size(90, 23);
            numImapPort.TabIndex = 7;
            numImapPort.Value = new decimal([993, 0, 0, 0]);

            // 
            // btnSync
            // 
            btnSync.BackColor = Color.WhiteSmoke;
            btnSync.FlatStyle = FlatStyle.Flat;
            btnSync.Location = new Point(620, 25);
            btnSync.Name = "btnSync";
            btnSync.Size = new Size(214, 54);
            btnSync.TabIndex = 8;
            btnSync.Text = "Tải đóng góp";
            btnSync.UseVisualStyleBackColor = false;
            btnSync.Click += btnSync_Click;

            // 
            // grpList
            // 
            grpList.Controls.Add(lvFoods);
            grpList.ForeColor = Color.Black;
            grpList.Location = new Point(16, 114);
            grpList.Name = "grpList";
            grpList.Size = new Size(440, 380);
            grpList.TabIndex = 1;
            grpList.TabStop = false;
            grpList.Text = "Danh sách món ăn";

            // 
            // lvFoods
            // 
            lvFoods.BorderStyle = BorderStyle.FixedSingle;
            lvFoods.Columns.AddRange([colName, colContributor, colImageSource]);
            lvFoods.Dock = DockStyle.Fill;
            lvFoods.FullRowSelect = true;
            lvFoods.GridLines = true;
            lvFoods.Location = new Point(3, 19);
            lvFoods.Name = "lvFoods";
            lvFoods.Size = new Size(434, 358);
            lvFoods.TabIndex = 0;
            lvFoods.UseCompatibleStateImageBehavior = false;
            lvFoods.View = View.Details;

            // 
            // colName
            // 
            colName.Text = "Tên món";
            colName.Width = 140;

            // 
            // colContributor
            // 
            colContributor.Text = "Người đóng góp";
            colContributor.Width = 130;

            // 
            // colImageSource
            // 
            colImageSource.Text = "Hình ảnh";
            colImageSource.Width = 155;

            // 
            // btnRandom
            // 
            btnRandom.BackColor = Color.FromArgb(30, 30, 30);
            btnRandom.FlatStyle = FlatStyle.Flat;
            btnRandom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRandom.ForeColor = Color.White;
            btnRandom.Location = new Point(474, 122);
            btnRandom.Name = "btnRandom";
            btnRandom.Size = new Size(394, 42);
            btnRandom.TabIndex = 2;
            btnRandom.Text = "Chọn ngẫu nhiên";
            btnRandom.UseVisualStyleBackColor = false;
            btnRandom.Click += btnRandom_Click;

            // 
            // grpResult
            // 
            grpResult.Controls.Add(lblContributorValue);
            grpResult.Controls.Add(lblContributorTitle);
            grpResult.Controls.Add(lblFoodNameValue);
            grpResult.Controls.Add(lblFoodNameTitle);
            grpResult.Controls.Add(picFood);
            grpResult.ForeColor = Color.Black;
            grpResult.Location = new Point(474, 174);
            grpResult.Name = "grpResult";
            grpResult.Size = new Size(394, 320);
            grpResult.TabIndex = 3;
            grpResult.TabStop = false;
            grpResult.Text = "Món ăn được chọn";

            // 
            // picFood
            // 
            picFood.BackColor = Color.WhiteSmoke;
            picFood.BorderStyle = BorderStyle.FixedSingle;
            picFood.Location = new Point(14, 24);
            picFood.Name = "picFood";
            picFood.Size = new Size(366, 215);
            picFood.SizeMode = PictureBoxSizeMode.Zoom;
            picFood.TabIndex = 0;
            picFood.TabStop = false;

            // 
            // lblFoodNameTitle
            // 
            lblFoodNameTitle.AutoSize = true;
            lblFoodNameTitle.Location = new Point(14, 254);
            lblFoodNameTitle.Name = "lblFoodNameTitle";
            lblFoodNameTitle.Size = new Size(58, 15);
            lblFoodNameTitle.TabIndex = 1;
            lblFoodNameTitle.Text = "Tên món:";

            // 
            // lblFoodNameValue
            // 
            lblFoodNameValue.AutoEllipsis = true;
            lblFoodNameValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFoodNameValue.Location = new Point(116, 252);
            lblFoodNameValue.Name = "lblFoodNameValue";
            lblFoodNameValue.Size = new Size(264, 20);
            lblFoodNameValue.TabIndex = 2;
            lblFoodNameValue.Text = "-";

            // 
            // lblContributorTitle
            // 
            lblContributorTitle.AutoSize = true;
            lblContributorTitle.Location = new Point(14, 284);
            lblContributorTitle.Name = "lblContributorTitle";
            lblContributorTitle.Size = new Size(96, 15);
            lblContributorTitle.TabIndex = 3;
            lblContributorTitle.Text = "Người đóng góp:";

            // 
            // lblContributorValue
            // 
            lblContributorValue.AutoEllipsis = true;
            lblContributorValue.Location = new Point(116, 284);
            lblContributorValue.Name = "lblContributorValue";
            lblContributorValue.Size = new Size(264, 20);
            lblContributorValue.TabIndex = 4;
            lblContributorValue.Text = "-";

            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Location = new Point(16, 502);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(57, 15);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Sẵn sàng";

            // 
            // Bai05
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(884, 528);
            Controls.Add(lblStatus);
            Controls.Add(grpResult);
            Controls.Add(btnRandom);
            Controls.Add(grpList);
            Controls.Add(grpImap);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Bai05";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hôm nay ăn gì?";
            Load += Bai05_Load;

            grpImap.ResumeLayout(false);
            grpImap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numImapPort).EndInit();
            grpList.ResumeLayout(false);
            grpResult.ResumeLayout(false);
            grpResult.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picFood).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpImap;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblImapHost;
        private TextBox txtImapHost;
        private Label lblImapPort;
        private NumericUpDown numImapPort;
        private Button btnSync;
        private GroupBox grpList;
        private ListView lvFoods;
        private ColumnHeader colName;
        private ColumnHeader colContributor;
        private ColumnHeader colImageSource;
        private Button btnRandom;
        private GroupBox grpResult;
        private PictureBox picFood;
        private Label lblFoodNameTitle;
        private Label lblFoodNameValue;
        private Label lblContributorTitle;
        private Label lblContributorValue;
        private Label lblStatus;
    }
}
