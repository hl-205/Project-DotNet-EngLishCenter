using System.ComponentModel;

namespace TTTA;

partial class XepLichHoc
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;
    
    private System.Windows.Forms.GroupBox grpLopHoc;
    private System.Windows.Forms.DataGridView dgvLopHoc;

    private System.Windows.Forms.GroupBox grpLichMoi;
    private System.Windows.Forms.Label lblTenLop;
    private System.Windows.Forms.TextBox txtTenLop;
    private System.Windows.Forms.Label lblThuHoc;
    private System.Windows.Forms.ComboBox cboThuHoc;
    private System.Windows.Forms.Label lblCaHoc;
    private System.Windows.Forms.ComboBox cboCaHoc;
    private System.Windows.Forms.Label lblPhongHoc;
    private System.Windows.Forms.ComboBox cboPhongHoc;
    private System.Windows.Forms.Label lblGiaoVien;
    private System.Windows.Forms.ComboBox cboGiaoVien;

    private System.Windows.Forms.Button btnKiemTra;
    private System.Windows.Forms.Button btnLuuLich;
    private System.Windows.Forms.Button btnLamMoi;

    private System.Windows.Forms.GroupBox grpXungDot;
    private System.Windows.Forms.Label lblKetQua;
    private System.Windows.Forms.DataGridView dgvXungDot;
    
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
        this.ClientSize = new System.Drawing.Size(1180, 680);
        this.Text = "XepLichHoc";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

        this.grpLopHoc = new System.Windows.Forms.GroupBox();
        this.dgvLopHoc = new System.Windows.Forms.DataGridView();

        this.grpLichMoi = new System.Windows.Forms.GroupBox();
        this.lblTenLop = new System.Windows.Forms.Label();
        this.txtTenLop = new System.Windows.Forms.TextBox();
        this.lblThuHoc = new System.Windows.Forms.Label();
        this.cboThuHoc = new System.Windows.Forms.ComboBox();
        this.lblCaHoc = new System.Windows.Forms.Label();
        this.cboCaHoc = new System.Windows.Forms.ComboBox();
        this.lblPhongHoc = new System.Windows.Forms.Label();
        this.cboPhongHoc = new System.Windows.Forms.ComboBox();
        this.lblGiaoVien = new System.Windows.Forms.Label();
        this.cboGiaoVien = new System.Windows.Forms.ComboBox();

        this.btnKiemTra = new System.Windows.Forms.Button();
        this.btnLuuLich = new System.Windows.Forms.Button();
        this.btnLamMoi = new System.Windows.Forms.Button();

        this.grpXungDot = new System.Windows.Forms.GroupBox();
        this.lblKetQua = new System.Windows.Forms.Label();
        this.dgvXungDot = new System.Windows.Forms.DataGridView();

        this.btnDong = new System.Windows.Forms.Button();

        //bang ds lop dang mo
        this.grpLopHoc.Text = "Chọn lớp cần xếp lịch";
        this.grpLopHoc.Location = new System.Drawing.Point(15, 12);
        this.grpLopHoc.Size = new System.Drawing.Size(1150, 250);
        this.grpLopHoc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        this.dgvLopHoc.Location = new System.Drawing.Point(15, 30);
        this.dgvLopHoc.Size = new System.Drawing.Size(1120, 205);
        this.dgvLopHoc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvLopHoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvLopHoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvLopHoc.ReadOnly = true;
        this.dgvLopHoc.AllowUserToAddRows = false;
        this.dgvLopHoc.RowHeadersVisible = false;

        this.grpLopHoc.Controls.Add(this.dgvLopHoc);

        //khung chon lich moi
        this.grpLichMoi.Text = "Lịch học mới";
        this.grpLichMoi.Location = new System.Drawing.Point(15, 275);
        this.grpLichMoi.Size = new System.Drawing.Size(480, 230);
        this.grpLichMoi.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.lblTenLop.Text = "Lớp đang chọn:";
        this.lblTenLop.Location = new System.Drawing.Point(15, 34);
        this.lblTenLop.AutoSize = true;
        this.txtTenLop.Location = new System.Drawing.Point(160, 30);
        this.txtTenLop.Size = new System.Drawing.Size(300, 28);
        this.txtTenLop.ReadOnly = true;

        this.lblThuHoc.Text = "Lịch học (*):";
        this.lblThuHoc.Location = new System.Drawing.Point(15, 74);
        this.lblThuHoc.AutoSize = true;
        this.cboThuHoc.Location = new System.Drawing.Point(160, 70);
        this.cboThuHoc.Size = new System.Drawing.Size(300, 28);
        this.cboThuHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.lblCaHoc.Text = "Ca học (*):";
        this.lblCaHoc.Location = new System.Drawing.Point(15, 114);
        this.lblCaHoc.AutoSize = true;
        this.cboCaHoc.Location = new System.Drawing.Point(160, 110);
        this.cboCaHoc.Size = new System.Drawing.Size(300, 28);
        this.cboCaHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.lblPhongHoc.Text = "Phòng học:";
        this.lblPhongHoc.Location = new System.Drawing.Point(15, 154);
        this.lblPhongHoc.AutoSize = true;
        this.cboPhongHoc.Location = new System.Drawing.Point(160, 150);
        this.cboPhongHoc.Size = new System.Drawing.Size(300, 28);
        this.cboPhongHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.lblGiaoVien.Text = "Giáo viên:";
        this.lblGiaoVien.Location = new System.Drawing.Point(15, 194);
        this.lblGiaoVien.AutoSize = true;
        this.cboGiaoVien.Location = new System.Drawing.Point(160, 190);
        this.cboGiaoVien.Size = new System.Drawing.Size(300, 28);
        this.cboGiaoVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.grpLichMoi.Controls.Add(this.lblTenLop);
        this.grpLichMoi.Controls.Add(this.txtTenLop);
        this.grpLichMoi.Controls.Add(this.lblThuHoc);
        this.grpLichMoi.Controls.Add(this.cboThuHoc);
        this.grpLichMoi.Controls.Add(this.lblCaHoc);
        this.grpLichMoi.Controls.Add(this.cboCaHoc);
        this.grpLichMoi.Controls.Add(this.lblPhongHoc);
        this.grpLichMoi.Controls.Add(this.cboPhongHoc);
        this.grpLichMoi.Controls.Add(this.lblGiaoVien);
        this.grpLichMoi.Controls.Add(this.cboGiaoVien);

        this.btnKiemTra.Text = "Kiểm tra xung đột";
        this.btnKiemTra.Location = new System.Drawing.Point(15, 520);
        this.btnKiemTra.Size = new System.Drawing.Size(170, 38);
        this.btnKiemTra.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.btnLuuLich.Text = "Lưu lịch học";
        this.btnLuuLich.Location = new System.Drawing.Point(195, 520);
        this.btnLuuLich.Size = new System.Drawing.Size(150, 38);
        this.btnLuuLich.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnLuuLich.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        
        this.btnLamMoi.Text = "Làm mới";
        this.btnLamMoi.Location = new System.Drawing.Point(355, 520);
        this.btnLamMoi.Size = new System.Drawing.Size(110, 38);
        this.btnLamMoi.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        //khung ket qua kiem tra xung dot
        this.grpXungDot.Text = "Kết quả kiểm tra xung đột";
        this.grpXungDot.Location = new System.Drawing.Point(510, 275);
        this.grpXungDot.Size = new System.Drawing.Size(655, 330);
        this.grpXungDot.Anchor =System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        this.lblKetQua.Text = "Chưa kiểm tra xung đột";
        this.lblKetQua.Location = new System.Drawing.Point(15, 32);
        this.lblKetQua.AutoSize = true;
        this.lblKetQua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.dgvXungDot.Location = new System.Drawing.Point(15, 65);
        this.dgvXungDot.Size = new System.Drawing.Size(625, 250);
        this.dgvXungDot.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvXungDot.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvXungDot.ReadOnly = true;
        this.dgvXungDot.AllowUserToAddRows = false;
        this.dgvXungDot.RowHeadersVisible = false;

        this.grpXungDot.Controls.Add(this.lblKetQua);
        this.grpXungDot.Controls.Add(this.dgvXungDot);

        this.btnDong.Text = "Đóng cửa sổ";
        this.btnDong.Location = new System.Drawing.Point(1025, 625);
        this.btnDong.Size = new System.Drawing.Size(140, 38);
        this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        this.Controls.Add(this.grpLopHoc);
        this.Controls.Add(this.grpLichMoi);
        this.Controls.Add(this.btnKiemTra);
        this.Controls.Add(this.btnLuuLich);
        this.Controls.Add(this.btnLamMoi);
        this.Controls.Add(this.grpXungDot);
        this.Controls.Add(this.btnDong);
    }

    #endregion
}