using doancnet.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace doancnet
{
    public partial class frmQuanLyPhim : Form
    {
        byte[] posterData = null; // Lưu dữ liệu ảnh tạm thời

        public frmQuanLyPhim()
        {
            InitializeComponent();
            LoadTheLoai();
            LoadPhim();
        }

        private void LoadTheLoai()
        {
            string query = "SELECT * FROM TheLoai";
            DataTable dt = DataProvider.Instance.ExecuteQuery(query);
            cboTheLoai.DataSource = dt;
            cboTheLoai.DisplayMember = "TenTheLoai";
            cboTheLoai.ValueMember = "MaTheLoai";
        }

        private void LoadPhim()
        {
            string query = "SELECT p.MaPhim, p.TenPhim, p.ThoiLuong, t.TenTheLoai FROM Phim p, TheLoai t WHERE p.MaTheLoai = t.MaTheLoai";
            dgvPhim.DataSource = DataProvider.Instance.ExecuteQuery(query);
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (open.ShowDialog() == DialogResult.OK)
            {
                picPoster.Image = Image.FromFile(open.FileName);
                // Chuyển ảnh sang byte[]
                using (MemoryStream ms = new MemoryStream())
                {
                    picPoster.Image.Save(ms, picPoster.Image.RawFormat);
                    posterData = ms.ToArray();
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenPhim.Text) || posterData == null)
            {
                MessageBox.Show("Vui lòng nhập tên và chọn ảnh!");
                return;
            }

            try
            {
                // Dùng Parameter để lưu ảnh (Binary)
                string query = "INSERT INTO Phim (TenPhim, ThoiLuong, MaTheLoai, Poster) VALUES (@ten, @tl, @mtl, @img)";
                
                // Lưu ý: DataProvider cần hỗ trợ Parameter chuẩn (như tôi đã sửa ở các bước trước)
                // Nếu DataProvider chưa hỗ trợ object[] mapping sang SqlParameter chuẩn, ta phải dùng cách thủ công hơn ở đây.
                // Để an toàn, tôi sẽ viết code ADO.NET trực tiếp ở đây cho chắc ăn.
                
                using (SqlConnection conn = new SqlConnection(@"Data Source=.;Initial Catalog=QuanLyRapPhim;Integrated Security=True"))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ten", txtTenPhim.Text);
                    cmd.Parameters.AddWithValue("@tl", txtThoiLuong.Text);
                    cmd.Parameters.AddWithValue("@mtl", cboTheLoai.SelectedValue);
                    cmd.Parameters.AddWithValue("@img", posterData);
                    
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Thêm thành công!");
                LoadPhim();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvPhim.SelectedRows.Count > 0)
            {
                int id = int.Parse(dgvPhim.SelectedRows[0].Cells["MaPhim"].Value.ToString());
                string query = "DELETE FROM Phim WHERE MaPhim = " + id;
                DataProvider.Instance.ExecuteNonQuery(query);
                LoadPhim();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
             // Logic sửa tương tự thêm, cần lấy ID từ grid
             MessageBox.Show("Chức năng Sửa đang cập nhật...");
        }

        private void dgvPhim_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Load lại thông tin lên textbox khi click vào bảng
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPhim.Rows[e.RowIndex];
                txtTenPhim.Text = row.Cells["TenPhim"].Value.ToString();
                txtThoiLuong.Text = row.Cells["ThoiLuong"].Value.ToString();
                // Load ảnh từ DB lên PicBox nếu cần (Làm sau)
            }
        }
    }
}