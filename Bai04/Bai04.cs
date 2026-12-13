#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB05.Bai04
{
    public partial class Bai04 : Form
    {
        // ================= BẢNG MÀU HIỆN ĐẠI (MODERN CINEMA THEME) =================
        private static readonly Color ColorDarkHeader = Color.FromArgb(15, 23, 42);
        private static readonly Color ColorSmtpBar = Color.FromArgb(30, 41, 59);
        private static readonly Color ColorCanvasBg = Color.FromArgb(241, 245, 249);
        private static readonly Color ColorCardBg = Color.White;
        private static readonly Color ColorCardSelected = Color.FromArgb(255, 247, 237);
        private static readonly Color ColorCardHover = Color.FromArgb(248, 250, 252);
        private static readonly Color ColorAccentOrange = Color.FromArgb(234, 88, 12);
        private static readonly Color ColorAccentOrangeHover = Color.FromArgb(194, 65, 12);
        private static readonly Color ColorAccentGreen = Color.FromArgb(22, 163, 74);
        private static readonly Color ColorAccentBlue = Color.FromArgb(37, 99, 235);
        private static readonly Color ColorTextPrimary = Color.FromArgb(15, 23, 42);
        private static readonly Color ColorTextMuted = Color.FromArgb(100, 116, 139);
        private static readonly Color ColorBorderSoft = Color.FromArgb(226, 232, 240);

        private static readonly Color ColorSeatVot = Color.FromArgb(219, 234, 254);
        private static readonly Color ColorSeatVotBorder = Color.FromArgb(96, 165, 250);
        private static readonly Color ColorSeatThuong = Color.White;
        private static readonly Color ColorSeatThuongBorder = Color.FromArgb(203, 213, 225);
        private static readonly Color ColorSeatVip = Color.FromArgb(254, 243, 199);
        private static readonly Color ColorSeatVipBorder = Color.FromArgb(245, 158, 11);
        private static readonly Color ColorSeatSelected = Color.FromArgb(22, 163, 74);
        private static readonly Color ColorSeatSold = Color.FromArgb(148, 163, 184);

        private static readonly HashSet<string> SeatsVot = new HashSet<string> { "A1", "A5", "C1", "C5" };
        private static readonly HashSet<string> SeatsVip = new HashSet<string> { "B2", "B3", "B4" };

        private static readonly CultureInfo ViCulture = CultureInfo.GetCultureInfo("vi-VN");

        private static readonly string[] SloganPresets =
        {
            "Beta Cinemas chúc quý khách có những phút giây giải trí thăng hoa và trọn vẹn cảm xúc!",
            "Cảm ơn bạn đã chọn Beta Cinemas — Nơi mọi trải nghiệm điện ảnh đều trở nên đặc biệt!",
            "Chúc bạn có một buổi xem phim thật vui vẻ và đáng nhớ cùng người thân yêu!",
            "Trải nghiệm điện ảnh đỉnh cao, giá vé sinh viên — Beta Cinemas hân hạnh phục vụ!"
        };

        // ================= TRẠNG THÁI DỮ LIỆU & NGHIỆP VỤ =================
        private readonly BetaCinemaScraper _scraper = new BetaCinemaScraper();
        private CancellationTokenSource? _crawlCts;

        private List<Movie> _allMovies = new List<Movie>();
        private readonly Dictionary<int, Image> _posterCache = new Dictionary<int, Image>();
        private readonly Dictionary<int, Panel> _movieCards = new Dictionary<int, Panel>();

        private readonly Dictionary<string, HashSet<string>> _gheDaBan = new Dictionary<string, HashSet<string>>();
        private readonly HashSet<string> _gheDangChon = new HashSet<string>();
        private readonly Dictionary<string, Button> _seatButtons = new Dictionary<string, Button>();

        private Movie? _selectedMovie;
        private TicketOrder? _lastOrder;
        private bool _isSendingMail;
        private readonly ToolTip _toolTip = new ToolTip();

        // ================= CÁC ĐIỀU KHIỂN GIAO DIỆN =================
        private Panel pnlHeader = null!;
        private Button btnReloadWeb = null!;
        private Button btnXemJson = null!;

        private TextBox txtSmtpHost = null!;
        private TextBox txtSmtpPort = null!;
        private TextBox txtSenderEmail = null!;
        private TextBox txtAppPassword = null!;
        private Button btnTestSmtp = null!;

        private TextBox txtTimKiem = null!;
        private Label lblSoLuongPhim = null!;
        private FlowLayoutPanel flpMovies = null!;

        private PictureBox picSelectedPoster = null!;
        private Label lblPhimDangChon = null!;
        private Label lblThongTinGia = null!;
        private Button btnDoiPoster = null!;

        private TextBox txtHoTenKhach = null!;
        private TextBox txtEmailKhach = null!;
        private Label lblEmailStatus = null!;
        private ComboBox cbbPhongChieu = null!;
        private ComboBox cbbSloganMau = null!;
        private TextBox txtSlogan = null!;

        private Panel pnlSeatGrid = null!;
        private Panel pnlSeatInner = null!;
        private Label lblTamTinh = null!;
        private Button btnXemTruocMail = null!;
        private Button btnDatVe = null!;
        private Button btnGuiLaiMail = null!;
        private RichTextBox rtbBienLai = null!;

        private ProgressBar prgCrawl = null!;
        private Label lblTrangThai = null!;

        public Bai04()
        {
            InitializeComponent();
            KhoiTaoGiaoDien();

            this.Load += async (s, e) => await TaiDuLieuPhimAsync();
            this.FormClosing += Bai04_FormClosing;
        }

        // =========================================================================
        // 1. DỰNG GIAO DIỆN HIỆN ĐẠI & CÂN ĐỐI (LAB 05 - PHIÊN BẢN 5)
        // =========================================================================
        private void KhoiTaoGiaoDien()
        {
            this.Text = "Quản Lý Phòng Vé (Phiên bản 5) - Beta Cinemas & Email Xác Nhận";
            this.Size = new Size(1340, 840);
            this.MinimumSize = new Size(1180, 760);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColorCanvasBg;
            this.Font = new Font("Segoe UI", 9.5F);
            this.DoubleBuffered = true;

            // --- HEADER ---
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = ColorDarkHeader,
                Padding = new Padding(18, 8, 18, 8)
            };

            var lblAppTitle = new Label
            {
                Text = "🎬  BETA CINEMAS — QUẢN LÝ PHÒNG VÉ (LAB 05 - V5)",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(18, 8),
                AutoSize = true
            };

            var lblAppSub = new Label
            {
                Text = "Crawl phim betacinemas.vn  •  Đặt nhiều vé gom 1 Email  •  Gửi vé HTML với Poster làm nền",
                Font = new Font("Segoe UI", 8.6F),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(20, 36),
                AutoSize = true
            };

            btnReloadWeb = TaoNutHeader("↻ Crawl lại từ Web", ColorAccentOrange, ColorAccentOrangeHover, 155);
            btnReloadWeb.Click += async (s, e) => await TaiDuLieuPhimAsync();

            btnXemJson = TaoNutHeader("📄 Xem movies.json", Color.FromArgb(51, 65, 85), Color.FromArgb(71, 85, 105), 150);
            btnXemJson.Click += BtnXemJson_Click;

            var flpHeaderRight = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 5, 0, 0),
                BackColor = Color.Transparent
            };
            btnReloadWeb.Margin = new Padding(0, 0, 8, 0);
            flpHeaderRight.Controls.Add(btnReloadWeb);
            flpHeaderRight.Controls.Add(btnXemJson);

            pnlHeader.Controls.Add(lblAppTitle);
            pnlHeader.Controls.Add(lblAppSub);
            pnlHeader.Controls.Add(flpHeaderRight);

            // --- THANH CẤU HÌNH SMTP (GMAIL SSL) ---
            var pnlSmtpStrip = new Panel
            {
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = ColorSmtpBar,
                Padding = new Padding(18, 7, 18, 7)
            };

            var flpSmtp = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            flpSmtp.Controls.Add(TaoLabelSmtp("SMTP:"));
            txtSmtpHost = TaoTextBoxSmtp("smtp.gmail.com", 130);
            flpSmtp.Controls.Add(txtSmtpHost);

            flpSmtp.Controls.Add(TaoLabelSmtp("Port:"));
            txtSmtpPort = TaoTextBoxSmtp("465", 48);
            flpSmtp.Controls.Add(txtSmtpPort);

            flpSmtp.Controls.Add(TaoLabelSmtp("Email rạp (Gmail):"));
            txtSenderEmail = TaoTextBoxSmtp("", 225, "vd: yourgmail@gmail.com");
            flpSmtp.Controls.Add(txtSenderEmail);

            flpSmtp.Controls.Add(TaoLabelSmtp("App Password (16 ký tự):"));
            txtAppPassword = TaoTextBoxSmtp("", 175, "xxxx xxxx xxxx xxxx");
            txtAppPassword.UseSystemPasswordChar = true;
            flpSmtp.Controls.Add(txtAppPassword);

            btnTestSmtp = new Button
            {
                Text = "⚡ Test SMTP",
                Size = new Size(106, 27),
                Margin = new Padding(8, 1, 0, 0),
                BackColor = ColorAccentBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.6F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTestSmtp.FlatAppearance.BorderSize = 0;
            btnTestSmtp.Click += async (s, e) => await TestSmtpAsync();
            flpSmtp.Controls.Add(btnTestSmtp);

            pnlSmtpStrip.Controls.Add(flpSmtp);

            // --- FOOTER ---
            var pnlFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.White,
                Padding = new Padding(16, 8, 16, 8)
            };
            pnlFooter.Paint += (s, e) =>
            {
                using var pen = new Pen(ColorBorderSoft, 1);
                e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
            };

            prgCrawl = new ProgressBar
            {
                Dock = DockStyle.Left,
                Width = 250,
                Minimum = 0,
                Maximum = 100,
                Style = ProgressBarStyle.Continuous
            };

            lblTrangThai = new Label
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14, 1, 0, 0),
                ForeColor = ColorTextPrimary,
                Font = new Font("Segoe UI", 9F),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Text = "Đang chuẩn bị trích xuất dữ liệu phim..."
            };

            pnlFooter.Controls.Add(lblTrangThai);
            pnlFooter.Controls.Add(prgCrawl);

            // --- MAIN 2-COLUMN LAYOUT ---
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(12, 10, 12, 10),
                BackColor = ColorCanvasBg
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            mainLayout.Controls.Add(TaoKhungDanhSachPhim(), 0, 0);
            mainLayout.Controls.Add(TaoKhungDatVe(), 1, 0);

            this.Controls.Add(mainLayout);
            this.Controls.Add(pnlSmtpStrip);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlFooter);
        }

        private static Label TaoLabelSmtp(string text) => new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = Color.FromArgb(226, 232, 240),
            Font = new Font("Segoe UI", 8.6F, FontStyle.Bold),
            Margin = new Padding(8, 6, 4, 0)
        };

        private static TextBox TaoTextBoxSmtp(string value, int width, string placeholder = "") => new TextBox
        {
            Text = value,
            Width = width,
            Font = new Font("Segoe UI", 8.8F),
            BackColor = Color.FromArgb(15, 23, 42),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = placeholder,
            Margin = new Padding(0, 2, 4, 0)
        };

        private Button TaoNutHeader(string text, Color bg, Color hover, int width)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, 36),
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = hover;
            return btn;
        }

        private Panel TaoKhungDanhSachPhim()
        {
            var container = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorCardBg,
                Margin = new Padding(0, 0, 8, 0),
                Padding = new Padding(14, 12, 14, 12)
            };
            container.Paint += VeVienMemPanel;

            var pnlTopBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 72,
                Padding = new Padding(0, 0, 0, 8),
                BackColor = ColorCardBg
            };

            var lblSectionTitle = new Label
            {
                Text = "PHIM ĐANG CHIẾU",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = ColorAccentOrange,
                Location = new Point(0, 0),
                AutoSize = true
            };

            lblSoLuongPhim = new Label
            {
                Text = "Nhấn vào Poster để xem chi tiết phim",
                Font = new Font("Segoe UI", 8.4F, FontStyle.Italic),
                ForeColor = ColorTextMuted,
                Location = new Point(162, 4),
                AutoSize = true
            };

            txtTimKiem = new TextBox
            {
                Dock = DockStyle.Bottom,
                Font = new Font("Segoe UI", 9.8F),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "🔍 Tìm kiếm tên phim hoặc thể loại..."
            };
            txtTimKiem.TextChanged += (s, e) => HienThiDanhSachPhim(txtTimKiem.Text);

            pnlTopBar.Controls.AddRange(new Control[] { lblSectionTitle, lblSoLuongPhim, txtTimKiem });

            flpMovies = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(8)
            };
            BatDoubleBuffered(flpMovies);
            flpMovies.SizeChanged += (s, e) => DieuChinhChieuRongCard();

            container.Controls.Add(flpMovies);
            container.Controls.Add(pnlTopBar);
            return container;
        }

        private Panel TaoKhungDatVe()
        {
            var container = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorCardBg,
                Margin = new Padding(2, 0, 0, 0),
                Padding = new Padding(16, 12, 16, 12)
            };
            container.Paint += VeVienMemPanel;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 9,
                BackColor = ColorCardBg
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 198F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var lblTitle = new Label
            {
                Text = "ĐẶT VÉ & GỬI XÁC NHẬN QUA EMAIL",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = ColorDarkHeader,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(lblTitle, 0, 0);

            var pnlSelectedBox = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 0, 4),
                BackColor = ColorCardSelected,
                Padding = new Padding(10, 5, 10, 5)
            };
            pnlSelectedBox.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(253, 186, 116), 1.5F);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlSelectedBox.Width - 1, pnlSelectedBox.Height - 1);
                using var bar = new SolidBrush(ColorAccentOrange);
                e.Graphics.FillRectangle(bar, 0, 0, 5, pnlSelectedBox.Height);
            };

            picSelectedPoster = new PictureBox
            {
                Location = new Point(12, 6),
                Size = new Size(44, 58),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = ColorDarkHeader
            };

            btnDoiPoster = new Button
            {
                Text = "🖼 Đổi Poster",
                Dock = DockStyle.Right,
                Width = 96,
                Margin = new Padding(6, 14, 0, 14),
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.4F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDoiPoster.FlatAppearance.BorderSize = 0;
            btnDoiPoster.Click += BtnDoiPoster_Click;

            var pnlMovieTexts = new Panel
            {
                Location = new Point(64, 6),
                Size = new Size(430, 58),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.Transparent
            };

            lblPhimDangChon = new Label
            {
                Text = "Chưa chọn phim (chọn 1 phim ở danh sách bên trái)",
                Font = new Font("Segoe UI", 10.2F, FontStyle.Bold),
                ForeColor = ColorAccentOrange,
                Dock = DockStyle.Top,
                Height = 24,
                AutoEllipsis = true
            };

            lblThongTinGia = new Label
            {
                Text = "Giá chuẩn: -- VNĐ  |  Vé vớt: 25% • Thường: 100% • VIP: 200%",
                Font = new Font("Segoe UI", 8.4F),
                ForeColor = ColorTextMuted,
                Dock = DockStyle.Bottom,
                Height = 22,
                AutoEllipsis = true
            };

            pnlMovieTexts.Controls.Add(lblPhimDangChon);
            pnlMovieTexts.Controls.Add(lblThongTinGia);
            pnlSelectedBox.Controls.Add(pnlMovieTexts);
            pnlSelectedBox.Controls.Add(picSelectedPoster);
            pnlSelectedBox.Controls.Add(btnDoiPoster);
            layout.Controls.Add(pnlSelectedBox, 0, 1);

            var pnlCustomerRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Margin = new Padding(0, 2, 0, 2)
            };
            pnlCustomerRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            pnlCustomerRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            pnlCustomerRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            pnlCustomerRow.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            pnlCustomerRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var lblKhach = new Label { Text = "Họ tên khách hàng (*):", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold), ForeColor = ColorTextPrimary };

            var pnlEmailHeader = new Panel { Dock = DockStyle.Fill, Margin = new Padding(8, 0, 0, 0) };
            var lblEmail = new Label { Text = "Email nhận vé (*):", AutoSize = true, Location = new Point(0, 0), Font = new Font("Segoe UI", 8.8F, FontStyle.Bold), ForeColor = ColorTextPrimary };
            lblEmailStatus = new Label { Text = "", Dock = DockStyle.Right, Width = 95, TextAlign = ContentAlignment.TopRight, Font = new Font("Segoe UI", 8F, FontStyle.Bold) };
            pnlEmailHeader.Controls.Add(lblEmail);
            pnlEmailHeader.Controls.Add(lblEmailStatus);

            var lblPhong = new Label { Text = "Phòng chiếu:", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold), ForeColor = ColorTextPrimary, Margin = new Padding(8, 0, 0, 0) };

            txtHoTenKhach = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F),
                PlaceholderText = "VD: Nguyễn Văn A"
            };

            txtEmailKhach = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(8, 3, 0, 0),
                Font = new Font("Segoe UI", 9.5F),
                PlaceholderText = "VD: khachhang@gmail.com"
            };
            txtEmailKhach.TextChanged += (s, e) => CapNhatTrangThaiEmailLive();

            cbbPhongChieu = new ComboBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(8, 3, 0, 0),
                Font = new Font("Segoe UI", 9.3F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbbPhongChieu.SelectedIndexChanged += (s, e) =>
            {
                _gheDangChon.Clear();
                CapNhatSoDoGhe();
                CapNhatTamTinh();
            };

            pnlCustomerRow.Controls.Add(lblKhach, 0, 0);
            pnlCustomerRow.Controls.Add(pnlEmailHeader, 1, 0);
            pnlCustomerRow.Controls.Add(lblPhong, 2, 0);
            pnlCustomerRow.Controls.Add(txtHoTenKhach, 0, 1);
            pnlCustomerRow.Controls.Add(txtEmailKhach, 1, 1);
            pnlCustomerRow.Controls.Add(cbbPhongChieu, 2, 1);
            layout.Controls.Add(pnlCustomerRow, 0, 2);

            var pnlSloganRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0, 2, 0, 2)
            };
            pnlSloganRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            pnlSloganRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            pnlSloganRow.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            pnlSloganRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var lblSloganPreset = new Label { Text = "Mẫu câu chúc của rạp:", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold), ForeColor = ColorTextPrimary };
            var lblSloganCustom = new Label { Text = "Nội dung Slogan / Lời chúc gửi kèm trong Email:", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold), ForeColor = ColorTextPrimary, Margin = new Padding(8, 0, 0, 0) };

            cbbSloganMau = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F)
            };
            cbbSloganMau.Items.AddRange(SloganPresets);
            cbbSloganMau.SelectedIndexChanged += (s, e) =>
            {
                if (cbbSloganMau.SelectedItem is string sText)
                    txtSlogan.Text = sText;
            };

            txtSlogan = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(8, 3, 0, 0),
                Font = new Font("Segoe UI", 9.2F),
                Text = SloganPresets[0]
            };
            cbbSloganMau.SelectedIndex = 0;

            pnlSloganRow.Controls.Add(lblSloganPreset, 0, 0);
            pnlSloganRow.Controls.Add(lblSloganCustom, 1, 0);
            pnlSloganRow.Controls.Add(cbbSloganMau, 0, 1);
            pnlSloganRow.Controls.Add(txtSlogan, 1, 1);
            layout.Controls.Add(pnlSloganRow, 0, 3);

            pnlSeatGrid = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 3, 0, 3),
                BackColor = Color.FromArgb(248, 250, 252)
            };
            pnlSeatGrid.Paint += VeVienMemPanel;
            KhoiTaoSoDo15Ghe();
            pnlSeatGrid.Resize += (s, e) => CanGiuaSoDoGhe();
            layout.Controls.Add(pnlSeatGrid, 0, 4);

            layout.Controls.Add(TaoChuThichMauGhe(), 0, 5);

            lblTamTinh = new Label
            {
                Text = "Ghế đang chọn: (chưa có)  |  Tạm tính: 0 VNĐ",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.6F, FontStyle.Bold),
                ForeColor = ColorDarkHeader,
                TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(lblTamTinh, 0, 6);

            var pnlActions = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 2, 0, 4)
            };
            pnlActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            pnlActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));

            btnXemTruocMail = new Button
            {
                Text = "👁 Xem trước Email",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 8, 0),
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.4F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnXemTruocMail.FlatAppearance.BorderSize = 0;
            btnXemTruocMail.Click += async (s, e) => await BtnXemTruocMail_Click();

            btnDatVe = new Button
            {
                Text = "🎟  ĐẶT VÉ & GỬI EMAIL XÁC NHẬN",
                Dock = DockStyle.Fill,
                BackColor = ColorAccentOrange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDatVe.FlatAppearance.BorderSize = 0;
            btnDatVe.FlatAppearance.MouseOverBackColor = ColorAccentOrangeHover;
            btnDatVe.Click += async (s, e) => await BtnDatVe_Click();

            pnlActions.Controls.Add(btnXemTruocMail, 0, 0);
            pnlActions.Controls.Add(btnDatVe, 1, 0);
            layout.Controls.Add(pnlActions, 0, 7);

            var pnlReceipt = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 2, 0, 0) };
            var pnlReceiptTop = new Panel { Dock = DockStyle.Top, Height = 24 };

            var lblBienLai = new Label
            {
                Text = "BIÊN LAI GIAO DỊCH & TRẠNG THÁI GỬI EMAIL",
                Dock = DockStyle.Left,
                AutoSize = true,
                Padding = new Padding(0, 3, 0, 0),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = ColorTextMuted
            };

            btnGuiLaiMail = new Button
            {
                Text = "↻ Gửi lại Email gần nhất",
                Dock = DockStyle.Right,
                Width = 165,
                Enabled = false,
                BackColor = ColorAccentBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGuiLaiMail.FlatAppearance.BorderSize = 0;
            btnGuiLaiMail.Click += async (s, e) => await GuiLaiEmailGanNhatAsync();

            pnlReceiptTop.Controls.Add(lblBienLai);
            pnlReceiptTop.Controls.Add(btnGuiLaiMail);

            rtbBienLai = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9F),
                ForeColor = ColorTextPrimary,
                Text = "Chưa có giao dịch nào.\nChọn phim, nhập họ tên + email khách hàng, chọn ghế và nhấn 'ĐẶT VÉ & GỬI EMAIL XÁC NHẬN'."
            };
            pnlReceipt.Controls.Add(rtbBienLai);
            pnlReceipt.Controls.Add(pnlReceiptTop);
            layout.Controls.Add(pnlReceipt, 0, 8);

            container.Controls.Add(layout);
            return container;
        }

        private void KhoiTaoSoDo15Ghe()
        {
            pnlSeatGrid.Controls.Clear();
            _seatButtons.Clear();

            pnlSeatInner = new Panel
            {
                Size = new Size(410, 182),
                BackColor = Color.Transparent
            };

            var lblManHinh = new Label
            {
                Text = "M À N   H Ì N H",
                Size = new Size(340, 22),
                Location = new Point(46, 6),
                BackColor = ColorDarkHeader,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlSeatInner.Controls.Add(lblManHinh);

            string[] rows = { "A", "B", "C" };
            int btnW = 60, btnH = 38, gapX = 10, gapY = 8;
            int startX = 46, startY = 38;

            for (int r = 0; r < rows.Length; r++)
            {
                var lblRow = new Label
                {
                    Text = rows[r],
                    Size = new Size(28, btnH),
                    Location = new Point(10, startY + r * (btnH + gapY)),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = ColorTextMuted,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                pnlSeatInner.Controls.Add(lblRow);

                for (int c = 1; c <= 5; c++)
                {
                    string seatCode = $"{rows[r]}{c}";
                    var btn = new Button
                    {
                        Text = seatCode,
                        Tag = seatCode,
                        Size = new Size(btnW, btnH),
                        Location = new Point(startX + (c - 1) * (btnW + gapX), startY + r * (btnH + gapY)),
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                        Cursor = Cursors.Hand
                    };
                    btn.FlatAppearance.BorderSize = 1;
                    btn.Click += SeatButton_Click;

                    string loai = SeatsVot.Contains(seatCode) ? "Vé vớt (25%)"
                                : SeatsVip.Contains(seatCode) ? "Vé VIP (200%)"
                                : "Vé thường (100%)";
                    _toolTip.SetToolTip(btn, $"Ghế {seatCode} — {loai}");

                    _seatButtons[seatCode] = btn;
                    pnlSeatInner.Controls.Add(btn);
                }
            }

            pnlSeatGrid.Controls.Add(pnlSeatInner);
            CanGiuaSoDoGhe();
            CapNhatSoDoGhe();
        }

        private void CanGiuaSoDoGhe()
        {
            if (pnlSeatInner == null || pnlSeatGrid == null) return;
            int x = Math.Max(0, (pnlSeatGrid.ClientSize.Width - pnlSeatInner.Width) / 2);
            int y = Math.Max(0, (pnlSeatGrid.ClientSize.Height - pnlSeatInner.Height) / 2);
            pnlSeatInner.Location = new Point(x, y);
        }

        private Panel TaoChuThichMauGhe()
        {
            var flp = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 2, 0, 0),
                BackColor = Color.Transparent
            };

            void AddItem(string text, Color bg, Color border)
            {
                var box = new Panel
                {
                    Size = new Size(13, 13),
                    BackColor = bg,
                    Margin = new Padding(0, 4, 4, 0)
                };
                box.Paint += (s, e) =>
                {
                    using var p = new Pen(border, 1);
                    e.Graphics.DrawRectangle(p, 0, 0, box.Width - 1, box.Height - 1);
                };

                var lbl = new Label
                {
                    Text = text,
                    AutoSize = true,
                    Font = new Font("Segoe UI", 8.2F),
                    ForeColor = ColorTextPrimary,
                    Margin = new Padding(0, 2, 12, 0)
                };
                flp.Controls.Add(box);
                flp.Controls.Add(lbl);
            }

            AddItem("Vé vớt (25%)", ColorSeatVot, ColorSeatVotBorder);
            AddItem("Thường (100%)", ColorSeatThuong, ColorSeatThuongBorder);
            AddItem("VIP (200%)", ColorSeatVip, ColorSeatVipBorder);
            AddItem("Đang chọn", ColorSeatSelected, ColorSeatSelected);
            AddItem("Đã bán", ColorSeatSold, ColorSeatSold);

            return flp;
        }

        // =========================================================================
        // 2. TẢI DỮ LIỆU & HIỂN THỊ MOVIE CARDS
        // =========================================================================
        private async Task TaiDuLieuPhimAsync()
        {
            _crawlCts?.Cancel();
            _crawlCts?.Dispose();
            _crawlCts = new CancellationTokenSource();

            btnReloadWeb.Enabled = false;
            prgCrawl.Value = 0;

            var progress = new Progress<CrawlProgress>(p =>
            {
                if (this.IsDisposed) return;
                prgCrawl.Value = Math.Clamp(p.Percent, 0, 100);
                lblTrangThai.Text = p.Status;
            });

            try
            {
                ScrapeResult result = await _scraper.ScrapeMoviesAsync(progress, _crawlCts.Token);
                if (this.IsDisposed) return;

                _allMovies = result.Movies;

                DonSachDanhSachCard();
                GiaiPhongPosterCache();

                foreach (var kv in result.Posters)
                {
                    _posterCache[kv.Key] = kv.Value;
                }

                lblTrangThai.Text = result.Message;
                HienThiDanhSachPhim(txtTimKiem.Text);

                if (_allMovies.Count > 0)
                {
                    Movie toSelect = (_selectedMovie != null)
                        ? _allMovies.FirstOrDefault(m => m.Id == _selectedMovie.Id) ?? _allMovies[0]
                        : _allMovies[0];
                    ChonPhim(toSelect);
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                if (!this.IsDisposed)
                {
                    lblTrangThai.Text = $"Lỗi tải dữ liệu: {ex.Message}";
                    MessageBox.Show($"Không thể tải danh sách phim:\n{ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!this.IsDisposed) btnReloadWeb.Enabled = true;
            }
        }

        private void HienThiDanhSachPhim(string keyword)
        {
            flpMovies.SuspendLayout();
            DonSachDanhSachCard();

            string kw = (keyword ?? string.Empty).Trim();
            var filtered = string.IsNullOrEmpty(kw)
                ? _allMovies
                : _allMovies.Where(m =>
                    m.Title.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    m.Genre.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

            lblSoLuongPhim.Text = $"({filtered.Count} phim • Nhấn Poster để xem chi tiết)";

            if (filtered.Count == 0)
            {
                flpMovies.Controls.Add(new Label
                {
                    Text = "Không tìm thấy bộ phim nào phù hợp với từ khóa.",
                    ForeColor = ColorTextMuted,
                    Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                    AutoSize = true,
                    Padding = new Padding(12)
                });
            }
            else
            {
                foreach (var movie in filtered)
                {
                    Panel card = TaoMovieCard(movie);
                    _movieCards[movie.Id] = card;
                    flpMovies.Controls.Add(card);
                }
            }

            DieuChinhChieuRongCard();
            CapNhatHighlightCard();
            flpMovies.ResumeLayout();
        }

        private Panel TaoMovieCard(Movie movie)
        {
            var card = new Panel
            {
                Height = 142,
                Width = Math.Max(380, flpMovies.ClientSize.Width - 34),
                BackColor = ColorCardBg,
                Margin = new Padding(0, 0, 0, 10),
                Padding = new Padding(10),
                Cursor = Cursors.Hand,
                Tag = movie
            };

            card.Paint += (s, e) =>
            {
                bool isSelected = _selectedMovie?.Id == movie.Id;
                Color borderColor = isSelected ? ColorAccentOrange : ColorBorderSoft;
                float borderWidth = isSelected ? 2F : 1F;
                using var pen = new Pen(borderColor, borderWidth);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            var picPoster = new PictureBox
            {
                Size = new Size(84, 118),
                Location = new Point(12, 12),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = ColorDarkHeader,
                Cursor = Cursors.Hand,
                Image = _posterCache.TryGetValue(movie.Id, out Image? img) ? img : null
            };
            _toolTip.SetToolTip(picPoster, "Nhấn để mở trang chi tiết phim");
            picPoster.Click += (s, e) => MoTrangChiTiet(movie);

            int infoX = 108;
            int infoW = card.Width - infoX - 14;

            var lblTitle = new Label
            {
                Text = movie.Title,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = ColorTextPrimary,
                Location = new Point(infoX, 10),
                Size = new Size(infoW, 25),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true
            };

            var lblGenre = new Label
            {
                Text = $"🎭 Thể loại: {movie.Genre}",
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = ColorTextMuted,
                Location = new Point(infoX, 37),
                Size = new Size(infoW, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true
            };

            var lblDuration = new Label
            {
                Text = $"⏱ {movie.Duration}   •   🚪 {string.Join(", ", movie.Rooms.Select(r => "P" + r))}",
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = ColorTextMuted,
                Location = new Point(infoX, 60),
                Size = new Size(infoW, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true
            };

            var lblPrice = new Label
            {
                Text = $"Giá chuẩn: {movie.StandardPrice.ToString("N0", ViCulture)} VNĐ",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = ColorAccentOrange,
                Location = new Point(infoX, 90),
                AutoSize = true
            };

            var lnkDetail = new LinkLabel
            {
                Text = "Chi tiết web ↗",
                Font = new Font("Segoe UI", 8.6F, FontStyle.Bold),
                LinkColor = ColorAccentBlue,
                ActiveLinkColor = ColorAccentOrange,
                AutoSize = true,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Location = new Point(card.Width - 100, 110)
            };
            lnkDetail.Click += (s, e) => MoTrangChiTiet(movie);

            card.Controls.AddRange(new Control[] { picPoster, lblTitle, lblGenre, lblDuration, lblPrice, lnkDetail });

            void OnCardClick(object? s, EventArgs e) => ChonPhim(movie);
            void OnHoverEnter(object? s, EventArgs e)
            {
                if (_selectedMovie?.Id != movie.Id) card.BackColor = ColorCardHover;
            }
            void OnHoverLeave(object? s, EventArgs e)
            {
                if (_selectedMovie?.Id != movie.Id) card.BackColor = ColorCardBg;
            }

            card.Click += OnCardClick;
            card.MouseEnter += OnHoverEnter;
            card.MouseLeave += OnHoverLeave;

            foreach (Control ctrl in new Control[] { lblTitle, lblGenre, lblDuration, lblPrice })
            {
                ctrl.Click += OnCardClick;
                ctrl.MouseEnter += OnHoverEnter;
                ctrl.MouseLeave += OnHoverLeave;
            }

            return card;
        }

        private void DieuChinhChieuRongCard()
        {
            int targetWidth = Math.Max(340, flpMovies.ClientSize.Width - 32);
            foreach (Control ctrl in flpMovies.Controls)
            {
                if (ctrl is Panel p) p.Width = targetWidth;
            }
        }

        private void CapNhatHighlightCard()
        {
            foreach (var kv in _movieCards)
            {
                bool isSelected = _selectedMovie?.Id == kv.Key;
                kv.Value.BackColor = isSelected ? ColorCardSelected : ColorCardBg;
                kv.Value.Invalidate();
            }
        }

        // =========================================================================
        // 3. NGHIỆP VỤ CHỌN PHIM, POSTER, GHẾ & ĐẶT VÉ GỬI EMAIL
        // =========================================================================
        private void ChonPhim(Movie movie)
        {
            _selectedMovie = movie;
            _gheDangChon.Clear();

            lblPhimDangChon.Text = $"🎬 {movie.Title}";
            lblThongTinGia.Text = $"Giá chuẩn: {movie.StandardPrice.ToString("N0", ViCulture)} VNĐ  |  Vé vớt: 25% • Thường: 100% • VIP: 200%";
            picSelectedPoster.Image = _posterCache.TryGetValue(movie.Id, out Image? img) ? img : null;

            cbbPhongChieu.Items.Clear();
            foreach (int room in movie.Rooms)
            {
                cbbPhongChieu.Items.Add($"Phòng {room}");
            }
            if (cbbPhongChieu.Items.Count > 0)
            {
                cbbPhongChieu.SelectedIndex = 0;
            }

            CapNhatHighlightCard();
            CapNhatSoDoGhe();
            CapNhatTamTinh();
        }

        private void BtnDoiPoster_Click(object? sender, EventArgs e)
        {
            if (_selectedMovie == null)
            {
                MessageBox.Show("Hãy chọn 1 bộ phim trước khi đổi Poster.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var ofd = new OpenFileDialog
            {
                Title = $"Chọn ảnh Poster mới cho phim \"{_selectedMovie.Title}\"",
                Filter = "Ảnh Poster (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"
            };
            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                using var temp = Image.FromFile(ofd.FileName);
                var newBmp = new Bitmap(temp);

                if (_posterCache.TryGetValue(_selectedMovie.Id, out Image? oldImg))
                {
                    oldImg.Dispose();
                }

                _selectedMovie.LocalPosterPath = ofd.FileName;
                _selectedMovie.PosterUrl = string.Empty;
                _posterCache[_selectedMovie.Id] = newBmp;
                picSelectedPoster.Image = newBmp;

                HienThiDanhSachPhim(txtTimKiem.Text);
                lblTrangThai.Text = $"Đã cập nhật Poster mới cho phim \"{_selectedMovie.Title}\".";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể đọc file ảnh: {ex.Message}", "Lỗi ảnh",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string LayKhoaPhongHienTai()
        {
            if (_selectedMovie == null || cbbPhongChieu.SelectedItem == null) return string.Empty;
            return $"{_selectedMovie.Id}_{cbbPhongChieu.SelectedItem}";
        }

        private void SeatButton_Click(object? sender, EventArgs e)
        {
            if (_isSendingMail) return;

            if (_selectedMovie == null)
            {
                MessageBox.Show("Vui lòng chọn một bộ phim trước khi chọn ghế.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (sender is not Button btn || btn.Tag is not string seatCode) return;

            string key = LayKhoaPhongHienTai();
            if (_gheDaBan.TryGetValue(key, out var soldSet) && soldSet.Contains(seatCode))
            {
                return;
            }

            if (!_gheDangChon.Add(seatCode))
            {
                _gheDangChon.Remove(seatCode);
            }

            CapNhatSoDoGhe();
            CapNhatTamTinh();
        }

        private void CapNhatSoDoGhe()
        {
            string key = LayKhoaPhongHienTai();
            _gheDaBan.TryGetValue(key, out var soldSet);

            foreach (var kv in _seatButtons)
            {
                string code = kv.Key;
                Button btn = kv.Value;

                bool isSold = soldSet != null && soldSet.Contains(code);
                bool isSelected = _gheDangChon.Contains(code);

                if (isSold)
                {
                    btn.Enabled = false;
                    btn.BackColor = ColorSeatSold;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = ColorSeatSold;
                }
                else if (isSelected)
                {
                    btn.Enabled = true;
                    btn.BackColor = ColorSeatSelected;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(21, 128, 61);
                }
                else if (SeatsVot.Contains(code))
                {
                    btn.Enabled = true;
                    btn.BackColor = ColorSeatVot;
                    btn.ForeColor = Color.FromArgb(30, 64, 175);
                    btn.FlatAppearance.BorderColor = ColorSeatVotBorder;
                }
                else if (SeatsVip.Contains(code))
                {
                    btn.Enabled = true;
                    btn.BackColor = ColorSeatVip;
                    btn.ForeColor = Color.FromArgb(146, 64, 14);
                    btn.FlatAppearance.BorderColor = ColorSeatVipBorder;
                }
                else
                {
                    btn.Enabled = true;
                    btn.BackColor = ColorSeatThuong;
                    btn.ForeColor = ColorTextPrimary;
                    btn.FlatAppearance.BorderColor = ColorSeatThuongBorder;
                }
            }
        }

        private decimal TinhGiaGhe(string seatCode, decimal standardPrice)
        {
            if (SeatsVot.Contains(seatCode)) return standardPrice * 0.25m;
            if (SeatsVip.Contains(seatCode)) return standardPrice * 2.0m;
            return standardPrice;
        }

        private string LayTenLoaiGhe(string seatCode)
        {
            if (SeatsVot.Contains(seatCode)) return "Vé vớt";
            if (SeatsVip.Contains(seatCode)) return "VIP";
            return "Thường";
        }

        private void CapNhatTamTinh()
        {
            if (_selectedMovie == null || _gheDangChon.Count == 0)
            {
                lblTamTinh.Text = "Ghế đang chọn: (chưa có)  |  Tạm tính: 0 VNĐ";
                return;
            }

            var orderedSeats = _gheDangChon.OrderBy(s => s).ToList();
            decimal total = orderedSeats.Sum(s => TinhGiaGhe(s, _selectedMovie.StandardPrice));
            lblTamTinh.Text = $"Ghế ({orderedSeats.Count} vé - gom 1 Email): {string.Join(", ", orderedSeats)}  |  Tổng: {total.ToString("N0", ViCulture)} VNĐ";
        }

        private void CapNhatTrangThaiEmailLive()
        {
            string val = txtEmailKhach.Text.Trim();
            if (string.IsNullOrEmpty(val))
            {
                lblEmailStatus.Text = string.Empty;
                return;
            }

            if (TicketEmailService.IsValidEmail(val))
            {
                lblEmailStatus.Text = "✓ Hợp lệ";
                lblEmailStatus.ForeColor = ColorAccentGreen;
            }
            else
            {
                lblEmailStatus.Text = "✕ Chưa đúng";
                lblEmailStatus.ForeColor = Color.FromArgb(220, 38, 38);
            }
        }

        private SmtpSettings DocCauHinhSmtp()
        {
            int.TryParse(txtSmtpPort.Text.Trim(), out int port);
            if (port <= 0) port = 465;

            return new SmtpSettings
            {
                Host = string.IsNullOrWhiteSpace(txtSmtpHost.Text) ? "smtp.gmail.com" : txtSmtpHost.Text.Trim(),
                Port = port,
                UseSsl = true,
                SenderName = "Beta Cinemas",
                SenderEmail = txtSenderEmail.Text.Trim(),
                AppPassword = txtAppPassword.Text.Trim()
            };
        }

        private TicketOrder TaoDonHangTuGiaoDien(string bookingCode)
        {
            var movie = _selectedMovie!;
            var orderedSeats = _gheDangChon.OrderBy(s => s).ToList();
            var details = orderedSeats.Select(code => new SeatOrderDetail
            {
                SeatCode = code,
                SeatType = LayTenLoaiGhe(code),
                Price = TinhGiaGhe(code, movie.StandardPrice)
            }).ToList();

            _posterCache.TryGetValue(movie.Id, out Image? posterImg);
            var (posterBytes, posterMime) = TicketEmailService.ExtractPosterBytes(
                posterImg,
                movie.LocalPosterPath,
                movie.Title);

            return new TicketOrder
            {
                BookingCode = bookingCode,
                CustomerName = string.IsNullOrWhiteSpace(txtHoTenKhach.Text) ? "Khách hàng Beta" : txtHoTenKhach.Text.Trim(),
                CustomerEmail = txtEmailKhach.Text.Trim(),
                MovieId = movie.Id,
                MovieTitle = movie.Title,
                MovieGenre = movie.Genre,
                MovieDuration = movie.Duration,
                PosterUrl = movie.PosterUrl,
                RoomName = cbbPhongChieu.SelectedItem?.ToString() ?? "Phòng 1",
                SeatDetails = details,
                TotalAmount = details.Sum(d => d.Price),
                CinemaSlogan = string.IsNullOrWhiteSpace(txtSlogan.Text) ? SloganPresets[0] : txtSlogan.Text.Trim(),
                BookingTime = DateTime.Now,
                PosterBytes = posterBytes,
                PosterMimeType = posterMime
            };
        }

        private async Task TestSmtpAsync()
        {
            btnTestSmtp.Enabled = false;
            btnTestSmtp.Text = "Đang thử...";
            lblTrangThai.Text = "Đang kiểm tra kết nối SMTP Server...";

            try
            {
                var (ok, msg) = await TicketEmailService.TestConnectionAsync(DocCauHinhSmtp());
                lblTrangThai.Text = msg;
                MessageBox.Show(msg, ok ? "SMTP Sẵn Sàng" : "Lỗi Kết Nối SMTP",
                    MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            finally
            {
                btnTestSmtp.Enabled = true;
                btnTestSmtp.Text = "⚡ Test SMTP";
            }
        }

        private async Task BtnXemTruocMail_Click()
        {
            if (_selectedMovie == null || _gheDangChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phim và ít nhất 1 ghế để xem trước giao diện Email vé.",
                    "Chưa đủ thông tin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var previewOrder = TaoDonHangTuGiaoDien("PREVIEW");
            string htmlPath = await TicketEmailService.ExportPreviewHtmlAsync(previewOrder);
            Process.Start(new ProcessStartInfo(htmlPath) { UseShellExecute = true });
        }

        private async Task BtnDatVe_Click()
        {
            if (_isSendingMail) return;

            if (_selectedMovie == null)
            {
                MessageBox.Show("Vui lòng chọn phim cần đặt vé!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string customerName = txtHoTenKhach.Text.Trim();
            if (string.IsNullOrWhiteSpace(customerName))
            {
                MessageBox.Show("Vui lòng nhập họ tên khách hàng!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTenKhach.Focus();
                return;
            }

            string customerEmail = txtEmailKhach.Text.Trim();
            if (!TicketEmailService.IsValidEmail(customerEmail))
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng Email của khách hàng (VD: tenban@gmail.com)!",
                    "Email không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmailKhach.Focus();
                return;
            }

            if (cbbPhongChieu.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn phòng chiếu!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_gheDangChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 chỗ ngồi trên sơ đồ!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var smtpSettings = DocCauHinhSmtp();
            if (!TicketEmailService.IsValidEmail(smtpSettings.SenderEmail) || string.IsNullOrWhiteSpace(smtpSettings.AppPassword))
            {
                MessageBox.Show(
                    "Vui lòng nhập Email rạp (Gmail) và Gmail App Password 16 ký tự ở thanh cấu hình phía trên để gửi vé cho khách!",
                    "Thiếu cấu hình SMTP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSenderEmail.Focus();
                return;
            }

            string bookingCode = $"BT{DateTime.Now:HHmmss}{Random.Shared.Next(10, 99)}";
            TicketOrder order = TaoDonHangTuGiaoDien(bookingCode);

            string key = LayKhoaPhongHienTai();
            if (!_gheDaBan.TryGetValue(key, out var soldSet))
            {
                soldSet = new HashSet<string>();
                _gheDaBan[key] = soldSet;
            }
            foreach (var item in order.SeatDetails)
            {
                soldSet.Add(item.SeatCode);
            }

            _lastOrder = order;
            _gheDangChon.Clear();
            CapNhatSoDoGhe();
            CapNhatTamTinh();

            DatTrangThaiDangGuiMail(true, $"Đang gửi 1 Email xác nhận ({order.SeatDetails.Count} ghế: {order.SeatListDisplay}) tới {order.CustomerEmail}...");
            CapNhatBienLai(order, "⏳ Đang kết nối SMTP và gửi Email xác nhận...");

            try
            {
                var (ok, mailMsg) = await TicketEmailService.SendTicketConfirmationAsync(smtpSettings, order);
                order.IsEmailSent = ok;
                order.EmailStatus = ok ? $"✓ Đã gửi 1 email tới {order.CustomerEmail}" : $"✕ Lỗi gửi mail: {mailMsg}";

                CapNhatBienLai(order, order.EmailStatus);
                lblTrangThai.Text = mailMsg;

                MessageBox.Show(
                    ok
                        ? $"Đặt vé & gửi Email thành công!\n\nMã vé: #{order.BookingCode}\nKhách hàng: {order.CustomerName}\nEmail nhận: {order.CustomerEmail}\nPhim: {order.MovieTitle} ({order.RoomName})\nDanh sách ghế ({order.SeatDetails.Count} vé): {order.SeatListDisplay}\nTổng tiền: {order.TotalAmount.ToString("N0", ViCulture)} VNĐ\n\n(Chỉ gửi duy nhất 1 Email bao gồm toàn bộ ghế đã đặt)"
                        : $"Đã giữ ghế cho mã vé #{order.BookingCode}, nhưng gửi Email thất bại:\n\n{mailMsg}\n\nBạn có thể kiểm tra lại App Password/mạng và bấm '↻ Gửi lại Email gần nhất'.",
                    ok ? "Đặt vé & Gửi Email thành công" : "Giữ ghế thành công — Lỗi gửi Email",
                    MessageBoxButtons.OK,
                    ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            finally
            {
                DatTrangThaiDangGuiMail(false, lblTrangThai.Text);
            }
        }

        private async Task GuiLaiEmailGanNhatAsync()
        {
            if (_isSendingMail || _lastOrder == null) return;

            DatTrangThaiDangGuiMail(true, $"Đang gửi lại Email cho mã vé #{_lastOrder.BookingCode}...");
            CapNhatBienLai(_lastOrder, "⏳ Đang gửi lại Email xác nhận...");

            try
            {
                var (ok, mailMsg) = await TicketEmailService.SendTicketConfirmationAsync(DocCauHinhSmtp(), _lastOrder);
                _lastOrder.IsEmailSent = ok;
                _lastOrder.EmailStatus = ok ? $"✓ Đã gửi lại thành công tới {_lastOrder.CustomerEmail}" : $"✕ Lỗi: {mailMsg}";

                CapNhatBienLai(_lastOrder, _lastOrder.EmailStatus);
                lblTrangThai.Text = mailMsg;

                MessageBox.Show(mailMsg, ok ? "Gửi lại thành công" : "Gửi lại thất bại",
                    MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            finally
            {
                DatTrangThaiDangGuiMail(false, lblTrangThai.Text);
            }
        }

        private void CapNhatBienLai(TicketOrder order, string emailStatusLine)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"============ BIÊN LAI ĐẶT VÉ BETA CINEMAS (#{order.BookingCode}) ============");
            sb.AppendLine($"Thời gian  : {order.BookingTime:dd/MM/yyyy HH:mm:ss}");
            sb.AppendLine($"Khách hàng : {order.CustomerName}");
            sb.AppendLine($"Email nhận : {order.CustomerEmail}");
            sb.AppendLine($"Phim       : {order.MovieTitle}");
            sb.AppendLine($"Phòng chiếu: {order.RoomName}");
            sb.AppendLine("------------------------------------------------------------------");

            foreach (var item in order.SeatDetails)
            {
                sb.AppendLine($"  • Ghế {item.SeatCode,-3} ({item.SeatType,-6}) : {item.Price.ToString("N0", ViCulture),12} VNĐ");
            }

            sb.AppendLine("------------------------------------------------------------------");
            sb.AppendLine($"TỔNG THANH TOÁN ({order.SeatDetails.Count} vé) : {order.TotalAmount.ToString("N0", ViCulture),12} VNĐ");
            sb.AppendLine($"Slogan rạp : {order.CinemaSlogan}");
            sb.AppendLine($"Trạng thái : {emailStatusLine}");
            sb.AppendLine("==================================================================");

            rtbBienLai.Text = sb.ToString();
        }

        private void DatTrangThaiDangGuiMail(bool sending, string statusText)
        {
            _isSendingMail = sending;
            btnDatVe.Enabled = !sending;
            btnGuiLaiMail.Enabled = !sending && _lastOrder != null;
            btnDatVe.Text = sending ? "⏳  ĐANG GỬI EMAIL XÁC NHẬN..." : "🎟  ĐẶT VÉ & GỬI EMAIL XÁC NHẬN";
            lblTrangThai.Text = statusText;
            Cursor = sending ? Cursors.WaitCursor : Cursors.Default;
        }

        // =========================================================================
        // 4. TIỆN ÍCH & DỌN DẸP TÀI NGUYÊN
        // =========================================================================
        private void BtnXemJson_Click(object? sender, EventArgs e)
        {
            if (!File.Exists(_scraper.JsonFilePath))
            {
                MessageBox.Show("Chưa tìm thấy file movies.json.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(_scraper.JsonFilePath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể mở file JSON:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MoTrangChiTiet(Movie movie)
        {
            if (string.IsNullOrWhiteSpace(movie.DetailUrl)) return;
            using var frmDetail = new FormChiTietPhim(movie.Title, movie.DetailUrl);
            frmDetail.ShowDialog(this);
        }

        private void VeVienMemPanel(object? sender, PaintEventArgs e)
        {
            if (sender is not Control ctrl) return;
            using var pen = new Pen(ColorBorderSoft, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, ctrl.Width - 1, ctrl.Height - 1);
        }

        private static void BatDoubleBuffered(Control control)
        {
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(control, true, null);
        }

        private void DonSachDanhSachCard()
        {
            foreach (Control ctrl in flpMovies.Controls)
            {
                ctrl.Dispose();
            }
            flpMovies.Controls.Clear();
            _movieCards.Clear();
        }

        private void GiaiPhongPosterCache()
        {
            foreach (var img in _posterCache.Values)
            {
                img.Dispose();
            }
            _posterCache.Clear();
        }

        private void Bai04_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _crawlCts?.Cancel();
            _crawlCts?.Dispose();
            _toolTip.Dispose();
            DonSachDanhSachCard();
            GiaiPhongPosterCache();
        }
    }

    // =============================================================================
    // 5. CÁC LỚP MODEL DỮ LIỆU
    // =============================================================================
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string DetailUrl { get; set; } = string.Empty;
        public string PosterUrl { get; set; } = string.Empty;
        public string Genre { get; set; } = "Đang cập nhật";
        public string Duration { get; set; } = "Đang cập nhật";
        public decimal StandardPrice { get; set; } = 65000m;
        public List<int> Rooms { get; set; } = new List<int> { 1, 2, 3 };

        [JsonIgnore]
        public string LocalPosterPath { get; set; } = string.Empty;
    }

    public class SeatOrderDetail
    {
        public string SeatCode { get; set; } = string.Empty;
        public string SeatType { get; set; } = "Thường";
        public decimal Price { get; set; }
    }

    public class TicketOrder
    {
        public string BookingCode { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public int MovieId { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public string MovieGenre { get; set; } = string.Empty;
        public string MovieDuration { get; set; } = string.Empty;
        public string PosterUrl { get; set; } = string.Empty;
        public string RoomName { get; set; } = string.Empty;
        public List<SeatOrderDetail> SeatDetails { get; set; } = new List<SeatOrderDetail>();
        public decimal TotalAmount { get; set; }
        public string CinemaSlogan { get; set; } = string.Empty;
        public DateTime BookingTime { get; set; } = DateTime.Now;

        public byte[] PosterBytes { get; set; } = Array.Empty<byte>();
        public string PosterMimeType { get; set; } = "image/jpeg";

        public bool IsEmailSent { get; set; }
        public string EmailStatus { get; set; } = "Chờ gửi";

        public string SeatListDisplay => string.Join(", ", SeatDetails.Select(s => s.SeatCode));
    }

    public class SmtpSettings
    {
        public string Host { get; set; } = "smtp.gmail.com";
        public int Port { get; set; } = 465;
        public bool UseSsl { get; set; } = true;
        public string SenderName { get; set; } = "Beta Cinemas";
        public string SenderEmail { get; set; } = string.Empty;
        public string AppPassword { get; set; } = string.Empty;
    }

    public readonly struct CrawlProgress
    {
        public int Percent { get; }
        public string Status { get; }

        public CrawlProgress(int percent, string status)
        {
            Percent = Math.Clamp(percent, 0, 100);
            Status = status;
        }
    }

    public class ScrapeResult
    {
        public List<Movie> Movies { get; set; } = new List<Movie>();
        public Dictionary<int, Image> Posters { get; set; } = new Dictionary<int, Image>();
        public bool UsedFallback { get; set; }
        public string Message { get; set; } = string.Empty;
        public string JsonFilePath { get; set; } = string.Empty;
    }
}