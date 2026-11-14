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
    }

    #endregion
}