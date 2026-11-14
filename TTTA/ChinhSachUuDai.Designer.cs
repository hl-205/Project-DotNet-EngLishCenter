using System.ComponentModel;

namespace TTTA;

partial class ChinhSachUuDai
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;
    
    private System.Windows.Forms.GroupBox grpThongTin;
    private System.Windows.Forms.Label lblTenUuDai;
    private System.Windows.Forms.TextBox txtTenUuDai;
    private System.Windows.Forms.Label lblPhanTram;
    private System.Windows.Forms.NumericUpDown numPhanTramGiam;
    private System.Windows.Forms.Label lblDoiTuong;
    private System.Windows.Forms.ComboBox cboDoiTuong;
    private System.Windows.Forms.Label lblDieuKien;
    private System.Windows.Forms.TextBox txtDieuKien;
    private System.Windows.Forms.CheckBox chkDangApDung;

    private System.Windows.Forms.Button btnThem;
    private System.Windows.Forms.Button btnSua;
    private System.Windows.Forms.Button btnXoa;
    private System.Windows.Forms.Button btnLamMoi;
    
    private System.Windows.Forms.Label lblTimKiem;
    private System.Windows.Forms.TextBox txtTimKiem;
    private System.Windows.Forms.Button btnTim;
    private System.Windows.Forms.Label lblTongUuDai;
    private System.Windows.Forms.DataGridView dgvUuDai;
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
        this.Text = "ChinhSachUuDai";
        
        this.ClientSize = new System.Drawing.Size(1180, 640);
        this.Text = "Quản lý chính sách ưu đãi học phí";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

        this.grpThongTin = new System.Windows.Forms.GroupBox();
        this.lblTenUuDai = new System.Windows.Forms.Label();
        this.txtTenUuDai = new System.Windows.Forms.TextBox();
        this.lblPhanTram = new System.Windows.Forms.Label();
        this.numPhanTramGiam = new System.Windows.Forms.NumericUpDown();
        this.lblDoiTuong = new System.Windows.Forms.Label();
        this.cboDoiTuong = new System.Windows.Forms.ComboBox();
        this.lblDieuKien = new System.Windows.Forms.Label();
        this.txtDieuKien = new System.Windows.Forms.TextBox();
        this.chkDangApDung = new System.Windows.Forms.CheckBox();

        this.btnThem = new System.Windows.Forms.Button();
        this.btnSua = new System.Windows.Forms.Button();
        this.btnXoa = new System.Windows.Forms.Button();
        this.btnLamMoi = new System.Windows.Forms.Button();

        //khung nhap thong tin chinh sach uu dai
        this.grpThongTin.Text = "Thông tin chính sách ưu đãi";
        this.grpThongTin.Location = new System.Drawing.Point(15, 12);
        this.grpThongTin.Size = new System.Drawing.Size(1150, 130);
        this.grpThongTin.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        //ten chuong trinh uu dai, phan tram giam, doi tuong ap dung
        this.lblTenUuDai.Text = "Tên ưu đãi (*):";
        this.lblTenUuDai.Location = new System.Drawing.Point(15, 34);
        this.lblTenUuDai.AutoSize = true;
        this.txtTenUuDai.Location = new System.Drawing.Point(180, 30);
        this.txtTenUuDai.Size = new System.Drawing.Size(270, 28);

        this.lblPhanTram.Text = "Mức giảm (%):";
        this.lblPhanTram.Location = new System.Drawing.Point(480, 34);
        this.lblPhanTram.AutoSize = true;
        this.numPhanTramGiam.Location = new System.Drawing.Point(635, 30);
        this.numPhanTramGiam.Size = new System.Drawing.Size(85, 28);
        this.numPhanTramGiam.Minimum = 0;
        this.numPhanTramGiam.Maximum = 100;
        this.numPhanTramGiam.Value = 10;

        this.lblDoiTuong.Text = "Đối tượng:";
        this.lblDoiTuong.Location = new System.Drawing.Point(750, 34);
        this.lblDoiTuong.AutoSize = true;
        this.cboDoiTuong.Location = new System.Drawing.Point(875, 30);
        this.cboDoiTuong.Size = new System.Drawing.Size(250, 28);
        this.cboDoiTuong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        //dieu kien ap dung va trang thai ap dung
        this.lblDieuKien.Text = "Điều kiện áp dụng:";
        this.lblDieuKien.Location = new System.Drawing.Point(15, 82);
        this.lblDieuKien.AutoSize = true;
        this.txtDieuKien.Location = new System.Drawing.Point(180, 78);
        this.txtDieuKien.Size = new System.Drawing.Size(665, 28);

        this.chkDangApDung.Text = "Đang áp dụng";
        this.chkDangApDung.Location = new System.Drawing.Point(875, 80);
        this.chkDangApDung.AutoSize = true;
        this.chkDangApDung.Checked = true;

        this.grpThongTin.Controls.Add(this.lblTenUuDai);
        this.grpThongTin.Controls.Add(this.txtTenUuDai);
        this.grpThongTin.Controls.Add(this.lblPhanTram);
        this.grpThongTin.Controls.Add(this.numPhanTramGiam);
        this.grpThongTin.Controls.Add(this.lblDoiTuong);
        this.grpThongTin.Controls.Add(this.cboDoiTuong);
        this.grpThongTin.Controls.Add(this.lblDieuKien);
        this.grpThongTin.Controls.Add(this.txtDieuKien);
        this.grpThongTin.Controls.Add(this.chkDangApDung);

        //cac btn them, sua, xoa, lam moi
        this.btnThem.Text = "Thêm mới";
        this.btnThem.Location = new System.Drawing.Point(15, 155);
        this.btnThem.Size = new System.Drawing.Size(115, 35);

        this.btnSua.Text = "Cập nhật";
        this.btnSua.Location = new System.Drawing.Point(140, 155);
        this.btnSua.Size = new System.Drawing.Size(115, 35);

        this.btnXoa.Text = "Xóa";
        this.btnXoa.Location = new System.Drawing.Point(265, 155);
        this.btnXoa.Size = new System.Drawing.Size(105, 35);

        this.btnLamMoi.Text = "Làm mới";
        this.btnLamMoi.Location = new System.Drawing.Point(380, 155);
        this.btnLamMoi.Size = new System.Drawing.Size(110, 35);

        this.Controls.Add(this.grpThongTin);
        this.Controls.Add(this.btnThem);
        this.Controls.Add(this.btnSua);
        this.Controls.Add(this.btnXoa);
        this.Controls.Add(this.btnLamMoi);
        
        this.lblTimKiem = new System.Windows.Forms.Label();
        this.txtTimKiem = new System.Windows.Forms.TextBox();
        this.btnTim = new System.Windows.Forms.Button();
        this.lblTongUuDai = new System.Windows.Forms.Label();
        this.dgvUuDai = new System.Windows.Forms.DataGridView();
        this.btnXuatExcel = new System.Windows.Forms.Button();
        this.btnDong = new System.Windows.Forms.Button();

        //khu vuc tim kiem va thong ke so luong chinh sach
        this.lblTimKiem.Text = "Tìm tên ưu đãi:";
        this.lblTimKiem.Location = new System.Drawing.Point(520, 163);
        this.lblTimKiem.AutoSize = true;

        this.txtTimKiem.Location = new System.Drawing.Point(675, 159);
        this.txtTimKiem.Size = new System.Drawing.Size(200, 28);

        this.btnTim.Text = "Tìm kiếm";
        this.btnTim.Location = new System.Drawing.Point(885, 155);
        this.btnTim.Size = new System.Drawing.Size(110, 35);

        this.lblTongUuDai.Text = "Tổng: 0 chính sách";
        this.lblTongUuDai.Location = new System.Drawing.Point(1010, 163);
        this.lblTongUuDai.AutoSize = true;
        this.lblTongUuDai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        //bang ds chinh sach uu dai
        this.dgvUuDai.Location = new System.Drawing.Point(15, 205);
        this.dgvUuDai.Size = new System.Drawing.Size(1150, 365);
        this.dgvUuDai.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvUuDai.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvUuDai.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvUuDai.ReadOnly = true;
        this.dgvUuDai.AllowUserToAddRows = false;
        this.dgvUuDai.RowHeadersVisible = false;
        this.dgvUuDai.ColumnHeadersHeight = 35;

        //nut xuat excel va dong form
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
        this.Controls.Add(this.lblTongUuDai);
        this.Controls.Add(this.dgvUuDai);
        this.Controls.Add(this.btnXuatExcel);
        this.Controls.Add(this.btnDong);
    }

    #endregion
}