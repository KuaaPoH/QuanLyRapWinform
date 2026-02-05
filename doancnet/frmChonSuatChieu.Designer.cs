namespace doancnet
{
    partial class frmChonSuatChieu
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblChonPhim = new System.Windows.Forms.Label();
            this.cboPhim = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dtpNgay = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblChonNgay = new System.Windows.Forms.Label();
            this.dgvLichChieu = new Guna.UI2.WinForms.Guna2DataGridView();
            this.pnlGridWrapper = new Guna.UI2.WinForms.Guna2Panel();
            this.btnDatVe = new Guna.UI2.WinForms.Guna2Button();
            this.label1 = new System.Windows.Forms.Label();
            this.picPoster = new Guna.UI2.WinForms.Guna2PictureBox();
            this.panelPoster = new Guna.UI2.WinForms.Guna2Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichChieu)).BeginInit();
            this.pnlGridWrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPoster)).BeginInit();
            this.panelPoster.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblChonPhim
            // 
            this.lblChonPhim.AutoSize = true;
            this.lblChonPhim.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblChonPhim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblChonPhim.Location = new System.Drawing.Point(30, 90);
            this.lblChonPhim.Name = "lblChonPhim";
            this.lblChonPhim.Size = new System.Drawing.Size(107, 25);
            this.lblChonPhim.TabIndex = 0;
            this.lblChonPhim.Text = "Chọn Phim";
            // 
            // cboPhim
            // 
            this.cboPhim.BackColor = System.Drawing.Color.Transparent;
            this.cboPhim.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.cboPhim.BorderRadius = 5;
            this.cboPhim.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboPhim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhim.FocusedColor = System.Drawing.Color.Empty;
            this.cboPhim.FocusedState.Parent = this.cboPhim;
            this.cboPhim.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboPhim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cboPhim.FormattingEnabled = true;
            this.cboPhim.HoverState.Parent = this.cboPhim;
            this.cboPhim.ItemHeight = 30;
            this.cboPhim.ItemsAppearance.Parent = this.cboPhim;
            this.cboPhim.Location = new System.Drawing.Point(35, 120);
            this.cboPhim.Name = "cboPhim";
            this.cboPhim.ShadowDecoration.Parent = this.cboPhim;
            this.cboPhim.Size = new System.Drawing.Size(300, 36);
            this.cboPhim.TabIndex = 1;
            this.cboPhim.SelectedIndexChanged += new System.EventHandler(this.cboPhim_SelectedIndexChanged);
            // 
            // dtpNgay
            // 
            this.dtpNgay.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.dtpNgay.BorderRadius = 5;
            this.dtpNgay.BorderThickness = 1;
            this.dtpNgay.CheckedState.Parent = this.dtpNgay;
            this.dtpNgay.FillColor = System.Drawing.Color.White;
            this.dtpNgay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpNgay.ForeColor = System.Drawing.Color.Black;
            this.dtpNgay.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpNgay.HoverState.Parent = this.dtpNgay;
            this.dtpNgay.Location = new System.Drawing.Point(35, 210);
            this.dtpNgay.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpNgay.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpNgay.Name = "dtpNgay";
            this.dtpNgay.ShadowDecoration.Parent = this.dtpNgay;
            this.dtpNgay.Size = new System.Drawing.Size(300, 36);
            this.dtpNgay.TabIndex = 2;
            this.dtpNgay.Value = new System.DateTime(2026, 2, 3, 0, 0, 0, 0);
            this.dtpNgay.ValueChanged += new System.EventHandler(this.dtpNgay_ValueChanged);
            // 
            // lblChonNgay
            // 
            this.lblChonNgay.AutoSize = true;
            this.lblChonNgay.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblChonNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblChonNgay.Location = new System.Drawing.Point(30, 180);
            this.lblChonNgay.Name = "lblChonNgay";
            this.lblChonNgay.Size = new System.Drawing.Size(108, 25);
            this.lblChonNgay.TabIndex = 3;
            this.lblChonNgay.Text = "Chọn Ngày";
            // 
            // pnlGridWrapper
            // 
            this.pnlGridWrapper.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlGridWrapper.BackColor = System.Drawing.Color.Transparent;
            this.pnlGridWrapper.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(223)))));
            this.pnlGridWrapper.BorderRadius = 10; // Giảm xuống 10 cho gọn
            this.pnlGridWrapper.BorderThickness = 1;
            this.pnlGridWrapper.Controls.Add(this.dgvLichChieu);
            this.pnlGridWrapper.FillColor = System.Drawing.Color.White;
            this.pnlGridWrapper.Location = new System.Drawing.Point(360, 90);
            this.pnlGridWrapper.Name = "pnlGridWrapper";
            this.pnlGridWrapper.ShadowDecoration.BorderRadius = 10; // Quan trọng: Phải khớp với Panel
            this.pnlGridWrapper.ShadowDecoration.Color = System.Drawing.Color.Silver; // Màu bóng nhạt hơn
            this.pnlGridWrapper.ShadowDecoration.Depth = 15; // Độ sâu vừa phải
            this.pnlGridWrapper.ShadowDecoration.Enabled = true;
            this.pnlGridWrapper.ShadowDecoration.Parent = this.pnlGridWrapper;
            this.pnlGridWrapper.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.pnlGridWrapper.Size = new System.Drawing.Size(460, 440);
            this.pnlGridWrapper.TabIndex = 9;
            // 
            // dgvLichChieu
            // 
            this.dgvLichChieu.AllowUserToAddRows = false;
            this.dgvLichChieu.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(249)))));
            this.dgvLichChieu.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLichChieu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichChieu.BackgroundColor = System.Drawing.Color.White;
            this.dgvLichChieu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLichChieu.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvLichChieu.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLichChieu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvLichChieu.ColumnHeadersHeight = 40;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLichChieu.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvLichChieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLichChieu.EnableHeadersVisualStyles = false;
            this.dgvLichChieu.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvLichChieu.Location = new System.Drawing.Point(0, 0);
            this.dgvLichChieu.MultiSelect = false;
            this.dgvLichChieu.Name = "dgvLichChieu";
            this.dgvLichChieu.ReadOnly = true;
            this.dgvLichChieu.RowHeadersVisible = false;
            this.dgvLichChieu.RowHeadersWidth = 51;
            this.dgvLichChieu.RowTemplate.Height = 35;
            this.dgvLichChieu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichChieu.Size = new System.Drawing.Size(460, 440);
            this.dgvLichChieu.TabIndex = 4;
            this.dgvLichChieu.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Default;
            this.dgvLichChieu.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(249)))));
            this.dgvLichChieu.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvLichChieu.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvLichChieu.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvLichChieu.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvLichChieu.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvLichChieu.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvLichChieu.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.dgvLichChieu.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvLichChieu.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.dgvLichChieu.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvLichChieu.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvLichChieu.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvLichChieu.ThemeStyle.ReadOnly = true;
            this.dgvLichChieu.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvLichChieu.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvLichChieu.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dgvLichChieu.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvLichChieu.ThemeStyle.RowsStyle.Height = 35;
            this.dgvLichChieu.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvLichChieu.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvLichChieu.DoubleClick += new System.EventHandler(this.dgvLichChieu_DoubleClick);
            // 
            // btnDatVe
            // 
            this.btnDatVe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDatVe.BorderRadius = 10;
            this.btnDatVe.CheckedState.Parent = this.btnDatVe;
            this.btnDatVe.CustomImages.Parent = this.btnDatVe;
            this.btnDatVe.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.btnDatVe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnDatVe.ForeColor = System.Drawing.Color.White;
            this.btnDatVe.HoverState.Parent = this.btnDatVe;
            this.btnDatVe.Location = new System.Drawing.Point(670, 550);
            this.btnDatVe.Name = "btnDatVe";
            this.btnDatVe.ShadowDecoration.Parent = this.btnDatVe;
            this.btnDatVe.Size = new System.Drawing.Size(150, 45);
            this.btnDatVe.TabIndex = 5;
            this.btnDatVe.Text = "ĐẶT VÉ";
            this.btnDatVe.Click += new System.EventHandler(this.btnDatVe_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(118)))), ((int)(((byte)(212)))));
            this.label1.Location = new System.Drawing.Point(30, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(306, 46);
            this.label1.TabIndex = 6;
            this.label1.Text = "LỊCH CHIẾU PHIM";
            // 
            // picPoster
            // 
            this.picPoster.BorderRadius = 10;
            this.picPoster.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPoster.Location = new System.Drawing.Point(0, 0);
            this.picPoster.Name = "picPoster";
            this.picPoster.ShadowDecoration.Parent = this.picPoster;
            this.picPoster.Size = new System.Drawing.Size(300, 300);
            this.picPoster.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPoster.TabIndex = 7;
            this.picPoster.TabStop = false;
            // 
            // panelPoster
            // 
            this.panelPoster.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelPoster.BorderRadius = 10;
            this.panelPoster.BorderThickness = 1;
            this.panelPoster.Controls.Add(this.picPoster);
            this.panelPoster.FillColor = System.Drawing.Color.White;
            this.panelPoster.Location = new System.Drawing.Point(35, 270);
            this.panelPoster.Name = "panelPoster";
            this.panelPoster.ShadowDecoration.BorderRadius = 10; // Đồng bộ bo góc bóng
            this.panelPoster.ShadowDecoration.Color = System.Drawing.Color.Silver;
            this.panelPoster.ShadowDecoration.Depth = 10;
            this.panelPoster.ShadowDecoration.Enabled = true;
            this.panelPoster.ShadowDecoration.Parent = this.panelPoster;
            this.panelPoster.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.panelPoster.Size = new System.Drawing.Size(300, 300);
            this.panelPoster.TabIndex = 8;
            // 
            // frmChonSuatChieu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(251)))));
            this.ClientSize = new System.Drawing.Size(840, 620);
            this.Controls.Add(this.panelPoster);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnDatVe);
            this.Controls.Add(this.pnlGridWrapper);
            this.Controls.Add(this.lblChonNgay);
            this.Controls.Add(this.dtpNgay);
            this.Controls.Add(this.cboPhim);
            this.Controls.Add(this.lblChonPhim);
            this.Name = "frmChonSuatChieu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chọn Suất Chiếu";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichChieu)).EndInit();
            this.pnlGridWrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPoster)).EndInit();
            this.panelPoster.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblChonPhim;
        private Guna.UI2.WinForms.Guna2ComboBox cboPhim;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpNgay;
        private System.Windows.Forms.Label lblChonNgay;
        private Guna.UI2.WinForms.Guna2DataGridView dgvLichChieu;
        private Guna.UI2.WinForms.Guna2Panel pnlGridWrapper;
        private Guna.UI2.WinForms.Guna2Button btnDatVe;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2PictureBox picPoster;
        private Guna.UI2.WinForms.Guna2Panel panelPoster;
    }
}