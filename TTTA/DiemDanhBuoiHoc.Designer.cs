using System.ComponentModel;

namespace TTTA;

partial class DiemDanhBuoiHoc
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    private System.Windows.Forms.GroupBox grpThongTinBuoiHoc;
    private System.Windows.Forms.Label lblLop;
    private System.Windows.Forms.ComboBox cboLopHoc;
    private System.Windows.Forms.Label lblNgay;
    private System.Windows.Forms.DateTimePicker dtpNgayDiemDanh;
    private System.Windows.Forms.Label lblBuoi;
    private System.Windows.Forms.NumericUpDown numBuoiSo;
    private System.Windows.Forms.Button btnTaiDanhSach;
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
        this.Text = "DiemDanhBuoiHoc";
        
        this.grpThongTinBuoiHoc = new System.Windows.Forms.GroupBox();
        this.lblLop = new System.Windows.Forms.Label();
        this.cboLopHoc = new System.Windows.Forms.ComboBox();
        this.lblNgay = new System.Windows.Forms.Label();
        this.dtpNgayDiemDanh = new System.Windows.Forms.DateTimePicker();
        this.lblBuoi = new System.Windows.Forms.Label();
        this.numBuoiSo = new System.Windows.Forms.NumericUpDown();
        this.btnTaiDanhSach = new System.Windows.Forms.Button();
        this.btnLamMoi = new System.Windows.Forms.Button();

        //khung thong tin buoi hoc can diem danh
        this.grpThongTinBuoiHoc.Text = "Thông tin buổi học cần điểm danh";
        this.grpThongTinBuoiHoc.Location = new System.Drawing.Point(15, 15);
        this.grpThongTinBuoiHoc.Size = new System.Drawing.Size(1150, 85);
        this.grpThongTinBuoiHoc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        //chon lop hoc
        this.lblLop.Text = "Chọn lớp học (*):";
        this.lblLop.Location = new System.Drawing.Point(15, 36);
        this.lblLop.AutoSize = true;
        this.cboLopHoc.Location = new System.Drawing.Point(155, 32);
        this.cboLopHoc.Size = new System.Drawing.Size(230, 28);
        this.cboLopHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        //chon ngay diem danh
        this.lblNgay.Text = "Ngày điểm danh:";
        this.lblNgay.Location = new System.Drawing.Point(405, 36);
        this.lblNgay.AutoSize = true;
        this.dtpNgayDiemDanh.Location = new System.Drawing.Point(540, 32);
        this.dtpNgayDiemDanh.Size = new System.Drawing.Size(145, 28);
        this.dtpNgayDiemDanh.Format = System.Windows.Forms.DateTimePickerFormat.Short;

        //chon buoi hoc
        this.lblBuoi.Text = "Buổi số (*):";
        this.lblBuoi.Location = new System.Drawing.Point(705, 36);
        this.lblBuoi.AutoSize = true;
        this.numBuoiSo.Location = new System.Drawing.Point(805, 32);
        this.numBuoiSo.Size = new System.Drawing.Size(70, 28);
        this.numBuoiSo.Minimum = 1;
        this.numBuoiSo.Maximum = 100;
        this.numBuoiSo.Value = 1;

        //nut tai ds lop va lam moi
        this.btnTaiDanhSach.Text = "Tải danh sách";
        this.btnTaiDanhSach.Location = new System.Drawing.Point(895, 30);
        this.btnTaiDanhSach.Size = new System.Drawing.Size(130, 34);

        this.btnLamMoi.Text = "Làm mới";
        this.btnLamMoi.Location = new System.Drawing.Point(1035, 30);
        this.btnLamMoi.Size = new System.Drawing.Size(95, 34);

        this.grpThongTinBuoiHoc.Controls.Add(this.lblLop);
        this.grpThongTinBuoiHoc.Controls.Add(this.cboLopHoc);
        this.grpThongTinBuoiHoc.Controls.Add(this.lblNgay);
        this.grpThongTinBuoiHoc.Controls.Add(this.dtpNgayDiemDanh);
        this.grpThongTinBuoiHoc.Controls.Add(this.lblBuoi);
        this.grpThongTinBuoiHoc.Controls.Add(this.numBuoiSo);
        this.grpThongTinBuoiHoc.Controls.Add(this.btnTaiDanhSach);
        this.grpThongTinBuoiHoc.Controls.Add(this.btnLamMoi);

        //thiet lap cua so form
        this.ClientSize = new System.Drawing.Size(1180, 640);
        this.Controls.Add(this.grpThongTinBuoiHoc);
        this.Text = "Điểm danh học viên theo buổi học";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
    }

    #endregion
}