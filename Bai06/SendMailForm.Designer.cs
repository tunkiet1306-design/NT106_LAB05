namespace LAB05.Bai06
{
    partial class SendMailForm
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
            lblFrom = new Label();
            txtFrom = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblTo = new Label();
            txtTo = new TextBox();
            lblSubject = new Label();
            txtSubject = new TextBox();
            lblBody = new Label();
            chkHtml = new CheckBox();
            txtBody = new TextBox();
            lblAttachment = new Label();
            txtAttachment = new TextBox();
            btnBrowse = new Button();
            btnSend = new Button();
            openFileDialog = new OpenFileDialog();

            SuspendLayout();

            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(14, 16);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(35, 15);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "From";

            // 
            // txtFrom
            // 
            txtFrom.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFrom.Location = new Point(92, 13);
            txtFrom.Name = "txtFrom";
            txtFrom.ReadOnly = true;
            txtFrom.Size = new Size(440, 23);
            txtFrom.TabIndex = 1;

            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(14, 46);
            lblName.Name = "lblName";
            lblName.Size = new Size(39, 15);
            lblName.TabIndex = 2;
            lblName.Text = "Name";

            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtName.Location = new Point(92, 43);
            txtName.Name = "txtName";
            txtName.Size = new Size(440, 23);
            txtName.TabIndex = 3;

            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(14, 76);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(20, 15);
            lblTo.TabIndex = 4;
            lblTo.Text = "To";

            // 
            // txtTo
            // 
            txtTo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTo.Location = new Point(92, 73);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(440, 23);
            txtTo.TabIndex = 5;

            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(14, 106);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(46, 15);
            lblSubject.TabIndex = 6;
            lblSubject.Text = "Subject";

            // 
            // txtSubject
            // 
            txtSubject.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSubject.Location = new Point(92, 103);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(440, 23);
            txtSubject.TabIndex = 7;

            // 
            // lblBody
            // 
            lblBody.AutoSize = true;
            lblBody.Location = new Point(14, 136);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(34, 15);
            lblBody.TabIndex = 8;
            lblBody.Text = "Body";

            // 
            // chkHtml
            // 
            chkHtml.AutoSize = true;
            chkHtml.Location = new Point(92, 135);
            chkHtml.Name = "chkHtml";
            chkHtml.Size = new Size(59, 19);
            chkHtml.TabIndex = 9;
            chkHtml.Text = "HTML";
            chkHtml.UseVisualStyleBackColor = true;

            // 
            // txtBody
            // 
            txtBody.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtBody.Location = new Point(92, 160);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.Size = new Size(440, 250);
            txtBody.TabIndex = 10;

            // 
            // lblAttachment
            // 
            lblAttachment.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblAttachment.AutoSize = true;
            lblAttachment.Location = new Point(14, 424);
            lblAttachment.Name = "lblAttachment";
            lblAttachment.Size = new Size(69, 15);
            lblAttachment.TabIndex = 11;
            lblAttachment.Text = "Attachment";

            // 
            // txtAttachment
            // 
            txtAttachment.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtAttachment.Location = new Point(92, 421);
            txtAttachment.Name = "txtAttachment";
            txtAttachment.ReadOnly = true;
            txtAttachment.Size = new Size(350, 23);
            txtAttachment.TabIndex = 12;

            // 
            // btnBrowse
            // 
            btnBrowse.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBrowse.Location = new Point(450, 420);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(82, 25);
            btnBrowse.TabIndex = 13;
            btnBrowse.Text = "Browse...";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;

            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSend.Location = new Point(450, 456);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(82, 28);
            btnSend.TabIndex = 14;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;

            // 
            // openFileDialog
            // 
            openFileDialog.Multiselect = true;

            // 
            // SendMailForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(548, 496);
            Controls.Add(btnSend);
            Controls.Add(btnBrowse);
            Controls.Add(txtAttachment);
            Controls.Add(lblAttachment);
            Controls.Add(txtBody);
            Controls.Add(chkHtml);
            Controls.Add(lblBody);
            Controls.Add(txtSubject);
            Controls.Add(lblSubject);
            Controls.Add(txtTo);
            Controls.Add(lblTo);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(txtFrom);
            Controls.Add(lblFrom);
            MinimumSize = new Size(480, 420);
            Name = "SendMailForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Send Mail";

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFrom;
        private TextBox txtFrom;
        private Label lblName;
        private TextBox txtName;
        private Label lblTo;
        private TextBox txtTo;
        private Label lblSubject;
        private TextBox txtSubject;
        private Label lblBody;
        private CheckBox chkHtml;
        private TextBox txtBody;
        private Label lblAttachment;
        private TextBox txtAttachment;
        private Button btnBrowse;
        private Button btnSend;
        private OpenFileDialog openFileDialog;
    }
}
