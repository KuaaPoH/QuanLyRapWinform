# NHẬT KÝ TIẾN TRÌNH PHÁT TRIỂN ĐỒ ÁN
**Đề tài:** Quản lý Rạp chiếu phim (Cinema Management)
**Công nghệ:** C# WinForms (.NET Framework 4.7.2), SQL Server, Visual Studio 2022.

---

## Giai đoạn 1: Khởi tạo và Thiết kế (Đã hoàn thành)
- [x] **Thiết kế Cơ sở dữ liệu (SQL Server):**
  - Tạo Database `QuanLyRapPhim`.
  - Tạo các bảng: `TheLoai`, `Phim`, `PhongChieu`, `LichChieu`, `Ve`.
  - Thiết lập khóa chính (PK) và khóa ngoại (FK) chuẩn hóa.
- [x] **Thiết lập kiến trúc dự án:**
  - Tạo cấu trúc thư mục theo mô hình 3 lớp: `DAL` (Data Access), `GUI` (Interface), `DTO` (Data Transfer).
- [x] **Xây dựng lớp kết nối (DAL):**
  - Tạo class `DataProvider` sử dụng Singleton Pattern.
  - Viết hàm `ExecuteQuery` (Lấy dữ liệu) và `ExecuteNonQuery` (Thêm/Sửa/Xóa).

## Giai đoạn 2: Chức năng Bán vé & Giao diện động (Đã hoàn thành)
- [x] **Tạo giao diện Bán vé (`frmBanVe`):**
  - Sử dụng `FlowLayoutPanel` để chứa danh sách ghế.
  - **Cập nhật 05/02/2026:** Nâng cấp giao diện Dark Mode phong cách Lotte Cinema.
  - **Cập nhật 05/02/2026:** Thêm nhãn hàng (A, B, C...) và lối đi giữa các cột.
  - **Cập nhật 05/02/2026:** Tối ưu kích thước hiển thị, thanh màn hình và nút điều hướng "Quay lại".
- [x] **Thuật toán xử lý Ghế (Quan trọng):**
  - Viết hàm `LoadGhe()`: Tự động sinh Button dựa trên số hàng/cột trong Database.
  - **Logic màu sắc mới:** 
    - Ghế đã bán: Xám đậm (#404040).
    - Ghế VIP: Đỏ (#E42F2F).
    - Ghế Thường: Tím (#552E8C).
    - Ghế Đang chọn: Hồng neon (#D633D6).
- [x] **Chức năng Thanh toán & Lưu vé:**
  - Hoàn thiện logic lưu thông tin vé vào SQL Server.
  - Xử lý xác nhận thanh toán và cập nhật lại giao diện.

## Giai đoạn 3: Các tính năng cốt lõi tiếp theo (Đang thực hiện)
- [ ] **Chức năng Chọn Phim & Lịch Chiếu:**
  - Thiết kế Form danh sách phim (sử dụng `CardView` hoặc `ListView` có ảnh poster).
  - Tự động lọc lịch chiếu theo ngày và theo phim đã chọn.
- [ ] **Quản lý Nhân sự & Đăng nhập:**
  - Chức năng đăng nhập phân quyền (Admin và Nhân viên bán vé).
  - Mã hóa mật khẩu để đảm bảo bảo mật.

## Giai đoạn 4: Nâng cao & Hoàn thiện (Tạo ấn tượng mạnh)
- [x] **Giao diện Hiện đại (Modern UI):**
  - Tích hợp thư viện **Guna.UI2**: Áp dụng cho `frmMain` (Dashboard) và `frmBanVe` (Sơ đồ ghế).
  - Sử dụng `Guna2Button`, `Guna2Panel`, `Guna2Transition` để tăng trải nghiệm người dùng.
- [ ] **Tích hợp Mã QR (QR Code):**
  - Tự động tạo mã QR chứa thông tin vé (Phim, Ghế, Giờ chiếu) khi thanh toán xong.
  - Hiển thị QR Code lên màn hình hoặc in ra vé.
- [ ] **Thống kê & Báo cáo (Dashboard):**
  - Sử dụng thư viện **LiveCharts** hoặc **ChartWinForm** để vẽ biểu đồ doanh thu theo tháng.
  - Thống kê top các phim có doanh thu cao nhất.
- [ ] **Xuất hóa đơn (Reporting):**
  - Xuất thông tin vé ra file **PDF** hoặc **Excel** chuyên nghiệp bằng thư viện `iTextSharp` hoặc `ClosedXML`.
- [ ] **Thông báo thông minh:**
  - Gửi email xác nhận đặt vé thành công cho khách hàng (Sử dụng `SmtpClient`).