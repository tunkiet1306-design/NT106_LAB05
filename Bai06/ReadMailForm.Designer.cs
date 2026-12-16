namespace LAB05.Bai06
{
    partial class ReadMailForm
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
            pnlHeader = new Panel();
            lblFromTitle = new Label();
            lblFromValue = new Label();
            lblToTitle = new Label();
            lblToValue = new Label();
            lblSubject = new Label();
            lblAttachment = new Label();
            btnReply = new Button();
            webBody = new WebBrowser();

            pnlHeader.SuspendLayout();
            SuspendLayout();

            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.WhiteSmoke;
            pnlHeader.Controls.Add(btnReply);
            pnlHeader.Controls.Add(lblAttachment);
            pnlHeader.Controls.Add(lblSubject);
            pnlHeader.Controls.Add(lblToValue);
            pnlHeader.Controls.Add(lblToTitle);
            pnlHeader.Controls.Add(lblFromValue);
            pnlHeader.Controls.Add(lblFromTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(784, 112);
            pnlHeader.TabIndex = 0;

            // 
            // lblFromTitle
            // 
            lblFromTitle.AutoSize = true;
            lblFromTitle.Location = new Point(14, 12);
            lblFromTitle.Name = "lblFromTitle";
            lblFromTitle.Size = new Size(38, 15);
            lblFromTitle.TabIndex = 0;
            lblFromTitle.Text = "From:";

            // 
            // lblFromValue
            // 
            lblFromValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblFromValue.AutoEllipsis = true;
            lblFromValue.Location = new Point(58, 12);
            lblFromValue.Name = "lblFromValue";
            lblFromValue.Size = new Size(610, 18);
            lblFromValue.TabIndex = 1;

            // 
            // lblToTitle
            // 
            lblToTitle.AutoSize = true;
            lblToTitle.Location = new Point(14, 34);
            lblToTitle.Name = "lblToTitle";
            lblToTitle.Size = new Size(23, 15);
            lblToTitle.TabIndex = 2;
            lblToTitle.Text = "To:";

            // 
            // lblToValue
            // 
            lblToValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblToValue.AutoEllipsis = true;
            lblToValue.Location = new Point(58, 34);
            lblToValue.Name = "lblToValue";
            lblToValue.Size = new Size(610, 18);
            lblToValue.TabIndex = 3;

            // 
            // lblSubject
            // 
            lblSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSubject.AutoEllipsis = true;
            lblSubject.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSubject.Location = new Point(14, 58);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(654, 24);
            lblSubject.TabIndex = 4;

            // 
            // lblAttachment
            // 
            lblAttachment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblAttachment.AutoEllipsis = true;
            lblAttachment.ForeColor = Color.DimGray;
            lblAttachment.Location = new Point(14, 86);
            lblAttachment.Name = "lblAttachment";
            lblAttachment.Size = new Size(754, 18);
            lblAttachment.TabIndex = 5;

            // 
            // btnReply
            // 
            btnReply.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReply.Location = new Point(682, 12);
            btnReply.Name = "btnReply";
            btnReply.Size = new Size(86, 28);
            btnReply.TabIndex = 6;
            btnReply.Text = "Reply";
            btnReply.UseVisualStyleBackColor = true;
            btnReply.Click += btnReply_Click;

            // 
            // webBody
            // 
            webBody.AllowWebBrowserDrop = false;
            webBody.Dock = DockStyle.Fill;
            webBody.Location = new Point(0, 112);
            webBody.MinimumSize = new Size(20, 20);
            webBody.Name = "webBody";
            webBody.ScriptErrorsSuppressed = true;
            webBody.Size = new Size(784, 449);
            webBody.TabIndex = 1;

            // 
            // ReadMailForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 561);
            Controls.Add(webBody);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(640, 480);
            Name = "ReadMailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đọc Email";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblFromTitle;
        private Label lblFromValue;
        private Label lblToTitle;
        private Label lblToValue;
        private Label lblSubject;
        private Label lblAttachment;
        private Button btnReply;
        private WebBrowser webBody;
    }
}
