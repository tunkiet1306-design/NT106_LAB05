using LAB05.Bai05;
using MimeKit;

namespace LAB05.Tests;

public class Bai05Tests
{
    [Theory]
    [InlineData("Đóng góp món ăn", true)]
    [InlineData("  đóng góp món ăn  ", true)]
    [InlineData("ĐÓNG GÓP MÓN ĂN", true)]
    [InlineData("Xin chào", false)]
    [InlineData("", false)]
    public void IsContributionSubject_KiemTraTieuDeDungYeuCau(string subject, bool expected)
    {
        bool actual = ContributionParser.IsContributionSubject(subject);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ParseMessage_LayTenNguoiGuiVaNhieuMonAnTheoDinhDang()
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Nguyễn Văn A", "vana@example.com"));
        message.Subject = "Đóng góp món ăn";
        message.Body = new TextPart("plain")
        {
            Text = "Phở bò;https://example.com/pho.jpg\n\nBánh mì;https://example.com/banhmi.jpg\nDongSaiDinhDang"
        };

        List<FoodItem> items = ContributionParser.ParseMessage(message);

        Assert.Equal(2, items.Count);
        Assert.Equal("Phở bò", items[0].Name);
        Assert.Equal("https://example.com/pho.jpg", items[0].ImageSource);
        Assert.Equal("Nguyễn Văn A", items[0].Contributor);

        Assert.Equal("Bánh mì", items[1].Name);
        Assert.Equal("https://example.com/banhmi.jpg", items[1].ImageSource);
        Assert.Equal("Nguyễn Văn A", items[1].Contributor);
    }

    [Fact]
    public void ParseMessage_KhongCoTenNguoiGui_GanMacDinhNguoiAnDanh()
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("", "noname@example.com"));
        message.Subject = "Đóng góp món ăn";
        message.Body = new TextPart("plain")
        {
            Text = "Cơm tấm;https://example.com/comtam.jpg"
        };

        List<FoodItem> items = ContributionParser.ParseMessage(message);

        Assert.Single(items);
        Assert.Equal("Người ẩn danh", items[0].Contributor);
    }

    [Fact]
    public void ParseMessage_HoTroAnhDinhKemTrongEmail()
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Lan", "lan@example.com"));
        message.Subject = "Đóng góp món ăn";

        var builder = new BodyBuilder
        {
            TextBody = "Bún chả;buncha.png"
        };
        byte[] fakeImage = [0x89, 0x50, 0x4E, 0x47];
        builder.Attachments.Add("buncha.png", fakeImage, new ContentType("image", "png"));
        message.Body = builder.ToMessageBody();

        List<FoodItem> items = ContributionParser.ParseMessage(message);

        Assert.Single(items);
        Assert.Equal("Bún chả", items[0].Name);
        Assert.Equal("buncha.png", items[0].ImageSource);
        Assert.Equal(fakeImage, items[0].ImageData);
    }

    [Fact]
    public void FoodDatabase_TuTaoBang_ChongTrungLap_VaChonNgauNhien()
    {
        string tempDb = Path.Combine(Path.GetTempPath(), $"lab05_test_{Guid.NewGuid():N}.db");
        try
        {
            var db = new FoodDatabase(tempDb);
            db.EnsureCreated();

            Assert.Null(db.GetRandomFood());

            var item1 = new FoodItem
            {
                Name = "Phở bò",
                ImageSource = "https://example.com/pho.jpg",
                Contributor = "Minh"
            };
            var duplicate = new FoodItem
            {
                Name = "phở bò",
                ImageSource = "https://example.com/pho2.jpg",
                Contributor = "minh"
            };

            Assert.True(db.InsertIfNotExists(item1));
            Assert.False(db.InsertIfNotExists(duplicate));

            List<FoodItem> all = db.GetAllFoods();
            Assert.Single(all);

            FoodItem? random = db.GetRandomFood();
            Assert.NotNull(random);
            Assert.Equal("Phở bò", random!.Name);
            Assert.Equal("Minh", random.Contributor);
        }
        finally
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            if (File.Exists(tempDb))
            {
                File.Delete(tempDb);
            }
        }
    }
}
