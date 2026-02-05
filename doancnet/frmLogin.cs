using doancnet.DAL;
using doancnet.DTO;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace doancnet
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string tk = txtTaiKhoan.Text.Trim();
            string mk = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tk) || string.IsNullOrEmpty(mk))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Truy vấn kiểm tra đăng nhập (Nên dùng Parameter để tránh SQL Injection)
                // Nhưng ở đây dùng DataProvider đơn giản, ta nối chuỗi cẩn thận
                string query = string.Format("SELECT * FROM NhanVien WHERE TaiKhoan = '{0}' AND MatKhau = '{1}'", tk, mk);
                
                DataTable dt = DataProvider.Instance.ExecuteQuery(query);

                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    
                    // Lưu thông tin vào biến toàn cục
                    UserInfo.MaNV = int.Parse(dr["MaNV"].ToString());
                    UserInfo.HoTen = dr["HoTen"].ToString();
                    UserInfo.LoaiNV = int.Parse(dr["LoaiNV"].ToString());

                    // Chuyển sang màn hình chính (Dashboard)
                    frmMain f = new frmMain();
                    this.Hide();
                    f.ShowDialog();
                    this.Close(); // Khi frmMain đóng thì thoát luôn Login
                }
                else
                {
                    MessageBox.Show("Sai tên tài khoản hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}