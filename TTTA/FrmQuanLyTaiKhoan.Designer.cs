namespace TTTA;

partial class FrmQuanLyTaiKhoan
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label lblTieuDe;
    private System.Windows.Forms.GroupBox grpThongTin;
    private System.Windows.Forms.Label lblTenDangNhap;
    private System.Windows.Forms.TextBox txtTenDangNhap;
    private System.Windows.Forms.Label lblMatKhau;
    private System.Windows.Forms.TextBox txtMatKhau;
    private System.Windows.Forms.Label lblHoTen;
    private System.Windows.Forms.TextBox txtHoTen;
    private System.Windows.Forms.Label lblVaiTro;
    private System.Windows.Forms.ComboBox cboVaiTro;
    private System.Windows.Forms.Label lblTrangThai;
    private System.Windows.Forms.RadioButton radHoatDong;
    private System.Windows.Forms.RadioButton radDaKhoa;
    private System.Windows.Forms.Label lblBatBuoc;

    private System.Windows.Forms.Button btnThem;
    private System.Windows.Forms.Button btnSua;
    private System.Windows.Forms.Button btnXoa;
    private System.Windows.Forms.Button btnLamMoi;

    private System.Windows.Forms.Label lblTimKiem;
    private System.Windows.Forms.TextBox txtTimKiem;
    private System.Windows.Forms.Button btnTim;

    private System.Windows.Forms.Label lblDanhSach;
    private System.Windows.Forms.DataGridView dgvTaiKhoan;
    private System.Windows.Forms.Label lblTongTK;
    private System.Windows.Forms.Button btnDong;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();

        this.lblTieuDe = new System.Windows.Forms.Label();
        this.grpThongTin = new System.Windows.Forms.GroupBox();
        this.lblTenDangNhap = new System.Windows.Forms.Label();
        this.txtTenDangNhap = new System.Windows.Forms.TextBox();
        this.lblMatKhau = new System.Windows.Forms.Label();
        this.txtMatKhau = new System.Windows.Forms.TextBox();
        this.lblHoTen = new System.Windows.Forms.Label();
        this.txtHoTen = new System.Windows.Forms.TextBox();
        this.lblVaiTro = new System.Windows.Forms.Label();
        this.cboVaiTro = new System.Windows.Forms.ComboBox();
        this.lblTrangThai = new System.Windows.Forms.Label();
        this.radHoatDong = new System.Windows.Forms.RadioButton();
        this.radDaKhoa = new System.Windows.Forms.RadioButton();
        this.lblBatBuoc = new System.Windows.Forms.Label();

        this.btnThem = new System.Windows.Forms.Button();
        this.btnSua = new System.Windows.Forms.Button();
        this.btnXoa = new System.Windows.Forms.Button();
        this.btnLamMoi = new System.Windows.Forms.Button();

        this.lblTimKiem = new System.Windows.Forms.Label();
        this.txtTimKiem = new System.Windows.Forms.TextBox();
        this.btnTim = new System.Windows.Forms.Button();

        this.lblDanhSach = new System.Windows.Forms.Label();
        this.dgvTaiKhoan = new System.Windows.Forms.DataGridView();
        this.lblTongTK = new System.Windows.Forms.Label();
        this.btnDong = new System.Windows.Forms.Button();

        this.grpThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.dgvTaiKhoan).BeginInit();
        this.SuspendLayout();

        // lblTieuDe
        this.lblTieuDe.Text = "QUẢN LÝ TÀI KHOẢN NGƯỜI DÙNG";
        this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
        this.lblTieuDe.AutoSize = true;
        this.lblTieuDe.Location = new System.Drawing.Point(18, 14);

        // grpThongTin
        this.grpThongTin.Text = "Thông tin tài khoản";
        this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.grpThongTin.Location = new System.Drawing.Point(18, 52);
        this.grpThongTin.Size = new System.Drawing.Size(1144, 145);
        this.grpThongTin.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Left
            | System.Windows.Forms.AnchorStyles.Right;

        this.lblTenDangNhap.Text = "Tên đăng nhập (*):";
        this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblTenDangNhap.Location = new System.Drawing.Point(18, 38);
        this.lblTenDangNhap.AutoSize = true;
        this.txtTenDangNhap.Location = new System.Drawing.Point(155, 34);
        this.txtTenDangNhap.Size = new System.Drawing.Size(220, 28);
        this.txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 9F);

        this.lblMatKhau.Text = "Mật khẩu (*):";
        this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblMatKhau.Location = new System.Drawing.Point(400, 38);
        this.lblMatKhau.AutoSize = true;
        this.txtMatKhau.Location = new System.Drawing.Point(505, 34);
        this.txtMatKhau.Size = new System.Drawing.Size(200, 28);
        this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.txtMatKhau.UseSystemPasswordChar = true;

        this.lblHoTen.Text = "Họ và tên:";
        this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblHoTen.Location = new System.Drawing.Point(730, 38);
        this.lblHoTen.AutoSize = true;
        this.txtHoTen.Location = new System.Drawing.Point(820, 34);
        this.txtHoTen.Size = new System.Drawing.Size(290, 28);
        this.txtHoTen.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.txtHoTen.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Left
            | System.Windows.Forms.AnchorStyles.Right;

        this.lblVaiTro.Text = "Vai trò:";
        this.lblVaiTro.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblVaiTro.Location = new System.Drawing.Point(18, 88);
        this.lblVaiTro.AutoSize = true;
        this.cboVaiTro.Location = new System.Drawing.Point(155, 84);
        this.cboVaiTro.Size = new System.Drawing.Size(220, 28);
        this.cboVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboVaiTro.Font = new System.Drawing.Font("Segoe UI", 9F);

        this.lblTrangThai.Text = "Trạng thái:";
        this.lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblTrangThai.Location = new System.Drawing.Point(400, 88);
        this.lblTrangThai.AutoSize = true;

        this.radHoatDong.Text = "Hoạt động";
        this.radHoatDong.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.radHoatDong.Location = new System.Drawing.Point(505, 85);
        this.radHoatDong.AutoSize = true;
        this.radHoatDong.Checked = true;

        this.radDaKhoa.Text = "Đã khóa";
        this.radDaKhoa.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.radDaKhoa.Location = new System.Drawing.Point(620, 85);
        this.radDaKhoa.AutoSize = true;

        this.lblBatBuoc.Text = "* Các trường có dấu (*) là bắt buộc nhập";
        this.lblBatBuoc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
        this.lblBatBuoc.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
        this.lblBatBuoc.Location = new System.Drawing.Point(730, 88);
        this.lblBatBuoc.AutoSize = true;

        this.grpThongTin.Controls.Add(this.lblTenDangNhap);
        this.grpThongTin.Controls.Add(this.txtTenDangNhap);
        this.grpThongTin.Controls.Add(this.lblMatKhau);
        this.grpThongTin.Controls.Add(this.txtMatKhau);
        this.grpThongTin.Controls.Add(this.lblHoTen);
        this.grpThongTin.Controls.Add(this.txtHoTen);
        this.grpThongTin.Controls.Add(this.lblVaiTro);
        this.grpThongTin.Controls.Add(this.cboVaiTro);
        this.grpThongTin.Controls.Add(this.lblTrangThai);
        this.grpThongTin.Controls.Add(this.radHoatDong);
        this.grpThongTin.Controls.Add(this.radDaKhoa);
        this.grpThongTin.Controls.Add(this.lblBatBuoc);

        // Buttons
        this.btnThem.Text = "+ Thêm mới";
        this.btnThem.Location = new System.Drawing.Point(18, 212);
        this.btnThem.Size = new System.Drawing.Size(120, 36);
        this.btnThem.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
        this.btnThem.ForeColor = System.Drawing.Color.White;
        this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnThem.FlatAppearance.BorderSize = 0;

        this.btnSua.Text = "Sửa";
        this.btnSua.Location = new System.Drawing.Point(148, 212);
        this.btnSua.Size = new System.Drawing.Size(100, 36);
        this.btnSua.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
        this.btnSua.ForeColor = System.Drawing.Color.White;
        this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSua.FlatAppearance.BorderSize = 0;

        this.btnXoa.Text = "Xóa";
        this.btnXoa.Location = new System.Drawing.Point(258, 212);
        this.btnXoa.Size = new System.Drawing.Size(100, 36);
        this.btnXoa.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
        this.btnXoa.ForeColor = System.Drawing.Color.White;
        this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnXoa.FlatAppearance.BorderSize = 0;

        this.btnLamMoi.Text = "Làm mới";
        this.btnLamMoi.Location = new System.Drawing.Point(368, 212);
        this.btnLamMoi.Size = new System.Drawing.Size(100, 36);
        this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
        this.btnLamMoi.ForeColor = System.Drawing.Color.White;
        this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnLamMoi.FlatAppearance.BorderSize = 0;

        this.lblTimKiem.Text = "Tìm kiếm:";
        this.lblTimKiem.Location = new System.Drawing.Point(560, 220);
        this.lblTimKiem.AutoSize = true;

        this.txtTimKiem.Location = new System.Drawing.Point(640, 216);
        this.txtTimKiem.Size = new System.Drawing.Size(280, 28);
        this.txtTimKiem.PlaceholderText = "Nhập tên đăng nhập, họ tên...";
        this.txtTimKiem.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Left
            | System.Windows.Forms.AnchorStyles.Right;

        this.btnTim.Text = "🔍 Tìm kiếm";
        this.btnTim.Location = new System.Drawing.Point(932, 212);
        this.btnTim.Size = new System.Drawing.Size(120, 36);
        this.btnTim.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
        this.btnTim.ForeColor = System.Drawing.Color.White;
        this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTim.FlatAppearance.BorderSize = 0;
        this.btnTim.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

        // Danh sách
        this.lblDanhSach.Text = "Danh sách tài khoản";
        this.lblDanhSach.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblDanhSach.Location = new System.Drawing.Point(18, 262);
        this.lblDanhSach.AutoSize = true;

        this.dgvTaiKhoan.Location = new System.Drawing.Point(18, 290);
        this.dgvTaiKhoan.Size = new System.Drawing.Size(1144, 300);
        this.dgvTaiKhoan.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left
            | System.Windows.Forms.AnchorStyles.Right;
        this.dgvTaiKhoan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvTaiKhoan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvTaiKhoan.MultiSelect = false;
        this.dgvTaiKhoan.ReadOnly = true;
        this.dgvTaiKhoan.AllowUserToAddRows = false;
        this.dgvTaiKhoan.AllowUserToDeleteRows = false;
        this.dgvTaiKhoan.RowHeadersVisible = false;
        this.dgvTaiKhoan.ColumnHeadersHeight = 36;
        this.dgvTaiKhoan.BackgroundColor = System.Drawing.Color.White;
        this.dgvTaiKhoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.dgvTaiKhoan.EnableHeadersVisualStyles = false;
        this.dgvTaiKhoan.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
        this.dgvTaiKhoan.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.dgvTaiKhoan.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 120, 215);
        this.dgvTaiKhoan.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
        this.dgvTaiKhoan.RowTemplate.Height = 30;

        this.lblTongTK.Text = "Tổng số tài khoản: 0";
        this.lblTongTK.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblTongTK.Location = new System.Drawing.Point(18, 602);
        this.lblTongTK.AutoSize = true;
        this.lblTongTK.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.btnDong.Text = "Đóng";
        this.btnDong.Location = new System.Drawing.Point(1042, 594);
        this.btnDong.Size = new System.Drawing.Size(120, 36);
        this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        // Form
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1180, 650);
        this.Text = "FrmQuanLyTaiKhoan - Quản lý danh sách tài khoản";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.MinimumSize = new System.Drawing.Size(1000, 600);
        this.BackColor = System.Drawing.Color.White;
        this.Font = new System.Drawing.Font("Segoe UI", 9F);

        this.Controls.Add(this.lblTieuDe);
        this.Controls.Add(this.grpThongTin);
        this.Controls.Add(this.btnThem);
        this.Controls.Add(this.btnSua);
        this.Controls.Add(this.btnXoa);
        this.Controls.Add(this.btnLamMoi);
        this.Controls.Add(this.lblTimKiem);
        this.Controls.Add(this.txtTimKiem);
        this.Controls.Add(this.btnTim);
        this.Controls.Add(this.lblDanhSach);
        this.Controls.Add(this.dgvTaiKhoan);
        this.Controls.Add(this.lblTongTK);
        this.Controls.Add(this.btnDong);

        this.grpThongTin.ResumeLayout(false);
        this.grpThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)this.dgvTaiKhoan).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}
