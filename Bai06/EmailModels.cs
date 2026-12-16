using MailKit;

namespace LAB05.Bai06
{
    /// <summary>
    /// Lưu thông tin tài khoản và cấu hình máy chủ IMAP/SMTP cho phiên đăng nhập.
    /// </summary>
    public class EmailAccountSettings
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ImapHost { get; set; } = "imap.gmail.com";
        public int ImapPort { get; set; } = 993;
        public string SmtpHost { get; set; } = "smtp.gmail.com";
        public int SmtpPort { get; set; } = 465;
    }

    /// <summary>
    /// Thông tin tóm tắt của một email hiển thị trên bảng danh sách hộp thư đến.
    /// </summary>
    public class EmailSummary
    {
        public int Index { get; set; }
        public UniqueId UniqueId { get; set; }
        public string From { get; set; } = string.Empty;
        public string FromAddress { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public DateTimeOffset Date { get; set; }
    }

    /// <summary>
    /// Nội dung chi tiết của một email khi người dùng mở cửa sổ đọc thư.
    /// </summary>
    public class EmailDetail
    {
        public string Subject { get; set; } = string.Empty;
        public string From { get; set; } = string.Empty;
        public string FromAddress { get; set; } = string.Empty;
        public string To { get; set; } = string.Empty;
        public DateTimeOffset Date { get; set; }
        public string? HtmlBody { get; set; }
        public string? TextBody { get; set; }
        public List<string> AttachmentNames { get; set; } = [];
    }
}
