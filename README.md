# LAB05 - Sending & Receiving Email in C#

## Danh sách bài tập

| Thư mục | Form chính | Nội dung |
| --- | --- | --- |
| `Bai01` | `LAB05.Bai01.Bai01` | Viết ứng dụng cho phép gửi mail (SMTP) |
| `Bai02` | `LAB05.Bai02.Bai02` | Viết ứng dụng cho phép đọc mail (IMAP) |
| `Bai03` | `LAB05.Bai03.Bai03` | Viết ứng dụng cho phép đọc mail (POP3) |
| `Bai04` | `LAB05.Bai04.Bai04` | Quản lý phòng vé (phiên bản số 5 - gửi email xác nhận vé) |
| `Bai05` | `LAB05.Bai05.Bai05` | Hôm nay ăn gì? (phiên bản số 5 - đóng góp món ăn qua email) |
| `Bai06` | `LAB05.Bai06.Bai06` | Viết ứng dụng Email Client |

## Quy định chung

* **Quy trình làm việc trên Git:**
  * Mỗi thành viên tạo một nhánh riêng cho bài của mình từ nhánh chính `master` (ví dụ: `feat/bai01`, `feat/bai02`, ..., `feat/bai06`), không push trực tiếp lên nhánh chính.
  * Trước khi bắt đầu viết code, bắt buộc kéo code mới nhất về bằng lệnh:
    ```powershell
    git pull origin master
    ```
  * Sau khi hoàn thành và kiểm tra không còn lỗi biên dịch, push nhánh lên repo và tạo Pull Request để nhóm trưởng review và merge.

* **Quy ước thư mục và cấu trúc Form:**
  * Không chỉnh sửa file `DashBoard.cs`, `DashBoard.Designer.cs` và `Program.cs` (các nút mở bài đã được kết nối sẵn).
  * Mỗi thành viên làm bài trong thư mục tương ứng tại thư mục gốc của project (`Bai01`, `Bai02`, ..., `Bai06`).
  * Giữ đúng tên Form chính (`Bai01`..`Bai06`) và `namespace LAB05.Bai0X` trong thư mục bài tương ứng để liên kết thông với `DashBoard.cs` và tránh xung đột tên class giữa các bài.
  * Nếu bài có thêm Form phụ hoặc class hỗ trợ, đặt toàn bộ trong thư mục `Bai0X` của bài đó với cùng `namespace LAB05.Bai0X`.
  * **Lưu ý bảo mật:** Không commit mật khẩu tài khoản Gmail / App Password thật lên GitHub.
