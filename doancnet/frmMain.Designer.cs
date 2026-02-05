namespace doancnet
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            Guna.UI2.AnimatorNS.Animation animation1 = new Guna.UI2.AnimatorNS.Animation();
            this.pnlSidebar = new Guna.UI2.WinForms.Guna2Panel();
            this.separatorSidebar = new Guna.UI2.WinForms.Guna2Separator();
            this.btnDangXuat = new Guna.UI2.WinForms.Guna2Button();
            this.btnThongKe = new Guna.UI2.WinForms.Guna2Button();
            this.btnNhanVien = new Guna.UI2.WinForms.Guna2Button();
            this.btnPhim = new Guna.UI2.WinForms.Guna2Button();
            this.btnBanVe = new Guna.UI2.WinForms.Guna2Button();
            this.pnlLogo = new Guna.UI2.WinForms.Guna2Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.separatorHeader = new Guna.UI2.WinForms.Guna2Separator();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlDesktop = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Transition1 = new Guna.UI2.WinForms.Guna2Transition();
            this.pnlSidebar.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(255)))));
            this.pnlSidebar.Controls.Add(this.separatorSidebar);
            this.pnlSidebar.Controls.Add(this.btnDangXuat);
            this.pnlSidebar.Controls.Add(this.btnThongKe);
            this.pnlSidebar.Controls.Add(this.btnNhanVien);
            this.pnlSidebar.Controls.Add(this.btnPhim);
            this.pnlSidebar.Controls.Add(this.btnBanVe);
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.guna2Transition1.SetDecoration(this.pnlSidebar, Guna.UI2.AnimatorNS.DecorationType.None);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.ShadowDecoration.Parent = this.pnlSidebar;
            this.pnlSidebar.Size = new System.Drawing.Size(220, 600);
            this.pnlSidebar.TabIndex = 0;
            // 
            // separatorSidebar
            // 
            this.guna2Transition1.SetDecoration(this.separatorSidebar, Guna.UI2.AnimatorNS.DecorationType.None);
            this.separatorSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.separatorSidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(230)))));
            this.separatorSidebar.Location = new System.Drawing.Point(219, 80);
            this.separatorSidebar.Name = "separatorSidebar";
            this.separatorSidebar.Size = new System.Drawing.Size(1, 520);
            this.separatorSidebar.TabIndex = 6;
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.CheckedState.Parent = this.btnDangXuat;
            this.btnDangXuat.CustomImages.Parent = this.btnDangXuat;
            this.guna2Transition1.SetDecoration(this.btnDangXuat, Guna.UI2.AnimatorNS.DecorationType.None);
            this.btnDangXuat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDangXuat.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(35)))));
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDangXuat.ForeColor = System.Drawing.Color.Gray;
            this.btnDangXuat.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(87)))), ((int)(((byte)(87)))));
            this.btnDangXuat.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnDangXuat.HoverState.Parent = this.btnDangXuat;
            this.btnDangXuat.Location = new System.Drawing.Point(0, 545);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.ShadowDecoration.Parent = this.btnDangXuat;
            this.btnDangXuat.Size = new System.Drawing.Size(220, 55);
            this.btnDangXuat.TabIndex = 5;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnThongKe
            // 
            this.btnThongKe.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnThongKe.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btnThongKe.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.CheckedState.Parent = this.btnThongKe;
            this.btnThongKe.CustomImages.Parent = this.btnThongKe;
            this.guna2Transition1.SetDecoration(this.btnThongKe, Guna.UI2.AnimatorNS.DecorationType.None);
            this.btnThongKe.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnThongKe.FillColor = System.Drawing.Color.Transparent;
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThongKe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(179)))));
            this.btnThongKe.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnThongKe.HoverState.Parent = this.btnThongKe;
            this.btnThongKe.Location = new System.Drawing.Point(0, 245);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.ShadowDecoration.Parent = this.btnThongKe;
            this.btnThongKe.Size = new System.Drawing.Size(220, 55);
            this.btnThongKe.TabIndex = 4;
            this.btnThongKe.Text = "DOANH THU";
            this.btnThongKe.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnThongKe.TextOffset = new System.Drawing.Point(20, 0);
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnNhanVien
            // 
            this.btnNhanVien.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnNhanVien.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btnNhanVien.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btnNhanVien.CheckedState.Parent = this.btnNhanVien;
            this.btnNhanVien.CustomImages.Parent = this.btnNhanVien;
            this.guna2Transition1.SetDecoration(this.btnNhanVien, Guna.UI2.AnimatorNS.DecorationType.None);
            this.btnNhanVien.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNhanVien.FillColor = System.Drawing.Color.Transparent;
            this.btnNhanVien.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNhanVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(179)))));
            this.btnNhanVien.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnNhanVien.HoverState.Parent = this.btnNhanVien;
            this.btnNhanVien.Location = new System.Drawing.Point(0, 190);
            this.btnNhanVien.Name = "btnNhanVien";
            this.btnNhanVien.ShadowDecoration.Parent = this.btnNhanVien;
            this.btnNhanVien.Size = new System.Drawing.Size(220, 55);
            this.btnNhanVien.TabIndex = 3;
            this.btnNhanVien.Text = "NHÂN VIÊN";
            this.btnNhanVien.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNhanVien.TextOffset = new System.Drawing.Point(20, 0);
            this.btnNhanVien.Click += new System.EventHandler(this.btnNhanVien_Click);
            // 
            // btnPhim
            // 
            this.btnPhim.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnPhim.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btnPhim.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btnPhim.CheckedState.Parent = this.btnPhim;
            this.btnPhim.CustomImages.Parent = this.btnPhim;
            this.guna2Transition1.SetDecoration(this.btnPhim, Guna.UI2.AnimatorNS.DecorationType.None);
            this.btnPhim.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnPhim.FillColor = System.Drawing.Color.Transparent;
            this.btnPhim.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPhim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(179)))));
            this.btnPhim.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnPhim.HoverState.Parent = this.btnPhim;
            this.btnPhim.Location = new System.Drawing.Point(0, 135);
            this.btnPhim.Name = "btnPhim";
            this.btnPhim.ShadowDecoration.Parent = this.btnPhim;
            this.btnPhim.Size = new System.Drawing.Size(220, 55);
            this.btnPhim.TabIndex = 2;
            this.btnPhim.Text = "QUẢN LÝ PHIM";
            this.btnPhim.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnPhim.TextOffset = new System.Drawing.Point(20, 0);
            this.btnPhim.Click += new System.EventHandler(this.btnPhim_Click);
            // 
            // btnBanVe
            // 
            this.btnBanVe.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.btnBanVe.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btnBanVe.CheckedState.ForeColor = System.Drawing.Color.White;
            this.btnBanVe.CheckedState.Parent = this.btnBanVe;
            this.btnBanVe.CustomImages.Parent = this.btnBanVe;
            this.guna2Transition1.SetDecoration(this.btnBanVe, Guna.UI2.AnimatorNS.DecorationType.None);
            this.btnBanVe.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBanVe.FillColor = System.Drawing.Color.Transparent;
            this.btnBanVe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBanVe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(86)))), ((int)(((byte)(179)))));
            this.btnBanVe.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(235)))), ((int)(((byte)(255)))));
            this.btnBanVe.HoverState.Parent = this.btnBanVe;
            this.btnBanVe.Location = new System.Drawing.Point(0, 80);
            this.btnBanVe.Name = "btnBanVe";
            this.btnBanVe.ShadowDecoration.Parent = this.btnBanVe;
            this.btnBanVe.Size = new System.Drawing.Size(220, 55);
            this.btnBanVe.TabIndex = 1;
            this.btnBanVe.Text = "BÁN VÉ";
            this.btnBanVe.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnBanVe.TextOffset = new System.Drawing.Point(20, 0);
            this.btnBanVe.Click += new System.EventHandler(this.btnBanVe_Click);
            // 
            // pnlLogo
            // 
            this.pnlLogo.BackColor = System.Drawing.Color.Transparent;
            this.pnlLogo.Controls.Add(this.lblLogo);
            this.guna2Transition1.SetDecoration(this.pnlLogo, Guna.UI2.AnimatorNS.DecorationType.None);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.ShadowDecoration.Parent = this.pnlLogo;
            this.pnlLogo.Size = new System.Drawing.Size(220, 80);
            this.pnlLogo.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.guna2Transition1.SetDecoration(this.lblLogo, Guna.UI2.AnimatorNS.DecorationType.None);
            this.lblLogo.Font = new System.Drawing.Font("Verdana", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.lblLogo.Location = new System.Drawing.Point(15, 20);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(183, 36);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "CINE PRO";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.separatorHeader);
            this.pnlHeader.Controls.Add(this.lblUser);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.guna2Transition1.SetDecoration(this.pnlHeader, Guna.UI2.AnimatorNS.DecorationType.None);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(220, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.ShadowDecoration.Enabled = true;
            this.pnlHeader.ShadowDecoration.Parent = this.pnlHeader;
            this.pnlHeader.Size = new System.Drawing.Size(880, 80);
            this.pnlHeader.TabIndex = 1;
            // 
            // separatorHeader
            // 
            this.guna2Transition1.SetDecoration(this.separatorHeader, Guna.UI2.AnimatorNS.DecorationType.None);
            this.separatorHeader.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.separatorHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.separatorHeader.Location = new System.Drawing.Point(0, 79);
            this.separatorHeader.Name = "separatorHeader";
            this.separatorHeader.Size = new System.Drawing.Size(880, 1);
            this.separatorHeader.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.guna2Transition1.SetDecoration(this.lblTitle, Guna.UI2.AnimatorNS.DecorationType.None);
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.lblTitle.Location = new System.Drawing.Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(150, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Trang Chủ";
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = false;
            this.guna2Transition1.SetDecoration(this.lblUser, Guna.UI2.AnimatorNS.DecorationType.None);
            this.lblUser.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.lblUser.Location = new System.Drawing.Point(540, 0);
            this.lblUser.Name = "lblUser";
            this.lblUser.Padding = new System.Windows.Forms.Padding(0, 0, 20, 0);
            this.lblUser.Size = new System.Drawing.Size(340, 80);
            this.lblUser.TabIndex = 1;
            this.lblUser.Text = "Xin chào, Manager";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlDesktop
            // 
            this.pnlDesktop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.guna2Transition1.SetDecoration(this.pnlDesktop, Guna.UI2.AnimatorNS.DecorationType.None);
            this.pnlDesktop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDesktop.Location = new System.Drawing.Point(220, 80);
            this.pnlDesktop.Name = "pnlDesktop";
            this.pnlDesktop.ShadowDecoration.Parent = this.pnlDesktop;
            this.pnlDesktop.Size = new System.Drawing.Size(880, 620);
            this.pnlDesktop.TabIndex = 2;
            // 
            // guna2Transition1
            // 
            this.guna2Transition1.AnimationType = Guna.UI2.AnimatorNS.AnimationType.Scale;
            this.guna2Transition1.Cursor = null;
            animation1.AnimateOnlyDifferences = true;
            animation1.BlindCoeff = new System.Drawing.PointF(0F, 0F);
            animation1.LeafCoeff = 0F;
            animation1.MaxTime = 1F;
            animation1.MinTime = 0F;
            animation1.MosaicCoeff = new System.Drawing.PointF(0F, 0F);
            animation1.MosaicShift = new System.Drawing.PointF(0F, 0F);
            animation1.MosaicSize = 0;
            animation1.Padding = new System.Windows.Forms.Padding(0);
            animation1.RotateCoeff = 0F;
            animation1.RotateLimit = 0F;
            animation1.ScaleCoeff = new System.Drawing.PointF(1F, 1F);
            animation1.SlideCoeff = new System.Drawing.PointF(0F, 0F);
            animation1.TimeCoeff = 0F;
            animation1.TransparencyCoeff = 1F;
            this.guna2Transition1.DefaultAnimation = animation1;
            this.guna2Transition1.MaxAnimationTime = 500;
            this.guna2Transition1.TimeStep = 0.03F;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.pnlDesktop);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.guna2Transition1.SetDecoration(this, Guna.UI2.AnimatorNS.DecorationType.None);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ thống quản lý rạp chiếu phim";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlLogo.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlSidebar;
        private Guna.UI2.WinForms.Guna2Panel pnlLogo;
        private Guna.UI2.WinForms.Guna2Button btnBanVe;
        private Guna.UI2.WinForms.Guna2Button btnDangXuat;
        private Guna.UI2.WinForms.Guna2Button btnThongKe;
        private Guna.UI2.WinForms.Guna2Button btnNhanVien;
        private Guna.UI2.WinForms.Guna2Button btnPhim;
        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlDesktop;
        private System.Windows.Forms.Label lblUser;
        private Guna.UI2.WinForms.Guna2Separator separatorHeader;
        private Guna.UI2.WinForms.Guna2Separator separatorSidebar;
        private Guna.UI2.WinForms.Guna2Transition guna2Transition1;
    }
}