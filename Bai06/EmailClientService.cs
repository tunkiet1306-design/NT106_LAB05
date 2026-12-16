using MailKit;
using MailKit.Net.Imap;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Net;

namespace LAB05.Bai06
{
    /// <summary>
    /// Dịch vụ xử lý giao tiếp IMAP và SMTP cho ứng dụng Email Client.
    /// Bao gồm xác thực, tải danh sách thư, đọc chi tiết và gửi email kèm tệp đính kèm.
    /// </summary>
    public class EmailClientService
    {
        /// <summary>
        /// Kết nối và xác thực tài khoản IMAP, đồng thời trả về danh sách thư mới nhất trong Inbox.
        /// </summary>
        public async Task<List<EmailSummary>> FetchInboxAsync(
            EmailAccountSettings settings,
            int maxCount = 50,
            CancellationToken cancellationToken = default)
        {
            using var client = new ImapClient();
            await client.ConnectAsync(settings.ImapHost, settings.ImapPort, SecureSocketOptions.SslOnConnect, cancellationToken);
            await client.AuthenticateAsync(settings.Email, settings.Password, cancellationToken);

            IMailFolder inbox = client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadOnly, cancellationToken);

            var result = new List<EmailSummary>();
            if (inbox.Count > 0)
            {
                int startIndex = Math.Max(0, inbox.Count - maxCount);
                // Tải phần Envelope (tiêu đề, người gửi, ngày) để danh sách hiển thị nhanh hơn tải toàn bộ body.
                IList<IMessageSummary> summaries = await inbox.FetchAsync(
                    startIndex,
                    inbox.Count - 1,
                    MessageSummaryItems.UniqueId | MessageSummaryItems.Envelope,
                    cancellationToken);

                foreach (IMessageSummary summary in summaries.OrderByDescending(s => s.Index))
                {
                    MailboxAddress? sender = summary.Envelope?.From?.Mailboxes.FirstOrDefault();
                    result.Add(new EmailSummary
                    {
                        Index = summary.Index,
                        UniqueId = summary.UniqueId,
                        From = FormatMailbox(sender),
                        FromAddress = sender?.Address ?? string.Empty,
                        Subject = summary.Envelope?.Subject ?? "(Không có tiêu đề)",
                        Date = summary.Envelope?.Date ?? DateTimeOffset.MinValue
                    });
                }
            }

            await client.DisconnectAsync(true, cancellationToken);
            return result;
        }

        /// <summary>
        /// Tải toàn bộ nội dung chi tiết (HTML, văn bản thuần và danh sách tệp đính kèm) của một email.
        /// </summary>
        public async Task<EmailDetail> GetEmailDetailAsync(
            EmailAccountSettings settings,
            UniqueId uid,
            CancellationToken cancellationToken = default)
        {
            using var client = new ImapClient();
            await client.ConnectAsync(settings.ImapHost, settings.ImapPort, SecureSocketOptions.SslOnConnect, cancellationToken);
            await client.AuthenticateAsync(settings.Email, settings.Password, cancellationToken);

            IMailFolder inbox = client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadOnly, cancellationToken);

            MimeMessage message = await inbox.GetMessageAsync(uid, cancellationToken);
            MailboxAddress? sender = message.From.Mailboxes.FirstOrDefault();

            var detail = new EmailDetail
            {
                Subject = message.Subject ?? "(Không có tiêu đề)",
                From = FormatMailbox(sender),
                FromAddress = sender?.Address ?? string.Empty,
                To = string.Join(", ", message.To.Mailboxes.Select(m => m.Address)),
                Date = message.Date,
                HtmlBody = message.HtmlBody,
                TextBody = message.TextBody,
                AttachmentNames = message.Attachments
                    .OfType<MimePart>()
                    .Select(a => a.FileName)
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .Select(name => name!)
                    .ToList()
            };

            await client.DisconnectAsync(true, cancellationToken);
            return detail;
        }

        /// <summary>
        /// Đóng gói và gửi email qua máy chủ SMTP (hỗ trợ HTML và nhiều tệp đính kèm).
        /// </summary>
        public async Task SendEmailAsync(
            EmailAccountSettings settings,
            string fromName,
            string toEmail,
            string subject,
            string body,
            bool isHtml,
            IEnumerable<string> attachmentPaths,
            CancellationToken cancellationToken = default)
        {
            MimeMessage message = BuildMimeMessage(
                settings.Email,
                fromName,
                toEmail,
                subject,
                body,
                isHtml,
                attachmentPaths);

            using var client = new SmtpClient();
            await client.ConnectAsync(settings.SmtpHost, settings.SmtpPort, SecureSocketOptions.SslOnConnect, cancellationToken);
            await client.AuthenticateAsync(settings.Email, settings.Password, cancellationToken);
            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);
        }

        /// <summary>
        /// Tạo đối tượng MimeMessage hoàn chỉnh từ dữ liệu người dùng nhập.
        /// </summary>
        public static MimeMessage BuildMimeMessage(
            string fromEmail,
            string fromName,
            string toEmail,
            string subject,
            string body,
            bool isHtml,
            IEnumerable<string> attachmentPaths)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(fromName?.Trim() ?? string.Empty, fromEmail.Trim()));

            // Hỗ trợ nhập nhiều địa chỉ nhận cách nhau bằng dấu phẩy hoặc chấm phẩy.
            string[] recipients = toEmail.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries);
            foreach (string recipient in recipients)
            {
                message.To.Add(MailboxAddress.Parse(recipient.Trim()));
            }

            message.Subject = subject ?? string.Empty;

            var builder = new BodyBuilder();
            if (isHtml)
            {
                builder.HtmlBody = body ?? string.Empty;
            }
            else
            {
                builder.TextBody = body ?? string.Empty;
            }

            foreach (string path in attachmentPaths)
            {
                if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                {
                    builder.Attachments.Add(path);
                }
            }

            message.Body = builder.ToMessageBody();
            return message;
        }

        /// <summary>
        /// Tạo tiêu đề phản hồi bắt đầu bằng "Re: " nếu chưa có.
        /// </summary>
        public static string BuildReplySubject(string? originalSubject)
        {
            string trimmed = originalSubject?.Trim() ?? string.Empty;
            if (trimmed.StartsWith("Re:", StringComparison.OrdinalIgnoreCase))
            {
                return trimmed;
            }

            return $"Re: {trimmed}";
        }

        /// <summary>
        /// Chuẩn bị nội dung HTML an toàn để hiển thị trên trình duyệt nhúng của cửa sổ đọc mail.
        /// </summary>
        public static string BuildReadHtmlDocument(EmailDetail detail)
        {
            if (!string.IsNullOrWhiteSpace(detail.HtmlBody))
            {
                return detail.HtmlBody;
            }

            string encodedText = WebUtility.HtmlEncode(detail.TextBody ?? string.Empty);
            return $"<html><body style=\"font-family:Segoe UI,Arial,sans-serif;font-size:13px;\"><pre style=\"white-space:pre-wrap;font-family:inherit;\">{encodedText}</pre></body></html>";
        }

        private static string FormatMailbox(MailboxAddress? mailbox)
        {
            if (mailbox == null)
            {
                return string.Empty;
            }

            return string.IsNullOrWhiteSpace(mailbox.Name)
                ? mailbox.Address
                : $"\"{mailbox.Name}\" <{mailbox.Address}>";
        }
    }
}
