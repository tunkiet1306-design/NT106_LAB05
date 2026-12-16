using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using MimeKit;

namespace LAB05.Bai05
{
    /// <summary>
    /// Kết quả sau một lần quét và tải món ăn đóng góp từ hộp thư IMAP.
    /// </summary>
    public record ContributionSyncResult(int ScannedEmails, int AddedFoods, int SkippedDuplicates);

    /// <summary>
    /// Dịch vụ kết nối IMAP để tải email đóng góp món ăn, lưu vào SQLite
    /// và đánh dấu đã đọc các thư đã xử lý thành công.
    /// </summary>
    public class FoodMailService
    {
        private readonly FoodDatabase _database;

        public FoodMailService(FoodDatabase database)
        {
            _database = database;
        }

        /// <summary>
        /// Quét các email chưa đọc có tiêu đề "Đóng góp món ăn", lưu món mới vào CSDL
        /// và đánh dấu MessageFlags.Seen trên máy chủ IMAP.
        /// </summary>
        public async Task<ContributionSyncResult> SyncContributionsAsync(
            string email,
            string password,
            string imapHost = "imap.gmail.com",
            int imapPort = 993,
            CancellationToken cancellationToken = default)
        {
            using var client = new ImapClient();
            await client.ConnectAsync(imapHost, imapPort, SecureSocketOptions.SslOnConnect, cancellationToken);
            await client.AuthenticateAsync(email, password, cancellationToken);

            IMailFolder inbox = client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadWrite, cancellationToken);

            // Chỉ tìm các thư chưa đọc và lọc nhanh tiêu đề qua Envelope trước khi tải toàn bộ nội dung.
            IList<UniqueId> uids = await inbox.SearchAsync(SearchQuery.NotSeen, cancellationToken);

            int scanned = 0;
            int added = 0;
            int skipped = 0;

            if (uids.Count > 0)
            {
                IList<IMessageSummary> summaries = await inbox.FetchAsync(
                    uids,
                    MessageSummaryItems.UniqueId | MessageSummaryItems.Envelope,
                    cancellationToken);

                foreach (IMessageSummary summary in summaries)
                {
                    if (!ContributionParser.IsContributionSubject(summary.Envelope?.Subject))
                    {
                        continue;
                    }

                    MimeMessage message = await inbox.GetMessageAsync(summary.UniqueId, cancellationToken);
                    scanned++;
                    List<FoodItem> foods = ContributionParser.ParseMessage(message);
                    foreach (FoodItem food in foods)
                    {
                        if (_database.InsertIfNotExists(food))
                        {
                            added++;
                        }
                        else
                        {
                            skipped++;
                        }
                    }

                    // Đánh dấu đã đọc trên server sau khi đã phân tích và lưu xong.
                    await inbox.AddFlagsAsync(summary.UniqueId, MessageFlags.Seen, true, cancellationToken);
                }
            }

            await client.DisconnectAsync(true, cancellationToken);
            return new ContributionSyncResult(scanned, added, skipped);
        }
    }
}
