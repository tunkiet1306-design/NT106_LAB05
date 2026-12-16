using MailKit.Security;

namespace LAB05.Bai05
{
    /// <summary>
    /// Form chính của Bài 5: tải món ăn đóng góp từ email và chọn ngẫu nhiên món ăn.
    /// </summary>
    public partial class Bai05 : Form
    {
        private static readonly HttpClient SharedHttpClient = new() { Timeout = TimeSpan.FromSeconds(15) };
        private readonly FoodDatabase _database;
        private readonly FoodMailService _mailService;

        public Bai05()
        {
            InitializeComponent();
            _database = new FoodDatabase();
            _mailService = new FoodMailService(_database);
        }

        private void Bai05_Load(object? sender, EventArgs e)
        {
            try
            {
                _database.EnsureCreated();
                LoadFoodList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể khởi tạo cơ sở dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSync_Click(object? sender, EventArgs e)
        {
            await SyncContributionsAsync();
        }

        private async Task SyncContributionsAsync()
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string host = txtImapHost.Text.Trim();
            int port = (int)numImapPort.Value;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(host))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email, Mật khẩu và máy chủ IMAP.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetBusyState(true, "Đang tải đóng góp từ email...");
            try
            {
                ContributionSyncResult result = await _mailService.SyncContributionsAsync(email, password, host, port);
                LoadFoodList();

                lblStatus.Text = $"Đã quét {result.ScannedEmails} email, thêm {result.AddedFoods} món mới, bỏ qua {result.SkippedDuplicates} món trùng.";
                MessageBox.Show(lblStatus.Text, "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (AuthenticationException)
            {
                MessageBox.Show("Sai thông tin đăng nhập hoặc App Password không hợp lệ.", "Lỗi xác thực", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Đăng nhập thất bại.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể kết nối máy chủ IMAP: {ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Tải đóng góp thất bại.";
            }
            finally
            {
                SetBusyState(false, lblStatus.Text);
            }
        }

        private async void btnRandom_Click(object? sender, EventArgs e)
        {
            await ShowRandomFoodAsync();
        }

        private async Task ShowRandomFoodAsync()
        {
            FoodItem? food = _database.GetRandomFood();
            if (food == null)
            {
                MessageBox.Show("Chưa có món ăn nào trong cơ sở dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lblFoodNameValue.Text = food.Name;
            lblContributorValue.Text = food.Contributor;
            await DisplayFoodImageAsync(food);
        }

        private async Task DisplayFoodImageAsync(FoodItem food)
        {
            picFood.Image?.Dispose();
            picFood.Image = null;

            try
            {
                // Ưu tiên hiển thị ảnh đính kèm lưu sẵn trong SQLite nếu có.
                if (food.ImageData is { Length: > 0 })
                {
                    using var ms = new MemoryStream(food.ImageData);
                    using var tempImage = Image.FromStream(ms);
                    picFood.Image = new Bitmap(tempImage);
                    lblStatus.Text = $"Đang hiển thị: {food.Name}";
                    return;
                }

                if (Uri.TryCreate(food.ImageSource, UriKind.Absolute, out Uri? uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                {
                    byte[] bytes = await SharedHttpClient.GetByteArrayAsync(uri);
                    using var ms = new MemoryStream(bytes);
                    using var tempImage = Image.FromStream(ms);
                    picFood.Image = new Bitmap(tempImage);
                    lblStatus.Text = $"Đang hiển thị: {food.Name}";
                    return;
                }

                if (File.Exists(food.ImageSource))
                {
                    using var tempImage = Image.FromFile(food.ImageSource);
                    picFood.Image = new Bitmap(tempImage);
                    lblStatus.Text = $"Đang hiển thị: {food.Name}";
                    return;
                }

                lblStatus.Text = $"Không tìm thấy ảnh hợp lệ cho món {food.Name}.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Lỗi tải ảnh: {ex.Message}";
            }
        }

        private void LoadFoodList()
        {
            lvFoods.Items.Clear();
            List<FoodItem> foods = _database.GetAllFoods();
            foreach (FoodItem item in foods)
            {
                var row = new ListViewItem(item.Name);
                row.SubItems.Add(item.Contributor);
                row.SubItems.Add(item.ImageSource);
                lvFoods.Items.Add(row);
            }

            lblStatus.Text = $"Tổng số món ăn: {foods.Count}";
        }

        private void SetBusyState(bool isBusy, string statusText)
        {
            btnSync.Enabled = !isBusy;
            btnRandom.Enabled = !isBusy;
            lblStatus.Text = statusText;
        }
    }
}
