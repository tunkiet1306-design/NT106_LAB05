using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using MailKit.Net.Pop3;
using MailKit.Security;
using MimeKit;
using MimeKit.Utils;

namespace LAB05.Bai03
{
    public partial class Bai03 : Form
    {
        private const string Pop3Host = "pop.gmail.com";
        private const int Pop3Port = 995;

        private string _activePopUsername = string.Empty;
        private string _activePassword = string.Empty;

        public Bai03()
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
            string popUsername = BuildRecentGmailUsername(email);

            SetUiLoadingState(true, "Đang tải các thư mới nhất qua POP3...");

            try
            {
                await LoadLatestPop3EmailsAsync(popUsername, cleanPassword, limit);

                _activePopUsername = popUsername;
                _activePassword = cleanPassword;
                SetUiLoadingState(false, "Đã tải thư mới nhất! (Nhấp đúp vào thư để xem chi tiết)", Color.ForestGreen);
            }
            catch (AuthenticationException)
            {
                SetUiLoadingState(false, "Xác thực thất bại.", Color.Crimson);
                MessageBox.Show(
                    "Đăng nhập POP3 thất bại. Vui lòng kiểm tra lại Gmail, App Password và bật POP trong cài đặt Gmail.",
                    "Lỗi xác thực",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                SetUiLoadingState(false, "Lỗi kết nối POP3.", Color.Crimson);
                MessageBox.Show("Không thể tải email qua POP3:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email và App Password.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string addressToCheck = email.StartsWith("recent:", StringComparison.OrdinalIgnoreCase)
                ? email.Substring(7)
                : email;

            if (!MailboxAddress.TryParse(addressToCheck, out _))
            {
                MessageBox.Show("Định dạng địa chỉ Email không hợp lệ.", "Email không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private string BuildRecentGmailUsername(string email)
        {
            // Gmail POP3 cần tiền tố "recent:" để trả về các thư mới nhất thay vì lô thư cũ từ nhiều năm trước
            if (email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase) &&
                !email.StartsWith("recent:", StringComparison.OrdinalIgnoreCase))
            {
                return "recent:" + email;
            }
            return email;
        }

        private async Task LoadLatestPop3EmailsAsync(string popUsername, string appPassword, int limit)
        {
            using (var client = new Pop3Client())
            {
                await client.ConnectAsync(Pop3Host, Pop3Port, SecureSocketOptions.SslOnConnect);
                await client.AuthenticateAsync(popUsername, appPassword);

                int totalMessages = client.Count;
                lblTotalValue.Text = totalMessages.ToString();

                var fetchedItems = new List<(int Index, DateTimeOffset Date, string Subject, string From, string FormattedDate)>();

                if (totalMessages > 0)
                {
                    // Duyệt ngược từ thư cuối cùng (mới nhất) về trước đúng 'limit' thư
                    int startIndex = Math.Max(0, totalMessages - limit);

                    for (int i = totalMessages - 1; i >= startIndex; i--)
                    {
                        HeaderList headers = await client.GetMessageHeadersAsync(i);

                        string subject = string.IsNullOrWhiteSpace(headers[HeaderId.Subject])
                            ? "(Không có tiêu đề)"
                            : headers[HeaderId.Subject];

                        string from = string.IsNullOrWhiteSpace(headers[HeaderId.From])
                            ? "(Không rõ người gửi)"
                            : headers[HeaderId.From];

                        string rawDate = headers[HeaderId.Date] ?? string.Empty;
                        DateTimeOffset parsedDate = DateUtils.TryParse(rawDate, out DateTimeOffset dt)
                            ? dt
                            : DateTimeOffset.MinValue;

                        string formattedDate = parsedDate != DateTimeOffset.MinValue
                            ? parsedDate.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss")
                            : rawDate;

                        fetchedItems.Add((i, parsedDate, subject, from, formattedDate));
                    }
                }

                lvEmails.BeginUpdate();
                lvEmails.Items.Clear();

                foreach (var mail in fetchedItems.OrderByDescending(m => m.Date).ThenByDescending(m => m.Index))
                {
                    var item = new ListViewItem(mail.Subject);
                    item.SubItems.Add(mail.From);
                    item.SubItems.Add(mail.FormattedDate);
                    item.Tag = mail.Index;

                    lvEmails.Items.Add(item);
                }

                lvEmails.EndUpdate();
                await client.DisconnectAsync(true);
            }
        }

        private async void lvEmails_DoubleClick(object sender, EventArgs e)
        {
            if (lvEmails.SelectedItems.Count == 0 || string.IsNullOrEmpty(_activePopUsername))
            {
                return;
            }

            if (!(lvEmails.SelectedItems[0].Tag is int messageIndex))
            {
                return;
            }

            SetUiLoadingState(true, "Đang mở nội dung thư...");

            try
            {
                MimeMessage message;
                using (var client = new Pop3Client())
                {
                    await client.ConnectAsync(Pop3Host, Pop3Port, SecureSocketOptions.SslOnConnect);
                    await client.AuthenticateAsync(_activePopUsername, _activePassword);

                    message = await client.GetMessageAsync(messageIndex);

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
            string htmlContent = !string.IsNullOrWhiteSpace(message.HtmlBody)
                ? message.HtmlBody
                : $"<pre style='font-family:Segoe UI;font-size:14px;'>{WebUtility.HtmlEncode(message.TextBody ?? "(Không có nội dung)")}</pre>";

            using (var dialog = new Form())
            {
                dialog.Text = message.Subject ?? "(Không có tiêu đề)";
                dialog.Size = new Size(700, 500);
                dialog.StartPosition = FormStartPosition.CenterParent;

                var lblHeader = new Label
                {
                    Dock = DockStyle.Top,
                    Height = 65,
                    Padding = new Padding(10),
                    Text = $"From: {message.From}\nDate: {message.Date.LocalDateTime:dd/MM/yyyy HH:mm:ss}\nSubject: {message.Subject}"
                };

                var webBrowser = new WebBrowser
                {
                    Dock = DockStyle.Fill,
                    DocumentText = htmlContent
                };

                dialog.Controls.Add(webBrowser);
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