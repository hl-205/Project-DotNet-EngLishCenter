using System.ComponentModel;

namespace TTTA;

partial class DangKyLopHoc
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;
    
    private System.Windows.Forms.GroupBox grpThongTin;
    private System.Windows.Forms.Label lblHocVien;
    private System.Windows.Forms.ComboBox cboHocVien;
    private System.Windows.Forms.Label lblLopHoc;
    private System.Windows.Forms.ComboBox cboLopHoc;
    private System.Windows.Forms.Label lblUuDai;
    private System.Windows.Forms.ComboBox cboUuDai;
    private System.Windows.Forms.Label lblNgayDK;
    private System.Windows.Forms.DateTimePicker dtpNgayDangKy;
    private System.Windows.Forms.Label lblHinhThuc;
    private System.Windows.Forms.RadioButton radDongMotLan;
    private System.Windows.Forms.RadioButton radDongNhieuDot;

    private System.Windows.Forms.GroupBox grpHocPhi;
    private System.Windows.Forms.Label lblHocPhiGoc;
    private System.Windows.Forms.TextBox txtHocPhiGoc;
    private System.Windows.Forms.Label lblSoTienGiam;
    private System.Windows.Forms.TextBox txtSoTienGiam;
    private System.Windows.Forms.Label lblPhaiDong;
    private System.Windows.Forms.TextBox txtPhaiDong;
    private System.Windows.Forms.Label lblDot1;
    private System.Windows.Forms.TextBox txtDot1;

    private System.Windows.Forms.Button btnLuu;
    private System.Windows.Forms.Button btnHuyDangKy;
    private System.Windows.Forms.Button btnLamMoi;

    private System.Windows.Forms.Label lblTimKiem;
    private System.Windows.Forms.TextBox txtTimKiem;
    private System.Windows.Forms.Button btnTim;
    private System.Windows.Forms.Label lblTong;

    private System.Windows.Forms.DataGridView dgvDangKy;
    private System.Windows.Forms.Button btnXuatExcel;
    private System.Windows.Forms.Button btnDong;
    
    private System.Windows.Forms.Button btnChuyenThuTien;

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
        this.Text = "DangKyLopHoc";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

        this.grpThongTin = new System.Windows.Forms.GroupBox();
        this.lblHocVien = new System.Windows.Forms.Label();
        this.cboHocVien = new System.Windows.Forms.ComboBox();
        this.lblLopHoc = new System.Windows.Forms.Label();
        this.cboLopHoc = new System.Windows.Forms.ComboBox();
        this.lblUuDai = new System.Windows.Forms.Label();
        this.cboUuDai = new System.Windows.Forms.ComboBox();
        this.lblNgayDK = new System.Windows.Forms.Label();
        this.dtpNgayDangKy = new System.Windows.Forms.DateTimePicker();
        this.lblHinhThuc = new System.Windows.Forms.Label();
        this.radDongMotLan = new System.Windows.Forms.RadioButton();
        this.radDongNhieuDot = new System.Windows.Forms.RadioButton();

        this.grpHocPhi = new System.Windows.Forms.GroupBox();
        this.lblHocPhiGoc = new System.Windows.Forms.Label();
        this.txtHocPhiGoc = new System.Windows.Forms.TextBox();
        this.lblSoTienGiam = new System.Windows.Forms.Label();
        this.txtSoTienGiam = new System.Windows.Forms.TextBox();
        this.lblPhaiDong = new System.Windows.Forms.Label();
        this.txtPhaiDong = new System.Windows.Forms.TextBox();
        this.lblDot1 = new System.Windows.Forms.Label();
        this.txtDot1 = new System.Windows.Forms.TextBox();

        this.btnLuu = new System.Windows.Forms.Button();
        this.btnHuyDangKy = new System.Windows.Forms.Button();
        this.btnLamMoi = new System.Windows.Forms.Button();

        this.lblTimKiem = new System.Windows.Forms.Label();
        this.txtTimKiem = new System.Windows.Forms.TextBox();
        this.btnTim = new System.Windows.Forms.Button();
        this.lblTong = new System.Windows.Forms.Label();

        this.dgvDangKy = new System.Windows.Forms.DataGridView();
        this.btnXuatExcel = new System.Windows.Forms.Button();
        this.btnChuyenThuTien = new System.Windows.Forms.Button();
        this.btnDong = new System.Windows.Forms.Button();

        //khung chon hoc vien, lop hoc, uu dai
        this.grpThongTin.Text = "Thông tin đăng ký";
        this.grpThongTin.Location = new System.Drawing.Point(15, 12);
        this.grpThongTin.Size = new System.Drawing.Size(700, 180);

        this.lblHocVien.Text = "Học viên (*):";
        this.lblHocVien.Location = new System.Drawing.Point(15, 34);
        this.lblHocVien.AutoSize = true;
        this.cboHocVien.Location = new System.Drawing.Point(170, 30);
        this.cboHocVien.Size = new System.Drawing.Size(510, 28);
        this.cboHocVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.lblLopHoc.Text = "Lớp học (*):";
        this.lblLopHoc.Location = new System.Drawing.Point(15, 70);
        this.lblLopHoc.AutoSize = true;
        this.cboLopHoc.Location = new System.Drawing.Point(170, 66);
        this.cboLopHoc.Size = new System.Drawing.Size(510, 28);
        this.cboLopHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.lblUuDai.Text = "Ưu đãi:";
        this.lblUuDai.Location = new System.Drawing.Point(15, 106);
        this.lblUuDai.AutoSize = true;
        this.cboUuDai.Location = new System.Drawing.Point(170, 102);
        this.cboUuDai.Size = new System.Drawing.Size(260, 28);
        this.cboUuDai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.lblNgayDK.Text = "Ngày ĐK:";
        this.lblNgayDK.Location = new System.Drawing.Point(450, 106);
        this.lblNgayDK.AutoSize = true;
        this.dtpNgayDangKy.Location = new System.Drawing.Point(545, 102);
        this.dtpNgayDangKy.Size = new System.Drawing.Size(135, 28);
        this.dtpNgayDangKy.Format = System.Windows.Forms.DateTimePickerFormat.Short;

        this.lblHinhThuc.Text = "Hình thức đóng:";
        this.lblHinhThuc.Location = new System.Drawing.Point(15, 142);
        this.lblHinhThuc.AutoSize = true;
        this.radDongMotLan.Text = "Đóng 1 lần";
        this.radDongMotLan.Location = new System.Drawing.Point(170, 140);
        this.radDongMotLan.AutoSize = true;
        this.radDongNhieuDot.Text = "Đóng nhiều đợt (đợt 1 đóng 50%)";
        this.radDongNhieuDot.Location = new System.Drawing.Point(310, 140);
        this.radDongNhieuDot.AutoSize = true;

        this.grpThongTin.Controls.Add(this.lblHocVien);
        this.grpThongTin.Controls.Add(this.cboHocVien);
        this.grpThongTin.Controls.Add(this.lblLopHoc);
        this.grpThongTin.Controls.Add(this.cboLopHoc);
        this.grpThongTin.Controls.Add(this.lblUuDai);
        this.grpThongTin.Controls.Add(this.cboUuDai);
        this.grpThongTin.Controls.Add(this.lblNgayDK);
        this.grpThongTin.Controls.Add(this.dtpNgayDangKy);
        this.grpThongTin.Controls.Add(this.lblHinhThuc);
        this.grpThongTin.Controls.Add(this.radDongMotLan);
        this.grpThongTin.Controls.Add(this.radDongNhieuDot);

        //khung hien thi hoc phi tu dong tinh
        this.grpHocPhi.Text = "Chi tiết học phí (tự động tính)";
        this.grpHocPhi.Location = new System.Drawing.Point(730, 12);
        this.grpHocPhi.Size = new System.Drawing.Size(435, 180);
        this.grpHocPhi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        this.lblHocPhiGoc.Text = "Học phí gốc:";
        this.lblHocPhiGoc.Location = new System.Drawing.Point(15, 34);
        this.lblHocPhiGoc.AutoSize = true;
        this.txtHocPhiGoc.Location = new System.Drawing.Point(180, 30);
        this.txtHocPhiGoc.Size = new System.Drawing.Size(235, 28);
        this.txtHocPhiGoc.ReadOnly = true;

        this.lblSoTienGiam.Text = "Số tiền giảm:";
        this.lblSoTienGiam.Location = new System.Drawing.Point(15, 70);
        this.lblSoTienGiam.AutoSize = true;
        this.txtSoTienGiam.Location = new System.Drawing.Point(180, 66);
        this.txtSoTienGiam.Size = new System.Drawing.Size(235, 28);
        this.txtSoTienGiam.ReadOnly = true;

        this.lblPhaiDong.Text = "Học phí phải đóng:";
        this.lblPhaiDong.Location = new System.Drawing.Point(15, 106);
        this.lblPhaiDong.AutoSize = true;
        this.txtPhaiDong.Location = new System.Drawing.Point(180, 102);
        this.txtPhaiDong.Size = new System.Drawing.Size(235, 28);
        this.txtPhaiDong.ReadOnly = true;
        this.txtPhaiDong.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.lblDot1.Text = "Số tiền đợt 1:";
        this.lblDot1.Location = new System.Drawing.Point(15, 142);
        this.lblDot1.AutoSize = true;
        this.txtDot1.Location = new System.Drawing.Point(180, 138);
        this.txtDot1.Size = new System.Drawing.Size(235, 28);
        this.txtDot1.ReadOnly = true;

        this.grpHocPhi.Controls.Add(this.lblHocPhiGoc);
        this.grpHocPhi.Controls.Add(this.txtHocPhiGoc);
        this.grpHocPhi.Controls.Add(this.lblSoTienGiam);
        this.grpHocPhi.Controls.Add(this.txtSoTienGiam);
        this.grpHocPhi.Controls.Add(this.lblPhaiDong);
        this.grpHocPhi.Controls.Add(this.txtPhaiDong);
        this.grpHocPhi.Controls.Add(this.lblDot1);
        this.grpHocPhi.Controls.Add(this.txtDot1);

        //cac btn thao tac va tim kiem
        this.btnLuu.Text = "Lưu đăng ký";
        this.btnLuu.Location = new System.Drawing.Point(15, 205);
        this.btnLuu.Size = new System.Drawing.Size(130, 35);

        this.btnHuyDangKy.Text = "Hủy đăng ký";
        this.btnHuyDangKy.Location = new System.Drawing.Point(155, 205);
        this.btnHuyDangKy.Size = new System.Drawing.Size(135, 35);

        this.btnLamMoi.Text = "Làm mới";
        this.btnLamMoi.Location = new System.Drawing.Point(300, 205);
        this.btnLamMoi.Size = new System.Drawing.Size(110, 35);

        this.lblTimKiem.Text = "Tìm học viên:";
        this.lblTimKiem.Location = new System.Drawing.Point(520, 213);
        this.lblTimKiem.AutoSize = true;

        this.txtTimKiem.Location = new System.Drawing.Point(640, 209);
        this.txtTimKiem.Size = new System.Drawing.Size(210, 28);

        this.btnTim.Text = "Tìm kiếm";
        this.btnTim.Location = new System.Drawing.Point(860, 205);
        this.btnTim.Size = new System.Drawing.Size(110, 35);

        this.lblTong.Text = "Tổng: 0 lượt đăng ký";
        this.lblTong.Location = new System.Drawing.Point(985, 213);
        this.lblTong.AutoSize = true;
        this.lblTong.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        //bang ds dang ky
        this.dgvDangKy.Location = new System.Drawing.Point(15, 255);
        this.dgvDangKy.Size = new System.Drawing.Size(1150, 315);
        this.dgvDangKy.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvDangKy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvDangKy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvDangKy.ReadOnly = true;
        this.dgvDangKy.AllowUserToAddRows = false;
        this.dgvDangKy.RowHeadersVisible = false;
        this.dgvDangKy.ColumnHeadersHeight = 35;

        this.btnXuatExcel.Text = "Xuất Excel";
        this.btnXuatExcel.Location = new System.Drawing.Point(15, 585);
        this.btnXuatExcel.Size = new System.Drawing.Size(140, 38);
        this.btnXuatExcel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        
        this.btnChuyenThuTien.Text = "Chuyển sang thu tiền";
        this.btnChuyenThuTien.Location = new System.Drawing.Point(165, 585);
        this.btnChuyenThuTien.Size = new System.Drawing.Size(200, 38);
        this.btnChuyenThuTien.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        
        this.btnDong.Text = "Đóng cửa sổ";
        this.btnDong.Location = new System.Drawing.Point(1025, 585);
        this.btnDong.Size = new System.Drawing.Size(140, 38);
        this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        this.Controls.Add(this.grpThongTin);
        this.Controls.Add(this.grpHocPhi);
        this.Controls.Add(this.btnLuu);
        this.Controls.Add(this.btnHuyDangKy);
        this.Controls.Add(this.btnLamMoi);
        this.Controls.Add(this.lblTimKiem);
        this.Controls.Add(this.txtTimKiem);
        this.Controls.Add(this.btnTim);
        this.Controls.Add(this.lblTong);
        this.Controls.Add(this.dgvDangKy);
        this.Controls.Add(this.btnXuatExcel);
        this.Controls.Add(this.btnChuyenThuTien);
        this.Controls.Add(this.btnDong);
    }

    #endregion
}