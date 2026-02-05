using doancnet.DAL;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace doancnet
{
    public partial class frmChonSuatChieu : Form
    {
        public frmChonSuatChieu()
        {
            InitializeComponent();
            ConfigureGrid();
            LoadPhim();
        }

        private void ConfigureGrid()
        {
            // Cấu hình DataGridView
            dgvLichChieu.AutoGenerateColumns = true; 
            dgvLichChieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichChieu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLichChieu.MultiSelect = false;
            dgvLichChieu.ReadOnly = true;
            dgvLichChieu.AllowUserToAddRows = false;
            
            // Xử lý bo tròn góc cho Panel chứa Grid
            pnlGridWrapper.Paint += (s, e) => 
            {
                using (GraphicsPath path = new GraphicsPath())
                {
                    int radius = 20; // Độ bo tròn
                    Rectangle rect = pnlGridWrapper.ClientRectangle;
                    path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                    path.AddArc(rect.Width - radius, rect.Y, radius, radius, 270, 90);
                    path.AddArc(rect.Width - radius, rect.Height - radius, radius, radius, 0, 90);
                    path.AddArc(rect.X, rect.Height - radius, radius, radius, 90, 90);
                    path.CloseFigure();
                    pnlGridWrapper.Region = new Region(path);
                }
            };
        }

        private void LoadPhim()
        {
            try
            {
                cboPhim.SelectedIndexChanged -= cboPhim_SelectedIndexChanged;

                string query = "SELECT MaPhim, TenPhim FROM Phim";
                DataTable dt = DataProvider.Instance.ExecuteQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    cboPhim.DataSource = dt;
                    cboPhim.DisplayMember = "TenPhim";
                    cboPhim.ValueMember = "MaPhim";
                    cboPhim.SelectedIndex = 0;
                }

                cboPhim.SelectedIndexChanged += cboPhim_SelectedIndexChanged;
                LoadLichChieu();
                LoadPoster();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách Phim: " + ex.Message);
            }
        }

        private int GetSelectedPhimID()
        {
            if (cboPhim.Items.Count == 0 || cboPhim.SelectedValue == null) return -1;

            object val = cboPhim.SelectedValue;
            int id = -1;

            if (val is int) id = (int)val;
            else if (val is DataRowView drv) int.TryParse(drv["MaPhim"].ToString(), out id);
            else int.TryParse(val.ToString(), out id);

            return id;
        }

        private void LoadPoster()
        {
            int maPhim = GetSelectedPhimID();
            if (maPhim == -1) 
            {
                picPoster.Image = null;
                return;
            }

            try
            {
                string query = "SELECT Poster FROM Phim WHERE MaPhim = " + maPhim;
                DataTable dt = DataProvider.Instance.ExecuteQuery(query);

                if (dt.Rows.Count > 0 && dt.Rows[0]["Poster"] != DBNull.Value)
                {
                    byte[] imgData = (byte[])dt.Rows[0]["Poster"];
                    using (System.IO.MemoryStream ms = new System.IO.MemoryStream(imgData))
                    {
                        picPoster.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    picPoster.Image = null;
                }
            }
            catch
            {
                picPoster.Image = null;
            }
        }

        private void LoadLichChieu()
        {
            int maPhim = GetSelectedPhimID();
            if (maPhim == -1) return; 

            try
            {
                string ngayChieu = dtpNgay.Value.ToString("yyyy-MM-dd");

                string query = string.Format(
                    @"SELECT 
                        l.MaLichChieu, 
                        p.TenPhong, 
                        l.ThoiGianChieu, 
                        l.GiaVe 
                      FROM LichChieu l, PhongChieu p 
                      WHERE l.MaPhong = p.MaPhong 
                      AND l.MaPhim = {0} 
                      AND CAST(l.ThoiGianChieu AS DATE) = '{1}'", 
                    maPhim, ngayChieu);

                DataTable dt = DataProvider.Instance.ExecuteQuery(query);
                dgvLichChieu.DataSource = dt;
                FormatGridColumns();
            }
            catch { }
        }

        private void FormatGridColumns()
        {
            if (dgvLichChieu.Columns.Count == 0) return;

            try
            {
                if (dgvLichChieu.Columns.Contains("MaLichChieu"))
                    dgvLichChieu.Columns["MaLichChieu"].Visible = false;

                if (dgvLichChieu.Columns.Contains("TenPhong"))
                    dgvLichChieu.Columns["TenPhong"].HeaderText = "Phòng Chiếu";

                if (dgvLichChieu.Columns.Contains("ThoiGianChieu"))
                {
                    dgvLichChieu.Columns["ThoiGianChieu"].HeaderText = "Thời Gian";
                    dgvLichChieu.Columns["ThoiGianChieu"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }

                if (dgvLichChieu.Columns.Contains("GiaVe"))
                {
                    dgvLichChieu.Columns["GiaVe"].HeaderText = "Giá Vé";
                    dgvLichChieu.Columns["GiaVe"].DefaultCellStyle.Format = "N0";
                }
            }
            catch { }
        }

        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLichChieu();
            LoadPoster();
        }

        private void dtpNgay_ValueChanged(object sender, EventArgs e)
        {
            LoadLichChieu();
        }

        private void ProcessChonVe()
        {
            if (dgvLichChieu.SelectedRows.Count > 0)
            {
                var cell = dgvLichChieu.SelectedRows[0].Cells["MaLichChieu"];
                
                if (cell != null && cell.Value != null)
                {
                    if (int.TryParse(cell.Value.ToString(), out int maLichChieu))
                    {
                        frmBanVe frm = new frmBanVe(maLichChieu);
                        this.Hide();
                        frm.ShowDialog();
                        this.Show();
                        LoadLichChieu();
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một suất chiếu để đặt vé!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Sự kiện Click duy nhất cho nút Đặt Vé mới
        private void btnDatVe_Click(object sender, EventArgs e)
        {
            ProcessChonVe();
        }

        private void dgvLichChieu_DoubleClick(object sender, EventArgs e)
        {
            ProcessChonVe();
        }
    }
}