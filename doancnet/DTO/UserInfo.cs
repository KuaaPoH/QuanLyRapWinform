namespace doancnet.DTO
{
    // Class tĩnh dùng để lưu thông tin người dùng đang đăng nhập
    public static class UserInfo
    {
        public static int MaNV { get; set; }
        public static string HoTen { get; set; }
        public static int LoaiNV { get; set; } // 1: Admin, 2: Nhân viên
    }
}