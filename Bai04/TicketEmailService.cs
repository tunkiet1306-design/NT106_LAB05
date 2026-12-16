#nullable enable
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Utils;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace LAB05.Bai04
{
    public static class TicketEmailService
    {
        private static readonly Regex EmailPattern = new(
            @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static bool IsValidEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            string trimmed = email.Trim();
            return EmailPattern.IsMatch(trimmed) && MailboxAddress.TryParse(trimmed, out _);
        }

        public static (byte[] Bytes, string MimeType) ExtractPosterBytes(Image? posterImage, string? localFilePath, string fallbackTitle)
        {
            if (!string.IsNullOrWhiteSpace(localFilePath) && File.Exists(localFilePath))
            {
                try
                {
                    byte[] fileBytes = File.ReadAllBytes(localFilePath);
                    string ext = Path.GetExtension(localFilePath).ToLowerInvariant();
                    string mime = ext == ".png" ? "image/png" : "image/jpeg";
                    return (fileBytes, mime);
                }
                catch
                {
                }
            }

            if (posterImage != null)
            {
                try
                {
                    using var clone = new Bitmap(posterImage);
                    using var ms = new MemoryStream();
                    clone.Save(ms, ImageFormat.Jpeg);
                    return (ms.ToArray(), "image/jpeg");
                }
                catch
                {
                }
            }

            using var fallbackBmp = BetaCinemaScraper.CreateFallbackPoster(fallbackTitle);
            using var fallbackMs = new MemoryStream();
            fallbackBmp.Save(fallbackMs, ImageFormat.Png);
            return (fallbackMs.ToArray(), "image/png");
        }

        public static async Task<(bool Success, string Message)> TestConnectionAsync(
            SmtpSettings settings,
            CancellationToken cancellationToken = default)
        {
            if (!IsValidEmail(settings.SenderEmail))
                return (false, "Email rạp gửi đi chưa đúng định dạng.");
            if (string.IsNullOrWhiteSpace(settings.AppPassword))
                return (false, "Vui lòng nhập Gmail App Password (16 ký tự).");

            try
            {
                using var client = new SmtpClient { Timeout = 15000 };
                var secureOption = settings.Port == 465
                    ? SecureSocketOptions.SslOnConnect
                    : SecureSocketOptions.StartTls;

                await client.ConnectAsync(settings.Host.Trim(), settings.Port, secureOption, cancellationToken);
                await client.AuthenticateAsync(
                    settings.SenderEmail.Trim(),
                    NormalizeAppPassword(settings.AppPassword),
                    cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);

                return (true, $"Kết nối & xác thực thành công tới {settings.Host}:{settings.Port}!");
            }
            catch (Exception ex)
            {
                return (false, BuildFriendlyError(ex));
            }
        }

        public static async Task<(bool Success, string Message)> SendTicketConfirmationAsync(
            SmtpSettings settings,
            TicketOrder order,
            CancellationToken cancellationToken = default)
        {
            if (!IsValidEmail(settings.SenderEmail))
                return (false, "Email rạp (SMTP) không hợp lệ.");
            if (string.IsNullOrWhiteSpace(settings.AppPassword))
                return (false, "Chưa nhập Gmail App Password.");
            if (!IsValidEmail(order.CustomerEmail))
                return (false, "Email khách hàng không hợp lệ.");
            if (order.SeatDetails.Count == 0)
                return (false, "Danh sách ghế trống.");

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(settings.SenderName, settings.SenderEmail.Trim()));
                message.To.Add(new MailboxAddress(order.CustomerName.Trim(), order.CustomerEmail.Trim()));
                message.Subject = $"[Vé Điện Tử #{order.BookingCode}] {order.MovieTitle} — Ghế: {order.SeatListDisplay}";

                var builder = new BodyBuilder();

                string ext = order.PosterMimeType.Contains("png", StringComparison.OrdinalIgnoreCase) ? "png" : "jpg";
                var posterPart = builder.LinkedResources.Add(
                    $"poster_{order.MovieId}.{ext}",
                    order.PosterBytes,
                    ContentType.Parse(order.PosterMimeType));
                posterPart.ContentId = MimeUtils.GenerateMessageId();
                posterPart.ContentDisposition = new ContentDisposition(ContentDisposition.Inline);

                string cidRef = $"cid:{posterPart.ContentId}";
                string bgImageUrl = !string.IsNullOrWhiteSpace(order.PosterUrl) && order.PosterUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                    ? order.PosterUrl
                    : cidRef;

                builder.HtmlBody = BuildHtmlEmailBody(order, bgImageUrl, cidRef);
                builder.TextBody = BuildPlainTextBody(order);
                message.Body = builder.ToMessageBody();

                using var client = new SmtpClient { Timeout = 20000 };
                var secureOption = settings.Port == 465
                    ? SecureSocketOptions.SslOnConnect
                    : SecureSocketOptions.StartTls;

                await client.ConnectAsync(settings.Host.Trim(), settings.Port, secureOption, cancellationToken);
                await client.AuthenticateAsync(
                    settings.SenderEmail.Trim(),
                    NormalizeAppPassword(settings.AppPassword),
                    cancellationToken);
                await client.SendAsync(message, cancellationToken);
                await client.DisconnectAsync(true, cancellationToken);

                return (true, $"Đã gửi 1 email xác nhận ({order.SeatDetails.Count} ghế: {order.SeatListDisplay}) tới {order.CustomerEmail}.");
            }
            catch (Exception ex)
            {
                return (false, BuildFriendlyError(ex));
            }
        }

        public static async Task<string> ExportPreviewHtmlAsync(TicketOrder order)
        {
            string base64 = Convert.ToBase64String(order.PosterBytes);
            string dataUri = $"data:{order.PosterMimeType};base64,{base64}";
            string html = BuildHtmlEmailBody(order, dataUri, dataUri);

            string filePath = Path.Combine(Path.GetTempPath(), $"BetaCinema_Ticket_{order.BookingCode}.html");
            await File.WriteAllTextAsync(filePath, html, Encoding.UTF8);
            return filePath;
        }

        private static string BuildHtmlEmailBody(TicketOrder order, string backgroundPosterSrc, string cardPosterSrc)
        {
            string customerName = WebUtility.HtmlEncode(order.CustomerName);
            string movieTitle = WebUtility.HtmlEncode(order.MovieTitle);
            string genre = WebUtility.HtmlEncode(order.MovieGenre);
            string duration = WebUtility.HtmlEncode(order.MovieDuration);
            string roomName = WebUtility.HtmlEncode(order.RoomName);
            string seatSummary = WebUtility.HtmlEncode(order.SeatListDisplay);
            string slogan = WebUtility.HtmlEncode(order.CinemaSlogan);
            string bookingCode = WebUtility.HtmlEncode(order.BookingCode);

            var seatChipsHtml = new StringBuilder();
            foreach (var s in order.SeatDetails)
            {
                string chipColor = s.SeatType switch
                {
                    "VIP" => "#d97706",
                    "Vé vớt" => "#2563eb",
                    _ => "#16a34a"
                };
                seatChipsHtml.Append($@"
                    <span style=""display:inline-block;margin:3px 6px 3px 0;padding:6px 11px;border-radius:8px;
                                 background:{chipColor};color:#ffffff;font-size:12.5px;font-weight:700;"">
                        {WebUtility.HtmlEncode(s.SeatCode)} ({WebUtility.HtmlEncode(s.SeatType)} • {s.Price:N0}đ)
                    </span>");
            }

            return $@"<!DOCTYPE html>
<html lang=""vi"">
<head>
    <meta charset=""utf-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <title>Vé điện tử Beta Cinemas #{bookingCode}</title>
</head>
<body style=""margin:0;padding:0;background-color:#0f172a;font-family:'Segoe UI',Arial,sans-serif;color:#f8fafc;"">
    <table role=""presentation"" width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0""
           background=""{backgroundPosterSrc}""
           style=""width:100%;background-color:#0f172a;background-image:url('{backgroundPosterSrc}');
                  background-size:cover;background-position:center center;background-repeat:no-repeat;"">
        <tr>
            <td align=""center"" style=""padding:32px 14px;background-color:rgba(10,15,29,0.84);"">
                <table role=""presentation"" width=""620"" cellpadding=""0"" cellspacing=""0"" border=""0""
                       style=""max-width:620px;width:100%;background-color:#111827;border:1px solid #334155;
                              border-radius:16px;overflow:hidden;box-shadow:0 20px 50px rgba(0,0,0,0.75);"">
                    <tr>
                        <td style=""background:linear-gradient(135deg,#ea580c,#9a3412);padding:18px 24px;"">
                            <table width=""100%"" cellpadding=""0"" cellspacing=""0"">
                                <tr>
                                    <td>
                                        <div style=""font-size:11px;letter-spacing:2px;color:#ffedd5;font-weight:700;"">
                                            E-TICKET CONFIRMATION
                                        </div>
                                        <div style=""font-size:22px;font-weight:800;color:#ffffff;margin-top:2px;"">
                                            BETA CINEMAS
                                        </div>
                                    </td>
                                    <td align=""right"" style=""vertical-align:middle;"">
                                        <span style=""display:inline-block;padding:6px 12px;border-radius:999px;
                                                     background:rgba(15,23,42,0.45);color:#fef08a;font-size:12px;font-weight:700;"">
                                            MÃ VÉ: #{bookingCode}
                                        </span>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td style=""padding:24px;"">
                            <table width=""100%"" cellpadding=""0"" cellspacing=""0"">
                                <tr>
                                    <td width=""170"" valign=""top"" style=""padding-right:20px;"">
                                        <img src=""{cardPosterSrc}"" alt=""Poster {movieTitle}"" width=""160""
                                             style=""display:block;width:160px;height:auto;border-radius:12px;
                                                    border:2px solid #f97316;box-shadow:0 10px 25px rgba(0,0,0,0.6);"" />
                                    </td>
                                    <td valign=""top"">
                                        <div style=""font-size:11.5px;color:#fb923c;font-weight:700;text-transform:uppercase;letter-spacing:1px;"">
                                            Xác nhận đặt vé thành công
                                        </div>
                                        <h1 style=""margin:6px 0 6px 0;font-size:23px;line-height:1.25;color:#ffffff;"">
                                            {movieTitle}
                                        </h1>
                                        <div style=""font-size:12.5px;color:#94a3b8;margin-bottom:14px;"">
                                            {genre} • {duration}
                                        </div>
                                        <table width=""100%"" cellpadding=""5"" cellspacing=""0""
                                               style=""font-size:14px;border-top:1px dashed #334155;"">
                                            <tr>
                                                <td style=""color:#94a3b8;width:118px;"">Khách hàng:</td>
                                                <td style=""color:#ffffff;font-weight:700;"">{customerName}</td>
                                            </tr>
                                            <tr>
                                                <td style=""color:#94a3b8;"">Phòng chiếu:</td>
                                                <td style=""color:#38bdf8;font-weight:700;"">{roomName}</td>
                                            </tr>
                                            <tr>
                                                <td style=""color:#94a3b8;"">Số ghế ({order.SeatDetails.Count} vé):</td>
                                                <td style=""color:#fde047;font-weight:800;font-size:16px;"">{seatSummary}</td>
                                            </tr>
                                            <tr>
                                                <td style=""color:#94a3b8;"">Tổng thanh toán:</td>
                                                <td style=""color:#4ade80;font-weight:800;font-size:17px;"">{order.TotalAmount:N0} VNĐ</td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                            <div style=""margin-top:18px;padding:14px 16px;background:#1e293b;border-radius:12px;border:1px solid #334155;"">
                                <div style=""font-size:11.5px;color:#94a3b8;font-weight:700;text-transform:uppercase;margin-bottom:8px;"">
                                    Chi tiết toàn bộ ghế đã đặt (Gom trong 1 Email)
                                </div>
                                <div>{seatChipsHtml}</div>
                            </div>
                            <div style=""margin-top:18px;padding:15px 18px;border-left:4px solid #f97316;
                                        background:rgba(234,88,12,0.14);border-radius:0 10px 10px 0;"">
                                <div style=""font-size:14.5px;font-style:italic;color:#ffedd5;line-height:1.5;"">
                                    “{slogan}”
                                </div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td style=""padding:14px 24px;background:#090d16;border-top:1px solid #1e293b;
                                   font-size:12px;color:#94a3b8;text-align:center;"">
                            Thời gian đặt: {order.BookingTime:dd/MM/yyyy HH:mm:ss} • Xuất trình mã <b>#{bookingCode}</b> tại quầy soát vé trước giờ chiếu 15 phút.
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";
        }

        private static string BuildPlainTextBody(TicketOrder order)
        {
            return $@"XAC NHAN DAT VE - BETA CINEMAS
Ma ve: #{order.BookingCode}
Khach hang: {order.CustomerName}
Phim: {order.MovieTitle}
Phong chieu: {order.RoomName}
So ghe ({order.SeatDetails.Count} ve): {order.SeatListDisplay}
Tong tien: {order.TotalAmount:N0} VND
Loi chuc cua rap: {order.CinemaSlogan}";
        }

        private static string NormalizeAppPassword(string raw)
        {
            return raw.Replace(" ", string.Empty).Trim();
        }

        private static string BuildFriendlyError(Exception ex)
        {
            string msg = ex.Message;
            if (msg.Contains("535", StringComparison.OrdinalIgnoreCase) ||
                msg.Contains("Authentication", StringComparison.OrdinalIgnoreCase))
            {
                return "Sai thông tin đăng nhập SMTP (535). Vui lòng dùng Gmail và App Password 16 ký tự từ Google Account (không dùng mật khẩu đăng nhập thường).";
            }
            return $"Lỗi kết nối SMTP: {msg}";
        }
    }
}