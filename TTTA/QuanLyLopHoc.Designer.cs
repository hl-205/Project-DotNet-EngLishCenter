using System.ComponentModel;

namespace TTTA;

partial class QuanLyLopHoc
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;
    
    private System.Windows.Forms.GroupBox grpThongTin;
    private System.Windows.Forms.Label lblTenLop;
    private System.Windows.Forms.TextBox txtTenLop;
    private System.Windows.Forms.Label lblKhoaHoc;
    private System.Windows.Forms.ComboBox cboKhoaHoc;
    private System.Windows.Forms.Label lblGiaoVien;
    private System.Windows.Forms.ComboBox cboGiaoVien;

    private System.Windows.Forms.Label lblPhongHoc;
    private System.Windows.Forms.ComboBox cboPhongHoc;
    private System.Windows.Forms.Label lblThuHoc;
    private System.Windows.Forms.ComboBox cboThuHoc;
    private System.Windows.Forms.Label lblCaHoc;
    private System.Windows.Forms.ComboBox cboCaHoc;

    private System.Windows.Forms.Label lblKhaiGiang;
    private System.Windows.Forms.DateTimePicker dtpNgayKhaiGiang;
    private System.Windows.Forms.Label lblSiSo;
    private System.Windows.Forms.NumericUpDown numSiSoToiDa;
    private System.Windows.Forms.Label lblTrangThai;
    private System.Windows.Forms.ComboBox cboTrangThai;

    private System.Windows.Forms.Button btnThem;
    private System.Windows.Forms.Button btnSua;
    private System.Windows.Forms.Button btnXoa;
    private System.Windows.Forms.Button btnLamMoi;
    
    private System.Windows.Forms.Label lblTimKiem;
    private System.Windows.Forms.TextBox txtTimKiem;
    private System.Windows.Forms.Button btnTim;
    private System.Windows.Forms.Label lblTongLop;
    private System.Windows.Forms.DataGridView dgvLopHoc;
    private System.Windows.Forms.Button btnXuatExcel;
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
        this.ClientSize = new System.Drawing.Size(800, 450);
        this.Text = "QuanLyLopHoc";
        
        this.ClientSize = new System.Drawing.Size(1180, 640);
        this.Text = "Quản lý danh sách lớp học";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

        this.grpThongTin = new System.Windows.Forms.GroupBox();
        this.lblTenLop = new System.Windows.Forms.Label();
        this.txtTenLop = new System.Windows.Forms.TextBox();
        this.lblKhoaHoc = new System.Windows.Forms.Label();
        this.cboKhoaHoc = new System.Windows.Forms.ComboBox();
        this.lblGiaoVien = new System.Windows.Forms.Label();
        this.cboGiaoVien = new System.Windows.Forms.ComboBox();

        this.lblPhongHoc = new System.Windows.Forms.Label();
        this.cboPhongHoc = new System.Windows.Forms.ComboBox();
        this.lblThuHoc = new System.Windows.Forms.Label();
        this.cboThuHoc = new System.Windows.Forms.ComboBox();
        this.lblCaHoc = new System.Windows.Forms.Label();
        this.cboCaHoc = new System.Windows.Forms.ComboBox();

        this.lblKhaiGiang = new System.Windows.Forms.Label();
        this.dtpNgayKhaiGiang = new System.Windows.Forms.DateTimePicker();
        this.lblSiSo = new System.Windows.Forms.Label();
        this.numSiSoToiDa = new System.Windows.Forms.NumericUpDown();
        this.lblTrangThai = new System.Windows.Forms.Label();
        this.cboTrangThai = new System.Windows.Forms.ComboBox();

        this.btnThem = new System.Windows.Forms.Button();
        this.btnSua = new System.Windows.Forms.Button();
        this.btnXoa = new System.Windows.Forms.Button();
        this.btnLamMoi = new System.Windows.Forms.Button();

        //khung nhap thong tin lop hoc (chia 3 hang)
        this.grpThongTin.Text = "Thông tin thiết lập lớp học";
        this.grpThongTin.Location = new System.Drawing.Point(15, 12);
        this.grpThongTin.Size = new System.Drawing.Size(1150, 165);
        this.grpThongTin.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        //hang 1: ten lop, khoa hoc, giang vien
        this.lblTenLop.Text = "Tên lớp (*):";
        this.lblTenLop.Location = new System.Drawing.Point(15, 34);
        this.lblTenLop.AutoSize = true;
        this.txtTenLop.Location = new System.Drawing.Point(140, 30);
        this.txtTenLop.Size = new System.Drawing.Size(210, 28);

        this.lblKhoaHoc.Text = "Khóa học:";
        this.lblKhoaHoc.Location = new System.Drawing.Point(375, 34);
        this.lblKhoaHoc.AutoSize = true;
        this.cboKhoaHoc.Location = new System.Drawing.Point(500, 30);
        this.cboKhoaHoc.Size = new System.Drawing.Size(230, 28);
        this.cboKhoaHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.lblGiaoVien.Text = "Giảng viên:";
        this.lblGiaoVien.Location = new System.Drawing.Point(755, 34);
        this.lblGiaoVien.AutoSize = true;
        this.cboGiaoVien.Location = new System.Drawing.Point(880, 30);
        this.cboGiaoVien.Size = new System.Drawing.Size(245, 28);
        this.cboGiaoVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        //hang 2: phong hoc, thu hoc, ca hoc
        this.lblPhongHoc.Text = "Phòng học:";
        this.lblPhongHoc.Location = new System.Drawing.Point(15, 80);
        this.lblPhongHoc.AutoSize = true;
        this.cboPhongHoc.Location = new System.Drawing.Point(140, 76);
        this.cboPhongHoc.Size = new System.Drawing.Size(210, 28);
        this.cboPhongHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.lblThuHoc.Text = "Thứ học:";
        this.lblThuHoc.Location = new System.Drawing.Point(375, 80);
        this.lblThuHoc.AutoSize = true;
        this.cboThuHoc.Location = new System.Drawing.Point(500, 76);
        this.cboThuHoc.Size = new System.Drawing.Size(230, 28);
        this.cboThuHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.lblCaHoc.Text = "Ca học:";
        this.lblCaHoc.Location = new System.Drawing.Point(755, 80);
        this.lblCaHoc.AutoSize = true;
        this.cboCaHoc.Location = new System.Drawing.Point(880, 76);
        this.cboCaHoc.Size = new System.Drawing.Size(245, 28);
        this.cboCaHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        //hang 3: ngay khai giang, si so toi da, trang thai lop
        this.lblKhaiGiang.Text = "Khai giảng:";
        this.lblKhaiGiang.Location = new System.Drawing.Point(15, 126);
        this.lblKhaiGiang.AutoSize = true;
        this.dtpNgayKhaiGiang.Location = new System.Drawing.Point(140, 122);
        this.dtpNgayKhaiGiang.Size = new System.Drawing.Size(210, 28);
        this.dtpNgayKhaiGiang.Format = System.Windows.Forms.DateTimePickerFormat.Short;

        this.lblSiSo.Text = "Sĩ số tối đa:";
        this.lblSiSo.Location = new System.Drawing.Point(375, 126);
        this.lblSiSo.AutoSize = true;
        this.numSiSoToiDa.Location = new System.Drawing.Point(500, 122);
        this.numSiSoToiDa.Size = new System.Drawing.Size(120, 28);
        this.numSiSoToiDa.Minimum = 5;
        this.numSiSoToiDa.Maximum = 100;
        this.numSiSoToiDa.Value = 25;

        this.lblTrangThai.Text = "Trạng thái:";
        this.lblTrangThai.Location = new System.Drawing.Point(755, 126);
        this.lblTrangThai.AutoSize = true;
        this.cboTrangThai.Location = new System.Drawing.Point(880, 122);
        this.cboTrangThai.Size = new System.Drawing.Size(245, 28);
        this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.grpThongTin.Controls.Add(this.lblTenLop);
        this.grpThongTin.Controls.Add(this.txtTenLop);
        this.grpThongTin.Controls.Add(this.lblKhoaHoc);
        this.grpThongTin.Controls.Add(this.cboKhoaHoc);
        this.grpThongTin.Controls.Add(this.lblGiaoVien);
        this.grpThongTin.Controls.Add(this.cboGiaoVien);
        this.grpThongTin.Controls.Add(this.lblPhongHoc);
        this.grpThongTin.Controls.Add(this.cboPhongHoc);
        this.grpThongTin.Controls.Add(this.lblThuHoc);
        this.grpThongTin.Controls.Add(this.cboThuHoc);
        this.grpThongTin.Controls.Add(this.lblCaHoc);
        this.grpThongTin.Controls.Add(this.cboCaHoc);
        this.grpThongTin.Controls.Add(this.lblKhaiGiang);
        this.grpThongTin.Controls.Add(this.dtpNgayKhaiGiang);
        this.grpThongTin.Controls.Add(this.lblSiSo);
        this.grpThongTin.Controls.Add(this.numSiSoToiDa);
        this.grpThongTin.Controls.Add(this.lblTrangThai);
        this.grpThongTin.Controls.Add(this.cboTrangThai);

        //4 btn tac chinh
        this.btnThem.Text = "Mở lớp mới";
        this.btnThem.Location = new System.Drawing.Point(15, 190);
        this.btnThem.Size = new System.Drawing.Size(120, 35);

        this.btnSua.Text = "Cập nhật";
        this.btnSua.Location = new System.Drawing.Point(145, 190);
        this.btnSua.Size = new System.Drawing.Size(115, 35);

        this.btnXoa.Text = "Xóa lớp";
        this.btnXoa.Location = new System.Drawing.Point(270, 190);
        this.btnXoa.Size = new System.Drawing.Size(105, 35);

        this.btnLamMoi.Text = "Làm mới";
        this.btnLamMoi.Location = new System.Drawing.Point(385, 190);
        this.btnLamMoi.Size = new System.Drawing.Size(110, 35);

        this.Controls.Add(this.grpThongTin);
        this.Controls.Add(this.btnThem);
        this.Controls.Add(this.btnSua);
        this.Controls.Add(this.btnXoa);
        this.Controls.Add(this.btnLamMoi);
        
        this.lblTimKiem = new System.Windows.Forms.Label();
        this.txtTimKiem = new System.Windows.Forms.TextBox();
        this.btnTim = new System.Windows.Forms.Button();
        this.lblTongLop = new System.Windows.Forms.Label();
        this.dgvLopHoc = new System.Windows.Forms.DataGridView();
        this.btnXuatExcel = new System.Windows.Forms.Button();
        this.btnDong = new System.Windows.Forms.Button();

        //tim kiem lop hoc
        this.lblTimKiem.Text = "Tìm tên lớp:";
        this.lblTimKiem.Location = new System.Drawing.Point(520, 198);
        this.lblTimKiem.AutoSize = true;

        this.txtTimKiem.Location = new System.Drawing.Point(655, 194);
        this.txtTimKiem.Size = new System.Drawing.Size(210, 28);

        this.btnTim.Text = "Tìm kiếm";
        this.btnTim.Location = new System.Drawing.Point(875, 190);
        this.btnTim.Size = new System.Drawing.Size(110, 35);

        this.lblTongLop.Text = "Tổng: 0 lớp";
        this.lblTongLop.Location = new System.Drawing.Point(1000, 198);
        this.lblTongLop.AutoSize = true;
        this.lblTongLop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        //bang ds lop hoc
        this.dgvLopHoc.Location = new System.Drawing.Point(15, 240);
        this.dgvLopHoc.Size = new System.Drawing.Size(1150, 330);
        this.dgvLopHoc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvLopHoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvLopHoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvLopHoc.ReadOnly = true;
        this.dgvLopHoc.AllowUserToAddRows = false;
        this.dgvLopHoc.RowHeadersVisible = false;
        this.dgvLopHoc.ColumnHeadersHeight = 35;
        
        this.btnXuatExcel.Text = "Xuất Excel";
        this.btnXuatExcel.Location = new System.Drawing.Point(15, 585);
        this.btnXuatExcel.Size = new System.Drawing.Size(140, 38);
        this.btnXuatExcel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.btnDong.Text = "Đóng cửa sổ";
        this.btnDong.Location = new System.Drawing.Point(1025, 585);
        this.btnDong.Size = new System.Drawing.Size(140, 38);
        this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        this.Controls.Add(this.lblTimKiem);
        this.Controls.Add(this.txtTimKiem);
        this.Controls.Add(this.btnTim);
        this.Controls.Add(this.lblTongLop);
        this.Controls.Add(this.dgvLopHoc);
        this.Controls.Add(this.btnXuatExcel);
        this.Controls.Add(this.btnDong);
    }

    #endregion
}