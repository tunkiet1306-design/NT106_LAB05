using System;
using System.Drawing;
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

        private string _activeEmail = string.Empty;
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
            SetUiLoadingState(true, "Đang kết nối tới POP3 server...");

            try
            {
                await LoadPop3MessagesAsync(email, cleanPassword, limit);

                _activeEmail = email;
                _activePassword = cleanPassword;
                SetUiLoadingState(false, "Tải danh sách thư POP3 thành công! (Nhấp đúp để đọc thư)", Color.ForestGreen);
            }
            catch (AuthenticationException)
            {
                SetUiLoadingState(false, "Xác thực thất bại.", Color.Crimson);
                MessageBox.Show(
                    "Đăng nhập POP3 thất bại. Vui lòng kiểm tra lại Gmail, App Password và đảm bảo đã bật POP trong cài đặt Gmail.",
                    "Lỗi xác thực",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                SetUiLoadingState(false, "Lỗi kết nối POP3.", Color.Crimson);
                MessageBox.Show(
                    "Không thể tải email qua POP3:\n" + ex.Message,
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

        private async Task LoadPop3MessagesAsync(string email, string appPassword, int limit)
        {
            using (var client = new Pop3Client())
            {
                await client.ConnectAsync(Pop3Host, Pop3Port, SecureSocketOptions.SslOnConnect);
                await client.AuthenticateAsync(email, appPassword);

                int totalMessages = client.Count;
                lblTotalValue.Text = totalMessages.ToString();

                lvEmails.BeginUpdate();
                lvEmails.Items.Clear();

                if (totalMessages > 0)
                {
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
                        string formattedDate = DateUtils.TryParse(rawDate, out DateTimeOffset parsedDate)
                            ? parsedDate.LocalDateTime.ToString("dd/MM/yyyy HH:mm:ss")
                            : rawDate;

                        var item = new ListViewItem(subject);
                        item.SubItems.Add(from);
                        item.SubItems.Add(formattedDate);
                        item.Tag = i;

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

            if (!(lvEmails.SelectedItems[0].Tag is int messageIndex))
            {
                return;
            }

            SetUiLoadingState(true, "Đang tải nội dung thư...");

            try
            {
                MimeMessage message;
                using (var client = new Pop3Client())
                {
                    await client.ConnectAsync(Pop3Host, Pop3Port, SecureSocketOptions.SslOnConnect);
                    await client.AuthenticateAsync(_activeEmail, _activePassword);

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