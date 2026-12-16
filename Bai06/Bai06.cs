using MailKit.Security;

namespace LAB05.Bai06
{
    /// <summary>
    /// Form chính của Bài 6: quản lý đăng nhập/đăng xuất, cấu hình IMAP/SMTP và hiển thị danh sách email.
    /// </summary>
    public partial class Bai06 : Form
    {
        private readonly EmailClientService _emailService = new();
        private EmailAccountSettings? _currentSettings;

        public Bai06()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            await LoginAndLoadInboxAsync();
        }

        private async void btnRefresh_Click(object? sender, EventArgs e)
        {
            if (_currentSettings == null)
            {
                return;
            }

            await LoadInboxAsync(_currentSettings);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            _currentSettings = null;
            lvEmails.Items.Clear();
            SetLoggedInState(false);
        }

        private void btnSendMail_Click(object? sender, EventArgs e)
        {
            if (_currentSettings == null)
            {
                return;
            }

            using var sendForm = new SendMailForm(_emailService, _currentSettings);
            sendForm.ShowDialog(this);
        }

        private async void lvEmails_DoubleClick(object? sender, EventArgs e)
        {
            await OpenSelectedEmailAsync();
        }

        private async Task LoginAndLoadInboxAsync()
        {
            string account = txtAccount.Text.Trim();
            string password = txtPassword.Text;
            string imapHost = txtImapHost.Text.Trim();
            string smtpHost = txtSmtpHost.Text.Trim();

            if (string.IsNullOrWhiteSpace(account) || string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(imapHost) || string.IsNullOrWhiteSpace(smtpHost))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản, mật khẩu và thông số máy chủ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var settings = new EmailAccountSettings
            {
                Email = account,
                Password = password,
                ImapHost = imapHost,
                ImapPort = (int)numImapPort.Value,
                SmtpHost = smtpHost,
                SmtpPort = (int)numSmtpPort.Value
            };

            bool success = await LoadInboxAsync(settings);
            if (success)
            {
                _currentSettings = settings;
                SetLoggedInState(true);
            }
        }

        private async Task<bool> LoadInboxAsync(EmailAccountSettings settings)
        {
            SetLoadingState(true);
            try
            {
                List<EmailSummary> emails = await _emailService.FetchInboxAsync(settings);
                lvEmails.BeginUpdate();
                lvEmails.Items.Clear();

                foreach (EmailSummary item in emails)
                {
                    var row = new ListViewItem(item.Index.ToString());
                    row.SubItems.Add(item.From);
                    row.SubItems.Add(item.Subject);
                    row.SubItems.Add(item.Date == DateTimeOffset.MinValue ? string.Empty : item.Date.LocalDateTime.ToString("g"));
                    row.Tag = item;
                    lvEmails.Items.Add(row);
                }

                lvEmails.EndUpdate();
                return true;
            }
            catch (AuthenticationException)
            {
                MessageBox.Show("Đăng nhập thất bại. Vui lòng kiểm tra lại email hoặc App Password.", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể tải hộp thư đến: {ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private async Task OpenSelectedEmailAsync()
        {
            if (_currentSettings == null || lvEmails.SelectedItems.Count == 0)
            {
                return;
            }

            if (lvEmails.SelectedItems[0].Tag is not EmailSummary summary)
            {
                return;
            }

            SetLoadingState(true);
            try
            {
                EmailDetail detail = await _emailService.GetEmailDetailAsync(_currentSettings, summary.UniqueId);
                using var readForm = new ReadMailForm(_emailService, _currentSettings, detail);
                readForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể mở nội dung email: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetLoadingState(false);
            }
        }

        private void SetLoggedInState(bool loggedIn)
        {
            txtAccount.Enabled = !loggedIn;
            txtPassword.Enabled = !loggedIn;
            grpSettings.Enabled = !loggedIn;

            btnLogin.Visible = !loggedIn;
            btnSendMail.Visible = loggedIn;
            btnRefresh.Visible = loggedIn;
            btnLogout.Visible = loggedIn;
        }

        private void SetLoadingState(bool isLoading)
        {
            Cursor = isLoading ? Cursors.WaitCursor : Cursors.Default;
            btnLogin.Enabled = !isLoading;
            btnRefresh.Enabled = !isLoading;
            btnSendMail.Enabled = !isLoading;
            btnLogout.Enabled = !isLoading;
            lvEmails.Enabled = !isLoading;
        }
    }
}
