using System.ComponentModel;

namespace TTTA;

partial class ThuHocPhi
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;
    
    private System.Windows.Forms.GroupBox grpHoSo;
    private System.Windows.Forms.Label lblTimKiem;
    private System.Windows.Forms.TextBox txtTimKiem;
    private System.Windows.Forms.Button btnTim;
    private System.Windows.Forms.Label lblTongNo;
    private System.Windows.Forms.DataGridView dgvHoSo;

    private System.Windows.Forms.GroupBox grpPhieuThu;
    private System.Windows.Forms.Label lblHocVien;
    private System.Windows.Forms.TextBox txtHocVien;
    private System.Windows.Forms.Label lblConNo;
    private System.Windows.Forms.TextBox txtConNo;
    private System.Windows.Forms.Label lblDotDong;
    private System.Windows.Forms.TextBox txtDotDong;
    private System.Windows.Forms.Label lblNgayThu;
    private System.Windows.Forms.DateTimePicker dtpNgayThu;
    private System.Windows.Forms.Label lblSoTien;
    private System.Windows.Forms.NumericUpDown numSoTien;
    private System.Windows.Forms.Label lblHinhThuc;
    private System.Windows.Forms.ComboBox cboHinhThuc;
    private System.Windows.Forms.Label lblNguoiThu;
    private System.Windows.Forms.TextBox txtNguoiThu;
    private System.Windows.Forms.Label lblGhiChu;
    private System.Windows.Forms.TextBox txtGhiChu;

    private System.Windows.Forms.Button btnXacNhan;
    private System.Windows.Forms.Button btnLamMoi;
    
    private System.Windows.Forms.Button btnInBienLai;

    private System.Windows.Forms.GroupBox grpLichSu;
    private System.Windows.Forms.DataGridView dgvLichSu;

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
        this.Text = "ThuHocPhi";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

        this.grpHoSo = new System.Windows.Forms.GroupBox();
        this.lblTimKiem = new System.Windows.Forms.Label();
        this.txtTimKiem = new System.Windows.Forms.TextBox();
        this.btnTim = new System.Windows.Forms.Button();
        this.lblTongNo = new System.Windows.Forms.Label();
        this.dgvHoSo = new System.Windows.Forms.DataGridView();

        this.grpPhieuThu = new System.Windows.Forms.GroupBox();
        this.lblHocVien = new System.Windows.Forms.Label();
        this.txtHocVien = new System.Windows.Forms.TextBox();
        this.lblConNo = new System.Windows.Forms.Label();
        this.txtConNo = new System.Windows.Forms.TextBox();
        this.lblDotDong = new System.Windows.Forms.Label();
        this.txtDotDong = new System.Windows.Forms.TextBox();
        this.lblNgayThu = new System.Windows.Forms.Label();
        this.dtpNgayThu = new System.Windows.Forms.DateTimePicker();
        this.lblSoTien = new System.Windows.Forms.Label();
        this.numSoTien = new System.Windows.Forms.NumericUpDown();
        this.lblHinhThuc = new System.Windows.Forms.Label();
        this.cboHinhThuc = new System.Windows.Forms.ComboBox();
        this.lblNguoiThu = new System.Windows.Forms.Label();
        this.txtNguoiThu = new System.Windows.Forms.TextBox();
        this.lblGhiChu = new System.Windows.Forms.Label();
        this.txtGhiChu = new System.Windows.Forms.TextBox();

        this.btnXacNhan = new System.Windows.Forms.Button();
        this.btnLamMoi = new System.Windows.Forms.Button();
        
        this.btnInBienLai = new System.Windows.Forms.Button();

        this.grpLichSu = new System.Windows.Forms.GroupBox();
        this.dgvLichSu = new System.Windows.Forms.DataGridView();

        this.btnDong = new System.Windows.Forms.Button();

        //khung ds ho so con no
        this.grpHoSo.Text = "Danh sách hồ sơ còn nợ học phí";
        this.grpHoSo.Location = new System.Drawing.Point(15, 12);
        this.grpHoSo.Size = new System.Drawing.Size(1150, 260);
        this.grpHoSo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        this.lblTimKiem.Text = "Tìm học viên:";
        this.lblTimKiem.Location = new System.Drawing.Point(15, 32);
        this.lblTimKiem.AutoSize = true;

        this.txtTimKiem.Location = new System.Drawing.Point(140, 28);
        this.txtTimKiem.Size = new System.Drawing.Size(250, 28);

        this.btnTim.Text = "Tìm kiếm";
        this.btnTim.Location = new System.Drawing.Point(405, 24);
        this.btnTim.Size = new System.Drawing.Size(110, 35);

        this.lblTongNo.Text = "Còn 0 hồ sơ nợ";
        this.lblTongNo.Location = new System.Drawing.Point(540, 32);
        this.lblTongNo.AutoSize = true;
        this.lblTongNo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.dgvHoSo.Location = new System.Drawing.Point(15, 68);
        this.dgvHoSo.Size = new System.Drawing.Size(1120, 177);
        this.dgvHoSo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvHoSo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvHoSo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvHoSo.ReadOnly = true;
        this.dgvHoSo.AllowUserToAddRows = false;
        this.dgvHoSo.RowHeadersVisible = false;

        this.grpHoSo.Controls.Add(this.lblTimKiem);
        this.grpHoSo.Controls.Add(this.txtTimKiem);
        this.grpHoSo.Controls.Add(this.btnTim);
        this.grpHoSo.Controls.Add(this.lblTongNo);
        this.grpHoSo.Controls.Add(this.dgvHoSo);

        //khung nhap thong tin phieu thu
        this.grpPhieuThu.Text = "Thông tin phiếu thu";
        this.grpPhieuThu.Location = new System.Drawing.Point(15, 285);
        this.grpPhieuThu.Size = new System.Drawing.Size(560, 290);

        this.lblHocVien.Text = "Học viên - Lớp:";
        this.lblHocVien.Location = new System.Drawing.Point(15, 34);
        this.lblHocVien.AutoSize = true;
        this.txtHocVien.Location = new System.Drawing.Point(175, 30);
        this.txtHocVien.Size = new System.Drawing.Size(365, 28);
        this.txtHocVien.ReadOnly = true;

        this.lblConNo.Text = "Số tiền còn nợ:";
        this.lblConNo.Location = new System.Drawing.Point(15, 70);
        this.lblConNo.AutoSize = true;
        this.txtConNo.Location = new System.Drawing.Point(175, 66);
        this.txtConNo.Size = new System.Drawing.Size(200, 28);
        this.txtConNo.ReadOnly = true;
        this.txtConNo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.lblDotDong.Text = "Đợt đóng:";
        this.lblDotDong.Location = new System.Drawing.Point(15, 106);
        this.lblDotDong.AutoSize = true;
        this.txtDotDong.Location = new System.Drawing.Point(175, 102);
        this.txtDotDong.Size = new System.Drawing.Size(100, 28);
        this.txtDotDong.ReadOnly = true;

        this.lblNgayThu.Text = "Ngày thu:";
        this.lblNgayThu.Location = new System.Drawing.Point(300, 106);
        this.lblNgayThu.AutoSize = true;
        this.dtpNgayThu.Location = new System.Drawing.Point(395, 102);
        this.dtpNgayThu.Size = new System.Drawing.Size(145, 28);
        this.dtpNgayThu.Format = System.Windows.Forms.DateTimePickerFormat.Short;

        this.lblSoTien.Text = "Số tiền thu (*):";
        this.lblSoTien.Location = new System.Drawing.Point(15, 142);
        this.lblSoTien.AutoSize = true;
        this.numSoTien.Location = new System.Drawing.Point(175, 138);
        this.numSoTien.Size = new System.Drawing.Size(200, 28);
        this.numSoTien.Maximum = 100000000;
        this.numSoTien.Increment = 100000;
        this.numSoTien.ThousandsSeparator = true;

        this.lblHinhThuc.Text = "Hình thức TT:";
        this.lblHinhThuc.Location = new System.Drawing.Point(15, 178);
        this.lblHinhThuc.AutoSize = true;
        this.cboHinhThuc.Location = new System.Drawing.Point(175, 174);
        this.cboHinhThuc.Size = new System.Drawing.Size(200, 28);
        this.cboHinhThuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.lblNguoiThu.Text = "Người thu:";
        this.lblNguoiThu.Location = new System.Drawing.Point(15, 214);
        this.lblNguoiThu.AutoSize = true;
        this.txtNguoiThu.Location = new System.Drawing.Point(175, 210);
        this.txtNguoiThu.Size = new System.Drawing.Size(200, 28);

        this.lblGhiChu.Text = "Ghi chú:";
        this.lblGhiChu.Location = new System.Drawing.Point(15, 250);
        this.lblGhiChu.AutoSize = true;
        this.txtGhiChu.Location = new System.Drawing.Point(175, 246);
        this.txtGhiChu.Size = new System.Drawing.Size(365, 28);

        this.grpPhieuThu.Controls.Add(this.lblHocVien);
        this.grpPhieuThu.Controls.Add(this.txtHocVien);
        this.grpPhieuThu.Controls.Add(this.lblConNo);
        this.grpPhieuThu.Controls.Add(this.txtConNo);
        this.grpPhieuThu.Controls.Add(this.lblDotDong);
        this.grpPhieuThu.Controls.Add(this.txtDotDong);
        this.grpPhieuThu.Controls.Add(this.lblNgayThu);
        this.grpPhieuThu.Controls.Add(this.dtpNgayThu);
        this.grpPhieuThu.Controls.Add(this.lblSoTien);
        this.grpPhieuThu.Controls.Add(this.numSoTien);
        this.grpPhieuThu.Controls.Add(this.lblHinhThuc);
        this.grpPhieuThu.Controls.Add(this.cboHinhThuc);
        this.grpPhieuThu.Controls.Add(this.lblNguoiThu);
        this.grpPhieuThu.Controls.Add(this.txtNguoiThu);
        this.grpPhieuThu.Controls.Add(this.lblGhiChu);
        this.grpPhieuThu.Controls.Add(this.txtGhiChu);

        this.btnXacNhan.Text = "Xác nhận thu tiền";
        this.btnXacNhan.Location = new System.Drawing.Point(15, 590);
        this.btnXacNhan.Size = new System.Drawing.Size(190, 38);
        this.btnXacNhan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.btnLamMoi.Text = "Làm mới";
        this.btnLamMoi.Location = new System.Drawing.Point(215, 590);
        this.btnLamMoi.Size = new System.Drawing.Size(110, 38);
        
        this.btnInBienLai.Text = "In biên lai";
        this.btnInBienLai.Location = new System.Drawing.Point(335, 590);
        this.btnInBienLai.Size = new System.Drawing.Size(150, 38);

        //khung lich su cac lan dong cua ho so dang chon
        this.grpLichSu.Text = "Lịch sử phiếu thu của hồ sơ";
        this.grpLichSu.Location = new System.Drawing.Point(590, 285);
        this.grpLichSu.Size = new System.Drawing.Size(575, 290);
        this.grpLichSu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        this.dgvLichSu.Location = new System.Drawing.Point(15, 30);
        this.dgvLichSu.Size = new System.Drawing.Size(545, 245);
        this.dgvLichSu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvLichSu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvLichSu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvLichSu.ReadOnly = true;
        this.dgvLichSu.AllowUserToAddRows = false;
        this.dgvLichSu.RowHeadersVisible = false;

        this.grpLichSu.Controls.Add(this.dgvLichSu);

        this.btnDong.Text = "Đóng cửa sổ";
        this.btnDong.Location = new System.Drawing.Point(1025, 630);
        this.btnDong.Size = new System.Drawing.Size(140, 38);
        this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        this.Controls.Add(this.grpHoSo);
        this.Controls.Add(this.grpPhieuThu);
        this.Controls.Add(this.btnXacNhan);
        this.Controls.Add(this.btnLamMoi);
        this.Controls.Add(this.btnInBienLai);
        this.Controls.Add(this.grpLichSu);
        this.Controls.Add(this.btnDong);
    }

    #endregion
}