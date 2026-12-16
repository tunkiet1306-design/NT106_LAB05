using MimeKit;
using System.Net;
using System.Text.RegularExpressions;

namespace LAB05.Bai05
{
    /// <summary>
    /// Phân tích email đóng góp món ăn theo định dạng &lt;Món ăn&gt;;&lt;Hình ảnh&gt;.
    /// Hỗ trợ trích xuất tên người gửi và dữ liệu ảnh đính kèm nếu có.
    /// </summary>
    public static class ContributionParser
    {
        private const string RequiredSubject = "Đóng góp món ăn";
        private const string AnonymousContributor = "Người ẩn danh";

        /// <summary>
        /// Kiểm tra tiêu đề email có khớp với mẫu "Đóng góp món ăn" hay không.
        /// </summary>
        public static bool IsContributionSubject(string? subject)
        {
            if (string.IsNullOrWhiteSpace(subject))
            {
                return false;
            }

            return string.Equals(subject.Trim(), RequiredSubject, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Trích xuất danh sách món ăn từ nội dung email và tệp ảnh đính kèm.
        /// </summary>
        public static List<FoodItem> ParseMessage(MimeMessage message)
        {
            var results = new List<FoodItem>();
            if (message == null)
            {
                return results;
            }

            string contributor = ExtractContributorName(message);
            string bodyText = ExtractBodyText(message);
            if (string.IsNullOrWhiteSpace(bodyText))
            {
                return results;
            }

            Dictionary<string, byte[]> attachmentMap = ExtractImageAttachments(message);
            string messageId = message.MessageId ?? string.Empty;

            // Tách từng dòng và chỉ lấy các dòng có đúng hai phần <Món ăn>;<Hình ảnh>.
            string[] lines = bodyText.Split(["\r\n", "\n", "\r"], StringSplitOptions.RemoveEmptyEntries);
            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                int separatorIndex = line.IndexOf(';');
                if (separatorIndex <= 0 || separatorIndex >= line.Length - 1)
                {
                    continue;
                }

                string foodName = line[..separatorIndex].Trim();
                string imageRef = line[(separatorIndex + 1)..].Trim();
                if (string.IsNullOrWhiteSpace(foodName) || string.IsNullOrWhiteSpace(imageRef))
                {
                    continue;
                }

                attachmentMap.TryGetValue(imageRef, out byte[]? imageBytes);

                results.Add(new FoodItem
                {
                    Name = foodName,
                    ImageSource = imageRef,
                    ImageData = imageBytes,
                    Contributor = contributor,
                    MessageId = messageId
                });
            }

            return results;
        }

        private static string ExtractContributorName(MimeMessage message)
        {
            // Lấy tên hiển thị của người gửi đầu tiên; nếu trống thì gán "Người ẩn danh".
            MailboxAddress? sender = message.From.Mailboxes.FirstOrDefault();
            if (sender != null && !string.IsNullOrWhiteSpace(sender.Name))
            {
                return sender.Name.Trim();
            }

            return AnonymousContributor;
        }

        private static string ExtractBodyText(MimeMessage message)
        {
            if (!string.IsNullOrWhiteSpace(message.TextBody))
            {
                return message.TextBody;
            }

            if (string.IsNullOrWhiteSpace(message.HtmlBody))
            {
                return string.Empty;
            }

            // Chuyển các thẻ xuống dòng HTML thành ký tự xuống dòng rồi loại bỏ thẻ còn lại.
            string withBreaks = Regex.Replace(message.HtmlBody, @"<(br|p|div)\b[^>]*>", "\n", RegexOptions.IgnoreCase);
            string plain = Regex.Replace(withBreaks, @"<[^>]+>", string.Empty);
            return WebUtility.HtmlDecode(plain);
        }

        private static Dictionary<string, byte[]> ExtractImageAttachments(MimeMessage message)
        {
            var map = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
            foreach (MimeEntity entity in message.Attachments)
            {
                if (entity is not MimePart part || part.Content == null || string.IsNullOrWhiteSpace(part.FileName))
                {
                    continue;
                }

                using var stream = new MemoryStream();
                part.Content.DecodeTo(stream);
                map[part.FileName.Trim()] = stream.ToArray();
            }

            return map;
        }
    }
}
