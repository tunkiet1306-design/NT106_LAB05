namespace LAB05.Bai06
{
    /// <summary>
    /// Cửa sổ đọc chi tiết nội dung email (hỗ trợ HTML/Plain Text) và cho phép Reply trực tiếp.
    /// </summary>
    public partial class ReadMailForm : Form
    {
        private readonly EmailClientService _emailService;
        private readonly EmailAccountSettings _settings;
        private readonly EmailDetail _detail;

        public ReadMailForm(EmailClientService emailService, EmailAccountSettings settings, EmailDetail detail)
        {
            InitializeComponent();
            _emailService = emailService;
            _settings = settings;
            _detail = detail;

            Text = detail.Subject;
            lblFromValue.Text = detail.From;
            lblToValue.Text = detail.To;
            lblSubject.Text = detail.Subject;
            lblAttachment.Text = detail.AttachmentNames.Count > 0
                ? $"Tệp đính kèm: {string.Join(", ", detail.AttachmentNames)}"
                : string.Empty;

            webBody.DocumentText = EmailClientService.BuildReadHtmlDocument(detail);
        }

        private void btnReply_Click(object? sender, EventArgs e)
        {
            string replyTo = string.IsNullOrWhiteSpace(_detail.FromAddress) ? _detail.From : _detail.FromAddress;
            string replySubject = EmailClientService.BuildReplySubject(_detail.Subject);

            using var sendForm = new SendMailForm(_emailService, _settings, replyTo, replySubject);
            sendForm.ShowDialog(this);
        }
    }
}
