using System.ComponentModel;

namespace TTTA;

partial class QuanLyHocVien
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;
    
    private System.Windows.Forms.GroupBox grpThongTin;
    private System.Windows.Forms.Label lblHoTen;
    private System.Windows.Forms.TextBox txtHoTen;
    private System.Windows.Forms.Label lblNgaySinh;
    private System.Windows.Forms.DateTimePicker dtpNgaySinh;
    private System.Windows.Forms.Label lblGioiTinh;
    private System.Windows.Forms.ComboBox cboGioiTinh;
    private System.Windows.Forms.Label lblSDT;
    private System.Windows.Forms.TextBox txtSDT;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Label lblDiaChi;
    private System.Windows.Forms.TextBox txtDiaChi;
    private System.Windows.Forms.CheckBox chkHocVienCu;

    private System.Windows.Forms.Button btnThem;
    private System.Windows.Forms.Button btnSua;
    private System.Windows.Forms.Button btnXoa;
    private System.Windows.Forms.Button btnLamMoi;

    private System.Windows.Forms.Label lblTimKiem;
    private System.Windows.Forms.TextBox txtTimKiem;
    private System.Windows.Forms.Button btnTim;
    private System.Windows.Forms.Label lblTongHV;

    private System.Windows.Forms.DataGridView dgvHocVien;
    private System.Windows.Forms.Button btnDong;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1180, 640);
        this.Text = "Quản Lý Hồ Sơ Học Viên";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        
        this.grpThongTin = new System.Windows.Forms.GroupBox();
        this.lblHoTen = new System.Windows.Forms.Label();
        this.txtHoTen = new System.Windows.Forms.TextBox();
        this.lblNgaySinh = new System.Windows.Forms.Label();
        this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
        this.lblGioiTinh = new System.Windows.Forms.Label();
        this.cboGioiTinh = new System.Windows.Forms.ComboBox();
        this.lblSDT = new System.Windows.Forms.Label();
        this.txtSDT = new System.Windows.Forms.TextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.lblDiaChi = new System.Windows.Forms.Label();
        this.txtDiaChi = new System.Windows.Forms.TextBox();
        this.chkHocVienCu = new System.Windows.Forms.CheckBox();

        this.btnThem = new System.Windows.Forms.Button();
        this.btnSua = new System.Windows.Forms.Button();
        this.btnXoa = new System.Windows.Forms.Button();
        this.btnLamMoi = new System.Windows.Forms.Button();

        this.lblTimKiem = new System.Windows.Forms.Label();
        this.txtTimKiem = new System.Windows.Forms.TextBox();
        this.btnTim = new System.Windows.Forms.Button();
        this.lblTongHV = new System.Windows.Forms.Label();

        this.dgvHocVien = new System.Windows.Forms.DataGridView();
        this.btnDong = new System.Windows.Forms.Button();

        //khung nhap thong tin hoc vien
        this.grpThongTin.Text = "Thông tin chi tiết học viên";
        this.grpThongTin.Location = new System.Drawing.Point(15, 12);
        this.grpThongTin.Size = new System.Drawing.Size(1150, 130);
        this.grpThongTin.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        //dong 1: ho ten, ngay sinh, gioi tinh, sdt
        this.lblHoTen.Text = "Họ tên (*):";
        this.lblHoTen.Location = new System.Drawing.Point(15, 34);
        this.lblHoTen.AutoSize = true;
        this.txtHoTen.Location = new System.Drawing.Point(115, 30);
        this.txtHoTen.Size = new System.Drawing.Size(230, 28);

        this.lblNgaySinh.Text = "Ngày sinh:";
        this.lblNgaySinh.Location = new System.Drawing.Point(365, 34);
        this.lblNgaySinh.AutoSize = true;
        this.dtpNgaySinh.Location = new System.Drawing.Point(470, 30);
        this.dtpNgaySinh.Size = new System.Drawing.Size(145, 28);
        this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Short;

        this.lblGioiTinh.Text = "Giới tính:";
        this.lblGioiTinh.Location = new System.Drawing.Point(635, 34);
        this.lblGioiTinh.AutoSize = true;
        this.cboGioiTinh.Location = new System.Drawing.Point(730, 30);
        this.cboGioiTinh.Size = new System.Drawing.Size(110, 28);
        this.cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.lblSDT.Text = "SĐT (*):";
        this.lblSDT.Location = new System.Drawing.Point(860, 34);
        this.lblSDT.AutoSize = true;
        this.txtSDT.Location = new System.Drawing.Point(945, 30);
        this.txtSDT.Size = new System.Drawing.Size(185, 28);

        //dong 2: email, dia chi, hoc vien cu
        this.lblEmail.Text = "Email:";
        this.lblEmail.Location = new System.Drawing.Point(15, 82);
        this.lblEmail.AutoSize = true;
        this.txtEmail.Location = new System.Drawing.Point(115, 78);
        this.txtEmail.Size = new System.Drawing.Size(230, 28);

        this.lblDiaChi.Text = "Địa chỉ:";
        this.lblDiaChi.Location = new System.Drawing.Point(365, 82);
        this.lblDiaChi.AutoSize = true;
        this.txtDiaChi.Location = new System.Drawing.Point(470, 78);
        this.txtDiaChi.Size = new System.Drawing.Size(370, 28);

        this.chkHocVienCu.Text = "Là học viên cũ";
        this.chkHocVienCu.Location = new System.Drawing.Point(865, 80);
        this.chkHocVienCu.AutoSize = true;

        this.grpThongTin.Controls.Add(this.lblHoTen);
        this.grpThongTin.Controls.Add(this.txtHoTen);
        this.grpThongTin.Controls.Add(this.lblNgaySinh);
        this.grpThongTin.Controls.Add(this.dtpNgaySinh);
        this.grpThongTin.Controls.Add(this.lblGioiTinh);
        this.grpThongTin.Controls.Add(this.cboGioiTinh);
        this.grpThongTin.Controls.Add(this.lblSDT);
        this.grpThongTin.Controls.Add(this.txtSDT);
        this.grpThongTin.Controls.Add(this.lblEmail);
        this.grpThongTin.Controls.Add(this.txtEmail);
        this.grpThongTin.Controls.Add(this.lblDiaChi);
        this.grpThongTin.Controls.Add(this.txtDiaChi);
        this.grpThongTin.Controls.Add(this.chkHocVienCu);

        //cac btn thao tac va thanh tim kiem o giua
        this.btnThem.Text = "Thêm HV";
        this.btnThem.Location = new System.Drawing.Point(15, 155);
        this.btnThem.Size = new System.Drawing.Size(115, 35);

        this.btnSua.Text = "Cập nhật";
        this.btnSua.Location = new System.Drawing.Point(140, 155);
        this.btnSua.Size = new System.Drawing.Size(115, 35);

        this.btnXoa.Text = "Xóa HV";
        this.btnXoa.Location = new System.Drawing.Point(265, 155);
        this.btnXoa.Size = new System.Drawing.Size(110, 35);

        this.btnLamMoi.Text = "Làm mới";
        this.btnLamMoi.Location = new System.Drawing.Point(385, 155);
        this.btnLamMoi.Size = new System.Drawing.Size(110, 35);

        this.lblTimKiem.Text = "Tìm tên/SĐT:";
        this.lblTimKiem.Location = new System.Drawing.Point(535, 163);
        this.lblTimKiem.AutoSize = true;

        this.txtTimKiem.Location = new System.Drawing.Point(655, 159);
        this.txtTimKiem.Size = new System.Drawing.Size(210, 28);

        this.btnTim.Text = "Tìm kiếm";
        this.btnTim.Location = new System.Drawing.Point(875, 155);
        this.btnTim.Size = new System.Drawing.Size(110, 35);

        this.lblTongHV.Text = "Tổng số: 0 học viên";
        this.lblTongHV.Location = new System.Drawing.Point(1000, 163);
        this.lblTongHV.AutoSize = true;
        this.lblTongHV.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        //bang danh sach hoc vien
        this.dgvHocVien.Location = new System.Drawing.Point(15, 205);
        this.dgvHocVien.Size = new System.Drawing.Size(1150, 365);
        this.dgvHocVien.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvHocVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvHocVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvHocVien.ReadOnly = true;
        this.dgvHocVien.AllowUserToAddRows = false;
        this.dgvHocVien.RowHeadersVisible = false;
        this.dgvHocVien.ColumnHeadersHeight = 35;

        //btn close
        this.btnDong.Text = "Đóng cửa sổ";
        this.btnDong.Location = new System.Drawing.Point(1025, 585);
        this.btnDong.Size = new System.Drawing.Size(140, 38);
        this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        this.Controls.Add(this.grpThongTin);
        this.Controls.Add(this.btnThem);
        this.Controls.Add(this.btnSua);
        this.Controls.Add(this.btnXoa);
        this.Controls.Add(this.btnLamMoi);
        this.Controls.Add(this.lblTimKiem);
        this.Controls.Add(this.txtTimKiem);
        this.Controls.Add(this.btnTim);
        this.Controls.Add(this.lblTongHV);
        this.Controls.Add(this.dgvHocVien);
        this.Controls.Add(this.btnDong);
    }

    #endregion
}