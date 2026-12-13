using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Security;
using MimeKit;

namespace LAB05.Bai02
{
    public partial class Bai02 : Form
    {
        private const string ImapHost = "imap.gmail.com";
        private const int ImapPort = 993;

        private string _activeEmail = string.Empty;
        private string _activePassword = string.Empty;

        public Bai02()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string rawPassword = txtPassword.Text.Trim();
            int limit = (int)nudLimit.Value;

            if (!ValidateInputs(email, rawPassword))
            {
                return;
            }

            string cleanPassword = rawPassword.Replace(" ", "");
            SetUiLoadingState(true, "Đang kết nối tới IMAP server...");

            try
            {
                await LoadInboxAsync(email, cleanPassword, limit);

                _activeEmail = email;
                _activePassword = cleanPassword;
                SetUiLoadingState(false, "Tải danh sách thư thành công! (Nhấp đúp để đọc thư)", Color.ForestGreen);
            }
            catch (AuthenticationException)
            {
                SetUiLoadingState(false, "Xác thực thất bại.", Color.Crimson);
                MessageBox.Show(
                    "Đăng nhập IMAP thất bại. Vui lòng kiểm tra lại Gmail, App Password và đảm bảo đã bật IMAP trong cài đặt Gmail.",
                    "Lỗi xác thực",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                SetUiLoadingState(false, "Lỗi kết nối IMAP.", Color.Crimson);
                MessageBox.Show(
                    "Không thể tải email qua IMAP:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email và App Password.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!MailboxAddress.TryParse(email, out _))
            {
                MessageBox.Show("Định dạng địa chỉ Email không hợp lệ.", "Email không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private async Task LoadInboxAsync(string email, string appPassword, int limit)
        {
            using (var client = new ImapClient())
            {
                await client.ConnectAsync(ImapHost, ImapPort, SecureSocketOptions.SslOnConnect);
                await client.AuthenticateAsync(email, appPassword);

                var inbox = client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadOnly);

                int totalMessages = inbox.Count;
                int recentMessages = inbox.Recent;

                lblTotalValue.Text = totalMessages.ToString();
                lblRecentValue.Text = recentMessages.ToString();

                lvEmails.BeginUpdate();
                lvEmails.Items.Clear();

                if (totalMessages > 0)
                {
                    int startIndex = Math.Max(0, totalMessages - limit);
                    int endIndex = totalMessages - 1;

                    var summaries = await inbox.FetchAsync(
                        startIndex,
                        endIndex,
                        MessageSummaryItems.Envelope | MessageSummaryItems.UniqueId);

                    foreach (var summary in summaries.OrderByDescending(s => s.Index))
                    {
                        string subject = string.IsNullOrWhiteSpace(summary.Envelope?.Subject)
                            ? "(Không có tiêu đề)"
                            : summary.Envelope.Subject;

                        string from = summary.Envelope?.From?.ToString() ?? "(Không rõ người gửi)";
                        string date = summary.Envelope?.Date?.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss") ?? string.Empty;

                        var item = new ListViewItem(subject);
                        item.SubItems.Add(from);
                        item.SubItems.Add(date);
                        item.Tag = summary.UniqueId;

                        lvEmails.Items.Add(item);
                    }
                }

                lvEmails.EndUpdate();
                await client.DisconnectAsync(true);
            }
        }

        private async void lvEmails_DoubleClick(object sender, EventArgs e)
        {
            if (lvEmails.SelectedItems.Count == 0 || string.IsNullOrEmpty(_activeEmail))
            {
                return;
            }

            if (!(lvEmails.SelectedItems[0].Tag is UniqueId uid))
            {
                return;
            }

            SetUiLoadingState(true, "Đang tải nội dung thư...");

            try
            {
                MimeMessage message;
                using (var client = new ImapClient())
                {
                    await client.ConnectAsync(ImapHost, ImapPort, SecureSocketOptions.SslOnConnect);
                    await client.AuthenticateAsync(_activeEmail, _activePassword);

                    var inbox = client.Inbox;
                    await inbox.OpenAsync(FolderAccess.ReadOnly);
                    message = await inbox.GetMessageAsync(uid);

                    await client.DisconnectAsync(true);
                }

                SetUiLoadingState(false, "Sẵn sàng.", Color.DimGray);
                ShowEmailDetailDialog(message);
            }
            catch (Exception ex)
            {
                SetUiLoadingState(false, "Lỗi đọc chi tiết thư.", Color.Crimson);
                MessageBox.Show("Không thể mở nội dung email:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowEmailDetailDialog(MimeMessage message)
        {
            string bodyContent = !string.IsNullOrWhiteSpace(message.TextBody)
                ? message.TextBody
                : (message.HtmlBody ?? "(Email không có nội dung hiển thị)");

            using (var dialog = new Form())
            {
                dialog.Text = message.Subject ?? "(Không có tiêu đề)";
                dialog.Size = new Size(650, 460);
                dialog.StartPosition = FormStartPosition.CenterParent;

                var lblHeader = new Label
                {
                    Dock = DockStyle.Top,
                    Height = 65,
                    Padding = new Padding(10),
                    Text = $"From: {message.From}\nDate: {message.Date.LocalDateTime:dd/MM/yyyy HH:mm:ss}\nSubject: {message.Subject}"
                };

                var rtbContent = new RichTextBox
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    BackColor = Color.White,
                    Text = bodyContent
                };

                dialog.Controls.Add(rtbContent);
                dialog.Controls.Add(lblHeader);
                dialog.ShowDialog(this);
            }
        }

        private void SetUiLoadingState(bool isLoading, string statusText, Color? statusColor = null)
        {
            btnLogin.Enabled = !isLoading;
            btnLogin.Text = isLoading ? "Đang tải..." : "Login && Tải Mail";
            lblStatus.Text = statusText;
            lblStatus.ForeColor = statusColor ?? Color.DimGray;
        }
    }
}