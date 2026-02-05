USE [master]
GO

-- 1. XÓA DATABASE CŨ NẾU TỒN TẠI (ĐỂ TRÁNH LỖI DUPLICATE)
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QuanLyRapPhim')
BEGIN
    -- Ngắt kết nối các user đang dùng database để xóa sạch
    ALTER DATABASE [QuanLyRapPhim] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [QuanLyRapPhim];
END
GO

-- 2. TẠO DATABASE MỚI (Dùng đường dẫn mặc định của SQL Server để tránh lỗi Path)
CREATE DATABASE [QuanLyRapPhim]
GO

USE [QuanLyRapPhim]
GO

/****** 3. TẠO CÁC BẢNG (TABLES) ******/

-- Bảng TheLoai
CREATE TABLE [dbo].[TheLoai](
	[MaTheLoai] [int] IDENTITY(1,1) NOT NULL,
	[TenTheLoai] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED ([MaTheLoai] ASC)
)
GO

-- Bảng Phim
CREATE TABLE [dbo].[Phim](
	[MaPhim] [int] IDENTITY(1,1) NOT NULL,
	[TenPhim] [nvarchar](200) NOT NULL,
	[MoTa] [nvarchar](max) NULL,
	[ThoiLuong] [int] NULL,
	[MaTheLoai] [int] NULL,
	[Poster] [varbinary](max) NULL,
PRIMARY KEY CLUSTERED ([MaPhim] ASC)
)
GO

-- Bảng PhongChieu
CREATE TABLE [dbo].[PhongChieu](
	[MaPhong] [int] IDENTITY(1,1) NOT NULL,
	[TenPhong] [nvarchar](50) NULL,
	[SoHang] [int] NULL,
	[SoCot] [int] NULL,
PRIMARY KEY CLUSTERED ([MaPhong] ASC)
)
GO

-- Bảng LichChieu
CREATE TABLE [dbo].[LichChieu](
	[MaLichChieu] [int] IDENTITY(1,1) NOT NULL,
	[MaPhim] [int] NULL,
	[MaPhong] [int] NULL,
	[ThoiGianChieu] [datetime] NULL,
	[GiaVe] [decimal](18, 2) NULL,
PRIMARY KEY CLUSTERED ([MaLichChieu] ASC)
)
GO

-- Bảng KhachHang
CREATE TABLE [dbo].[KhachHang](
	[MaKH] [int] IDENTITY(1,1) NOT NULL,
	[HoTen] [nvarchar](100) NOT NULL,
	[SDT] [varchar](20) NOT NULL,
	[DiemTichLuy] [int] DEFAULT 0,
PRIMARY KEY CLUSTERED ([MaKH] ASC)
)
GO

-- Bảng NhanVien
CREATE TABLE [dbo].[NhanVien](
	[MaNV] [int] IDENTITY(1,1) NOT NULL,
	[HoTen] [nvarchar](100) NOT NULL,
	[TaiKhoan] [varchar](50) NOT NULL,
	[MatKhau] [varchar](100) NOT NULL,
	[LoaiNV] [int] DEFAULT 2, -- 1: Admin, 2: Staff
PRIMARY KEY CLUSTERED ([MaNV] ASC)
)
GO

-- Bảng HoaDon
CREATE TABLE [dbo].[HoaDon](
	[MaHD] [varchar](50) NOT NULL,
	[NgayTao] [datetime] DEFAULT GETDATE(),
	[MaNV] [int] NULL,
	[MaKH] [int] NULL,
	[TongTien] [decimal](18, 2) DEFAULT 0,
PRIMARY KEY CLUSTERED ([MaHD] ASC)
)
GO

-- Bảng Ve
CREATE TABLE [dbo].[Ve](
	[MaVe] [int] IDENTITY(1,1) NOT NULL,
	[MaLichChieu] [int] NULL,
	[MaGhe] [varchar](10) NULL,
	[TrangThai] [int] DEFAULT 0, -- 1: Đã bán
	[NgayBan] [datetime] DEFAULT GETDATE(),
	[MaHD] [varchar](50) NULL,
PRIMARY KEY CLUSTERED ([MaVe] ASC)
)
GO

/****** 4. TẠO KHÓA NGOẠI (FOREIGN KEYS) ******/

ALTER TABLE [dbo].[Phim]  WITH CHECK ADD FOREIGN KEY([MaTheLoai]) REFERENCES [dbo].[TheLoai] ([MaTheLoai])
GO
ALTER TABLE [dbo].[LichChieu]  WITH CHECK ADD FOREIGN KEY([MaPhim]) REFERENCES [dbo].[Phim] ([MaPhim])
GO
ALTER TABLE [dbo].[LichChieu]  WITH CHECK ADD FOREIGN KEY([MaPhong]) REFERENCES [dbo].[PhongChieu] ([MaPhong])
GO
ALTER TABLE [dbo].[HoaDon]  WITH CHECK ADD FOREIGN KEY([MaKH]) REFERENCES [dbo].[KhachHang] ([MaKH])
GO
ALTER TABLE [dbo].[HoaDon]  WITH CHECK ADD FOREIGN KEY([MaNV]) REFERENCES [dbo].[NhanVien] ([MaNV])
GO
ALTER TABLE [dbo].[Ve]  WITH CHECK ADD FOREIGN KEY([MaLichChieu]) REFERENCES [dbo].[LichChieu] ([MaLichChieu])
GO
ALTER TABLE [dbo].[Ve]  WITH CHECK ADD CONSTRAINT [FK_Ve_HoaDon] FOREIGN KEY([MaHD]) REFERENCES [dbo].[HoaDon] ([MaHD])
GO

/****** 5. INSERT DỮ LIỆU MẪU ******/

-- TheLoai
SET IDENTITY_INSERT [dbo].[TheLoai] ON 
INSERT [dbo].[TheLoai] ([MaTheLoai], [TenTheLoai]) VALUES (1, N'Hành động'), (2, N'Hoạt hình'), (3, N'Tình cảm'), (4, N'Kinh dị'), (5, N'Khoa học viễn tưởng')
SET IDENTITY_INSERT [dbo].[TheLoai] OFF
GO

-- PhongChieu
SET IDENTITY_INSERT [dbo].[PhongChieu] ON 
INSERT [dbo].[PhongChieu] ([MaPhong], [TenPhong], [SoHang], [SoCot]) VALUES (1, N'Phòng 01 - IMAX', 10, 12)
INSERT [dbo].[PhongChieu] ([MaPhong], [TenPhong], [SoHang], [SoCot]) VALUES (2, N'Phòng 02 - Standard', 8, 10)
INSERT [dbo].[PhongChieu] ([MaPhong], [TenPhong], [SoHang], [SoCot]) VALUES (3, N'Phòng 03 - VIP Gold Class', 5, 6)
SET IDENTITY_INSERT [dbo].[PhongChieu] OFF
GO

-- Phim
SET IDENTITY_INSERT [dbo].[Phim] ON 
INSERT [dbo].[Phim] ([MaPhim], [TenPhim], [MoTa], [ThoiLuong], [MaTheLoai]) VALUES (1, N'Mai', N'Phim tâm lý tình cảm Việt Nam', 120, 3)
INSERT [dbo].[Phim] ([MaPhim], [TenPhim], [MoTa], [ThoiLuong], [MaTheLoai]) VALUES (2, N'Kung Fu Panda 4', N'Hành trình mới của chú gấu Po', 94, 2)
INSERT [dbo].[Phim] ([MaPhim], [TenPhim], [MoTa], [ThoiLuong], [MaTheLoai]) VALUES (3, N'Godzilla x Kong', N'Đế chế mới trỗi dậy', 115, 1)
SET IDENTITY_INSERT [dbo].[Phim] OFF
GO

-- NhanVien
SET IDENTITY_INSERT [dbo].[NhanVien] ON 
INSERT [dbo].[NhanVien] ([MaNV], [HoTen], [TaiKhoan], [MatKhau], [LoaiNV]) VALUES (1, N'Nguyễn Văn Quản Lý', N'admin', N'123', 1)
INSERT [dbo].[NhanVien] ([MaNV], [HoTen], [TaiKhoan], [MatKhau], [LoaiNV]) VALUES (2, N'Trần Thị Bán Vé', N'nv1', N'123', 2)
SET IDENTITY_INSERT [dbo].[NhanVien] OFF
GO

-- KhachHang
SET IDENTITY_INSERT [dbo].[KhachHang] ON 
INSERT [dbo].[KhachHang] ([MaKH], [HoTen], [SDT], [DiemTichLuy]) VALUES (1, N'Khách Vãng Lai', N'0000000000', 0)
INSERT [dbo].[KhachHang] ([MaKH], [HoTen], [SDT], [DiemTichLuy]) VALUES (2, N'Nguyễn Hoàng Hải', N'0912345678', 50)
INSERT [dbo].[KhachHang] ([MaKH], [HoTen], [SDT], [DiemTichLuy]) VALUES (3, N'Lê Minh Anh', N'0987654321', 100)
SET IDENTITY_INSERT [dbo].[KhachHang] OFF
GO

-- LichChieu
SET IDENTITY_INSERT [dbo].[LichChieu] ON 
-- Lưu ý: Sử dụng ngày động (GETDATE) để luôn thấy lịch chiếu khi chạy app
DECLARE @Today DATE = GETDATE();
INSERT [dbo].[LichChieu] ([MaLichChieu], [MaPhim], [MaPhong], [ThoiGianChieu], [GiaVe]) VALUES (1, 1, 1, CAST(@Today AS DATETIME) + '18:00:00', 90000)
INSERT [dbo].[LichChieu] ([MaLichChieu], [MaPhim], [MaPhong], [ThoiGianChieu], [GiaVe]) VALUES (2, 1, 1, CAST(@Today AS DATETIME) + '20:30:00', 100000)
INSERT [dbo].[LichChieu] ([MaLichChieu], [MaPhim], [MaPhong], [ThoiGianChieu], [GiaVe]) VALUES (3, 2, 2, CAST(@Today AS DATETIME) + '17:00:00', 80000)
INSERT [dbo].[LichChieu] ([MaLichChieu], [MaPhim], [MaPhong], [ThoiGianChieu], [GiaVe]) VALUES (4, 2, 2, CAST(@Today AS DATETIME) + '19:00:00', 85000)
INSERT [dbo].[LichChieu] ([MaLichChieu], [MaPhim], [MaPhong], [ThoiGianChieu], [GiaVe]) VALUES (5, 3, 1, CAST(@Today AS DATETIME) + '22:45:00', 110000)
SET IDENTITY_INSERT [dbo].[LichChieu] OFF
GO

-- Ve (Dữ liệu test)
SET IDENTITY_INSERT [dbo].[Ve] ON 
INSERT [dbo].[Ve] ([MaVe], [MaLichChieu], [MaGhe], [TrangThai], [NgayBan]) VALUES (1002, 1, N'A1', 1, GETDATE())
INSERT [dbo].[Ve] ([MaVe], [MaLichChieu], [MaGhe], [TrangThai], [NgayBan]) VALUES (1003, 1, N'A2', 1, GETDATE())
INSERT [dbo].[Ve] ([MaVe], [MaLichChieu], [MaGhe], [TrangThai], [NgayBan]) VALUES (1004, 1, N'B5', 1, GETDATE())
SET IDENTITY_INSERT [dbo].[Ve] OFF
GO

PRINT N'Cài đặt Database thành công!';
