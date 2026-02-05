using doancnet.DAL;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace doancnet
{
    public partial class frmBanVe : Form
    {
        // Định nghĩa màu sắc theo phong cách Lotte/Modern
        private readonly Color clrGheThuong = Color.FromArgb(85, 46, 140); // Tím đậm
        private readonly Color clrGheVip = Color.FromArgb(228, 47, 47);    // Đỏ
        private readonly Color clrGheDaBan = Color.FromArgb(64, 64, 64);   // Xám đen (Dark Grey)
        private readonly Color clrDangChon = Color.FromArgb(214, 51, 214); // Magenta/Tím sáng

        private int _maLichChieu;

        public frmBanVe(int maLichChieu)
        {
            InitializeComponent();
            this._maLichChieu = maLichChieu;
            LoadGhe();
        }

        private void LoadGhe()
        {
            flpGhe.Controls.Clear();
            
            string queryPhong = string.Format("SELECT p.* FROM PhongChieu p, LichChieu l WHERE p.MaPhong = l.MaPhong AND l.MaLichChieu = {0}", _maLichChieu);
            DataTable dtPhong = DataProvider.Instance.ExecuteQuery(queryPhong);

            if (dtPhong.Rows.Count > 0)
            {
                int soHang = int.Parse(dtPhong.Rows[0]["SoHang"].ToString());
                int soCot = int.Parse(dtPhong.Rows[0]["SoCot"].ToString());

                // Giảm kích thước ghế để tránh tràn
                int gheWidth = 45; 
                int gheHeight = 40;
                int margin = 4;
                
                // Tính toán lại chiều rộng chính xác:
                // Label Hàng (30) + (Số cột * (Ghế + Margin*2)) + 2 Lối đi (Mỗi cái thêm ~30px) + Padding FLP (40) + Scrollbar (20) + Dư (60)
                flpGhe.Width = 30 + ((gheWidth + margin * 2) * soCot) + 60 + 120; 

                string queryVe = "SELECT MaGhe FROM Ve WHERE MaLichChieu = " + _maLichChieu;
                DataTable dtVe = DataProvider.Instance.ExecuteQuery(queryVe);
                
                HashSet<string> gheDaBan = new HashSet<string>();
                if (dtVe != null)
                {
                    foreach (DataRow dr in dtVe.Rows)
                    {
                        gheDaBan.Add(dr["MaGhe"].ToString());
                    }
                }

                char[] alpha = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();

                for (int i = 0; i < soHang; i++)
                {
                    // 1. Thêm Label tên hàng (A, B, C...) ở đầu mỗi dòng
                    Label lblRow = new Label();
                    lblRow.Text = alpha[i].ToString();
                    lblRow.AutoSize = false;
                    lblRow.Width = 30;
                    lblRow.Height = gheHeight;
                    lblRow.TextAlign = ContentAlignment.MiddleCenter;
                    lblRow.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    lblRow.ForeColor = Color.White;
                    lblRow.Margin = new Padding(0, margin, 0, margin); // Căn margin theo ghế
                    flpGhe.Controls.Add(lblRow);

                    for (int j = 1; j <= soCot; j++)
                    {
                        Guna2Button btn = new Guna2Button();
                        string tenGhe = alpha[i] + j.ToString("D2");
                        
                        btn.Text = j.ToString(); // Chỉ hiện số ghế cho gọn
                        btn.Width = gheWidth; 
                        btn.Height = gheHeight;
                        
                        // 2. Logic chia 3 cột (Lối đi)
                        // Giả sử chia đều 3 phần: Gap ở 1/3 và 2/3 số cột
                        int gap1 = soCot / 3;
                        int gap2 = (soCot * 2) / 3;
                        
                        if (j == gap1 || j == gap2)
                        {
                            btn.Margin = new Padding(margin, margin, 35, margin); // Khoảng cách lớn bên phải để tạo lối đi
                        }
                        else
                        {
                            btn.Margin = new Padding(margin);
                        }

                        btn.BorderRadius = 4; // Bo góc nhẹ hơn chút
                        btn.FillColor = Color.Transparent; // Sẽ set sau
                        btn.ForeColor = Color.White;
                        btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                        btn.Cursor = Cursors.Hand;
                        btn.HoverState.FillColor = clrDangChon; // Hiệu ứng hover

                        Color mauGhe;
                        if (i >= 3 && i <= 6) // Hàng D, E, F, G là VIP
                            mauGhe = clrGheVip;
                        else
                            mauGhe = clrGheThuong;

                        string tenGheFull = alpha[i] + j.ToString("D2"); // Dùng tên đầy đủ để check DB
                        string tenGheShort = alpha[i] + j.ToString();

                        if (gheDaBan.Contains(tenGheFull) || gheDaBan.Contains(tenGheShort)) 
                        {
                             btn.FillColor = clrGheDaBan;
                             btn.Enabled = false;
                             btn.Tag = new object[] { "DaBan", clrGheDaBan, tenGheFull }; // Lưu tên đầy đủ vào Tag
                        }
                        else
                        {
                            btn.FillColor = mauGhe;
                            btn.Tag = new object[] { "Trong", mauGhe, tenGheFull }; 
                            btn.Click += Btn_Click;
                        }

                        flpGhe.Controls.Add(btn);
                    }
                    flpGhe.SetFlowBreak(flpGhe.Controls[flpGhe.Controls.Count - 1], true);
                }
            }
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Guna2Button btn = sender as Guna2Button;
            object[] tagData = btn.Tag as object[];
            string trangThai = tagData[0].ToString();
            Color mauGoc = (Color)tagData[1];

            if (trangThai == "Trong")
            {
                btn.FillColor = clrDangChon;
                tagData[0] = "DangChon";
            }
            else if (trangThai == "DangChon")
            {
                btn.FillColor = mauGoc;
                tagData[0] = "Trong";
            }
            btn.Tag = tagData;
        }

        private void lblNote_Paint(object sender, PaintEventArgs e)
        {
            Label lbl = sender as Label;
            Color boxColor = Color.Gray;

            if (lbl.Name == "lblNoteDaBan") boxColor = clrGheDaBan;
            else if (lbl.Name == "lblNoteVip") boxColor = clrGheVip;
            else if (lbl.Name == "lblNoteTrong") boxColor = clrGheThuong;
            else if (lbl.Name == "lblNoteChon") boxColor = clrDangChon;

            using (SolidBrush brush = new SolidBrush(boxColor))
            {
                e.Graphics.FillRectangle(brush, 0, 8, 18, 18);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            List<string> danhSachGheChon = new List<string>();

            foreach (Control c in flpGhe.Controls)
            {
                if (c is Guna2Button btn)
                {
                     object[] tagData = btn.Tag as object[];
                     // Cấu trúc Tag mới: { TrangThai, MauSac, TenGheFull }
                     if (tagData != null && tagData[0].ToString() == "DangChon")
                     {
                         string tenGheFull = tagData[2].ToString(); // Lấy tên ghế đầy đủ từ Tag
                         
                         // Chuyển đổi format nếu cần thiết (ví dụ A01 -> A1) tùy DB
                         // Ở đây ta dùng hàm xử lý đơn giản: Bỏ số 0 nếu có ở sau ký tự chữ
                         string hang = tenGheFull.Substring(0, 1);
                         int cot = int.Parse(tenGheFull.Substring(1));
                         string luuDB = hang + cot.ToString(); 

                         danhSachGheChon.Add(luuDB);
                     }
                }
            }

            if (danhSachGheChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một ghế!");
                return;
            }

            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn mua {danhSachGheChon.Count} ghế này?",
                                                 "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int thanhCong = 0;
                    foreach (string tenGhe in danhSachGheChon)
                    {
                        string query = string.Format("INSERT INTO Ve (MaLichChieu, MaGhe, TrangThai) VALUES ({0}, '{1}', 1)", _maLichChieu, tenGhe);
                        thanhCong += DataProvider.Instance.ExecuteNonQuery(query);
                    }

                    if (thanhCong > 0)
                    {
                        MessageBox.Show($"Đã thanh toán thành công {thanhCong} vé!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadGhe();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
