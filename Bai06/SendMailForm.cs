namespace LAB05.Bai06
{
    /// <summary>
    /// Cửa sổ soạn và gửi email mới (hỗ trợ HTML/Plain Text và đính kèm tệp tin).
    /// </summary>
    public partial class SendMailForm : Form
    {
        private readonly EmailClientService _emailService;
        private readonly EmailAccountSettings _settings;
        private readonly List<string> _attachmentPaths = [];

        public SendMailForm(
            EmailClientService emailService,
            EmailAccountSettings settings,
            string? initialTo = null,
            string? initialSubject = null)
        {
            InitializeComponent();
            _emailService = emailService;
            _settings = settings;

            txtFrom.Text = settings.Email;
            if (!string.IsNullOrWhiteSpace(initialTo))
            {
                txtTo.Text = initialTo;
            }
            if (!string.IsNullOrWhiteSpace(initialSubject))
            {
                txtSubject.Text = initialSubject;
            }
        }

        private void btnBrowse_Click(object? sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            _attachmentPaths.Clear();
            _attachmentPaths.AddRange(openFileDialog.FileNames);
            txtAttachment.Text = string.Join("; ", _attachmentPaths);
        }

        private async void btnSend_Click(object? sender, EventArgs e)
        {
            await SendAsync();
        }

        private async Task SendAsync()
        {
            string to = txtTo.Text.Trim();
            if (string.IsNullOrWhiteSpace(to))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ người nhận.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSend.Enabled = false;
            btnBrowse.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                await _emailService.SendEmailAsync(
                    _settings,
                    txtName.Text.Trim(),
                    to,
                    txtSubject.Text,
                    txtBody.Text,
                    chkHtml.Checked,
                    _attachmentPaths);

                MessageBox.Show("Gửi email thành công.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gửi email thất bại: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnSend.Enabled = true;
                btnBrowse.Enabled = true;
            }
        }
    }
}
