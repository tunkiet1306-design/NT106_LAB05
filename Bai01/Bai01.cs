using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB05.Bai01
{
    public partial class Bai01 : Form
    {
        private const string SmtpHost = "smtp.gmail.com";
        private const int SmtpPort = 587;

        public Bai01()
        {
            InitializeComponent();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string fromEmail = txtFrom.Text.Trim();
            string appPassword = txtPassword.Text.Trim();
            string toEmail = txtTo.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string body = rtbBody.Text;

            if (!ValidateInputs(fromEmail, appPassword, toEmail))
            {
                return;
            }

            SetUiSendingState(true, "Đang kết nối và gửi email...");

            try
            {
                await SendEmailAsync(fromEmail, appPassword, toEmail, subject, body, chkIsHtml.Checked);

                SetUiSendingState(false, "Gửi email thành công!", Color.ForestGreen);
                MessageBox.Show("Email đã được gửi thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (AuthenticationException)
            {
                SetUiSendingState(false, "Xác thực thất bại.", Color.Crimson);
                MessageBox.Show(
                    "Đăng nhập thất bại. Vui lòng kiểm tra lại Gmail và App Password (16 ký tự).",
                    "Lỗi xác thực",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                SetUiSendingState(false, "Gửi thất bại.", Color.Crimson);
                MessageBox.Show(
                    "Không thể gửi email:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs(string fromEmail, string appPassword, string toEmail)
        {
            if (string.IsNullOrWhiteSpace(fromEmail) ||
                string.IsNullOrWhiteSpace(appPassword) ||
                string.IsNullOrWhiteSpace(toEmail))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ From, App Password và To.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!MailboxAddress.TryParse(fromEmail, out _) || !MailboxAddress.TryParse(toEmail, out _))
            {
                MessageBox.Show("Định dạng địa chỉ email (From hoặc To) không hợp lệ.", "Email không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private async Task SendEmailAsync(string fromEmail, string appPassword, string toEmail, string subject, string body, bool isHtml)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(fromEmail, fromEmail));
            message.To.Add(new MailboxAddress(toEmail, toEmail));
            message.Subject = subject;

            string subType = isHtml ? "html" : "plain";
            message.Body = new TextPart(subType)
            {
                Text = body
            };

            string cleanPassword = appPassword.Replace(" ", "");

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync(SmtpHost, SmtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(fromEmail, cleanPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }

        private void SetUiSendingState(bool isSending, string statusText, Color? statusColor = null)
        {
            btnSend.Enabled = !isSending;
            btnSend.Text = isSending ? "Sending..." : "Send";
            lblStatus.Text = statusText;
            lblStatus.ForeColor = statusColor ?? Color.DimGray;
        }
    }
}