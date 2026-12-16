using LAB05.Bai06;
using MimeKit;

namespace LAB05.Tests;

public class Bai06Tests
{
    [Fact]
    public void BuildMimeMessage_PlainTextVaDinhKemNhieuTep_TaoDungCauTruc()
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"attach_{Guid.NewGuid():N}.txt");
        File.WriteAllText(tempFile, "test attachment");

        try
        {
            MimeMessage msg = EmailClientService.BuildMimeMessage(
                fromEmail: "sender@example.com",
                fromName: "BaoNV",
                toEmail: "receiver@example.com",
                subject: "Email có tệp đính kèm",
                body: "Nội dung thuần",
                isHtml: false,
                attachmentPaths: [tempFile]);

            MailboxAddress? from = msg.From.Mailboxes.FirstOrDefault();
            Assert.NotNull(from);
            Assert.Equal("BaoNV", from!.Name);
            Assert.Equal("sender@example.com", from.Address);

            Assert.Equal("Email có tệp đính kèm", msg.Subject);
            Assert.Equal("Nội dung thuần", msg.TextBody);
            Assert.Null(msg.HtmlBody);
            Assert.Single(msg.Attachments);
        }
        finally
        {
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }
    }

    [Fact]
    public void BuildMimeMessage_HtmlMode_TaoHtmlBody()
    {
        MimeMessage msg = EmailClientService.BuildMimeMessage(
            fromEmail: "sender@example.com",
            fromName: "",
            toEmail: "receiver@example.com",
            subject: "HTML Mail",
            body: "<h1>Xin chào</h1>",
            isHtml: true,
            attachmentPaths: []);

        Assert.Equal("<h1>Xin chào</h1>", msg.HtmlBody);
        Assert.Null(msg.TextBody);
    }

    [Theory]
    [InlineData("Test Subject", "Re: Test Subject")]
    [InlineData("Re: Test Subject", "Re: Test Subject")]
    [InlineData("re: test", "re: test")]
    [InlineData("", "Re: ")]
    public void BuildReplySubject_ThemTienToReDungQuyTac(string original, string expected)
    {
        string actual = EmailClientService.BuildReplySubject(original);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void BuildReadHtmlDocument_PlainTextDuocEncodeAnToan()
    {
        var detail = new EmailDetail
        {
            TextBody = "Hello <script>alert(1)</script>\nLine 2",
            HtmlBody = null
        };

        string html = EmailClientService.BuildReadHtmlDocument(detail);

        Assert.Contains("&lt;script&gt;alert(1)&lt;/script&gt;", html);
        Assert.DoesNotContain("<script>alert(1)</script>", html);
    }
}
