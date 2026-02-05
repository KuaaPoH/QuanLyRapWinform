using doancnet.DTO;
using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace doancnet
{
    public partial class frmMain : Form
    {
        private Guna2Button currentButton; // Sửa thành Guna2Button
        private Form activeForm;

        public frmMain()
        {
            InitializeComponent();
            lblUser.Text = "Xin chào, " + UserInfo.HoTen;
            
            // Phân quyền
            if (UserInfo.LoaiNV == 2)
            {
                btnPhim.Visible = false;
                btnNhanVien.Visible = false;
                btnThongKe.Visible = false;
            }

            OpenChildForm(new frmChonSuatChieu(), btnBanVe);
        }

        private void OpenChildForm(Form childForm, object btnSender)
        {
            if (activeForm != null)
                activeForm.Close();

            ActivateButton(btnSender);
            activeForm = childForm;
            
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            
            // Hiển thị trực tiếp, không dùng hiệu ứng
            this.pnlDesktop.Controls.Clear(); 
            this.pnlDesktop.Controls.Add(childForm);
            this.pnlDesktop.Tag = childForm;
            childForm.Show();
            
            lblTitle.Text = childForm.Text;
        }

        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                if (currentButton != (Guna2Button)btnSender)
                {
                    DisableButton();
                    currentButton = (Guna2Button)btnSender;
                    
                    // Khi chọn: Nền Xanh đậm, Chữ Trắng
                    currentButton.FillColor = Color.FromArgb(0, 118, 212);
                    currentButton.ForeColor = Color.White;
                    currentButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
                }
            }
        }

        private void DisableButton()
        {
            foreach (Control previousBtn in pnlSidebar.Controls)
            {
                if (previousBtn.GetType() == typeof(Guna2Button))
                {
                    // Trạng thái thường: Nền trong suốt, Chữ Xanh đậm
                    ((Guna2Button)previousBtn).FillColor = Color.Transparent;
                    ((Guna2Button)previousBtn).ForeColor = Color.FromArgb(0, 86, 179);
                    ((Guna2Button)previousBtn).Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                }
            }
        }

        private void btnBanVe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmChonSuatChieu(), sender);
        }

        private void btnPhim_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmQuanLyPhim(), sender);
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng Quản lý Nhân viên đang phát triển!");
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng Thống kê đang phát triển!");
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
    }
}