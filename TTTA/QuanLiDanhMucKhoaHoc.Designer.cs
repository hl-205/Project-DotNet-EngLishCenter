namespace TTTA;

partial class QuanLiDanhMucKhoaHoc
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label lblTieuDe;
    private System.Windows.Forms.GroupBox grpThongTin;
    private System.Windows.Forms.Label lblTenKhoaHoc;
    private System.Windows.Forms.TextBox txtTenKhoaHoc;
    private System.Windows.Forms.Label lblMucTieu;
    private System.Windows.Forms.TextBox txtMucTieu;
    private System.Windows.Forms.Label lblSoBuoi;
    private System.Windows.Forms.NumericUpDown numSoBuoi;
    private System.Windows.Forms.Label lblHocPhi;
    private System.Windows.Forms.NumericUpDown numHocPhi;
    private System.Windows.Forms.Label lblMoTa;
    private System.Windows.Forms.TextBox txtMoTa;
    private System.Windows.Forms.Label lblBatBuoc;

    private System.Windows.Forms.Button btnThem;
    private System.Windows.Forms.Button btnSua;
    private System.Windows.Forms.Button btnXoa;
    private System.Windows.Forms.Button btnLamMoi;

    private System.Windows.Forms.Label lblTimKiem;
    private System.Windows.Forms.TextBox txtTimKiem;
    private System.Windows.Forms.Button btnTim;

    private System.Windows.Forms.Label lblDanhSach;
    private System.Windows.Forms.DataGridView dgvKhoaHoc;
    private System.Windows.Forms.Label lblTongKhoa;
    private System.Windows.Forms.Button btnXuatExcel;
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
        this.lblTenKhoaHoc = new System.Windows.Forms.Label();
        this.txtTenKhoaHoc = new System.Windows.Forms.TextBox();
        this.lblMucTieu = new System.Windows.Forms.Label();
        this.txtMucTieu = new System.Windows.Forms.TextBox();
        this.lblSoBuoi = new System.Windows.Forms.Label();
        this.numSoBuoi = new System.Windows.Forms.NumericUpDown();
        this.lblHocPhi = new System.Windows.Forms.Label();
        this.numHocPhi = new System.Windows.Forms.NumericUpDown();
        this.lblMoTa = new System.Windows.Forms.Label();
        this.txtMoTa = new System.Windows.Forms.TextBox();
        this.lblBatBuoc = new System.Windows.Forms.Label();

        this.btnThem = new System.Windows.Forms.Button();
        this.btnSua = new System.Windows.Forms.Button();
        this.btnXoa = new System.Windows.Forms.Button();
        this.btnLamMoi = new System.Windows.Forms.Button();

        this.lblTimKiem = new System.Windows.Forms.Label();
        this.txtTimKiem = new System.Windows.Forms.TextBox();
        this.btnTim = new System.Windows.Forms.Button();

        this.lblDanhSach = new System.Windows.Forms.Label();
        this.dgvKhoaHoc = new System.Windows.Forms.DataGridView();
        this.lblTongKhoa = new System.Windows.Forms.Label();
        this.btnXuatExcel = new System.Windows.Forms.Button();
        this.btnDong = new System.Windows.Forms.Button();

        this.grpThongTin.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.numSoBuoi).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.numHocPhi).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.dgvKhoaHoc).BeginInit();
        this.SuspendLayout();

        this.lblTieuDe.Text = "QUẢN LÝ DANH MỤC KHÓA HỌC";
        this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
        this.lblTieuDe.AutoSize = true;
        this.lblTieuDe.AutoSize = false;
        this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblTieuDe.Height = 42;

        this.grpThongTin.Text = "  Thông tin khóa học";
        this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.grpThongTin.ForeColor = System.Drawing.Color.FromArgb(40, 60, 90);
        this.grpThongTin.Location = new System.Drawing.Point(18, 48);
        this.grpThongTin.Size = new System.Drawing.Size(1144, 92);
        this.grpThongTin.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Left
            | System.Windows.Forms.AnchorStyles.Right;

        this.lblTenKhoaHoc.Text = "Tên khóa học (*):";
        this.lblTenKhoaHoc.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblTenKhoaHoc.Location = new System.Drawing.Point(18, 28);
        this.lblTenKhoaHoc.AutoSize = true;
        this.txtTenKhoaHoc.Location = new System.Drawing.Point(145, 25);
        this.txtTenKhoaHoc.Size = new System.Drawing.Size(375, 28);
        this.txtTenKhoaHoc.Font = new System.Drawing.Font("Segoe UI", 9F);

        this.lblMucTieu.Text = "Mục tiêu đầu ra:";
        this.lblMucTieu.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblMucTieu.Location = new System.Drawing.Point(535, 28);
        this.lblMucTieu.AutoSize = true;
        this.txtMucTieu.Location = new System.Drawing.Point(655, 25);
        this.txtMucTieu.Size = new System.Drawing.Size(190, 28);
        this.txtMucTieu.Font = new System.Drawing.Font("Segoe UI", 9F);

        this.lblSoBuoi.Text = "Số buổi học:";
        this.lblSoBuoi.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblSoBuoi.Location = new System.Drawing.Point(858, 28);
        this.lblSoBuoi.AutoSize = true;
        this.numSoBuoi.Location = new System.Drawing.Point(958, 25);
        this.numSoBuoi.Size = new System.Drawing.Size(160, 28);
        this.numSoBuoi.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.numSoBuoi.Minimum = 1;
        this.numSoBuoi.Maximum = 200;
        this.numSoBuoi.Value = 24;

        this.lblHocPhi.Text = "Học phí gốc (*):";
        this.lblHocPhi.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblHocPhi.Location = new System.Drawing.Point(18, 88);
        this.lblHocPhi.AutoSize = true;
        this.numHocPhi.Location = new System.Drawing.Point(155, 84);
        this.numHocPhi.Size = new System.Drawing.Size(280, 28);
        this.numHocPhi.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.numHocPhi.DecimalPlaces = 0;
        this.numHocPhi.ThousandsSeparator = true;
        this.numHocPhi.Minimum = 0;
        this.numHocPhi.Maximum = 500000000;
        this.numHocPhi.Increment = 100000;
        this.numHocPhi.Value = 4500000;
        this.lblHocPhi.Visible = false;
        this.numHocPhi.Visible = false;

        this.lblMoTa.Text = "Mô tả:";
        this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblMoTa.Location = new System.Drawing.Point(460, 88);
        this.lblMoTa.AutoSize = true;
        this.txtMoTa.Location = new System.Drawing.Point(590, 84);
        this.txtMoTa.Size = new System.Drawing.Size(530, 28);
        this.txtMoTa.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.txtMoTa.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Left
            | System.Windows.Forms.AnchorStyles.Right;
        this.lblMoTa.Visible = false;
        this.txtMoTa.Visible = false;

        this.lblBatBuoc.Text = "* Các trường có dấu (*) là bắt buộc nhập. Học phí tính theo đồng.";
        this.lblBatBuoc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
        this.lblBatBuoc.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
        this.lblBatBuoc.Location = new System.Drawing.Point(155, 124);
        this.lblBatBuoc.AutoSize = true;
        this.lblBatBuoc.Visible = false;

        this.grpThongTin.Controls.Add(this.lblTenKhoaHoc);
        this.grpThongTin.Controls.Add(this.txtTenKhoaHoc);
        this.grpThongTin.Controls.Add(this.lblMucTieu);
        this.grpThongTin.Controls.Add(this.txtMucTieu);
        this.grpThongTin.Controls.Add(this.lblSoBuoi);
        this.grpThongTin.Controls.Add(this.numSoBuoi);
        this.grpThongTin.Controls.Add(this.lblHocPhi);
        this.grpThongTin.Controls.Add(this.numHocPhi);
        this.grpThongTin.Controls.Add(this.lblMoTa);
        this.grpThongTin.Controls.Add(this.txtMoTa);
        this.grpThongTin.Controls.Add(this.lblBatBuoc);

        this.btnThem.Text = "+ Thêm";
        this.btnThem.Location = new System.Drawing.Point(18, 150);
        this.btnThem.Size = new System.Drawing.Size(96, 32);
        this.btnThem.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
        this.btnThem.ForeColor = System.Drawing.Color.White;
        this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnThem.FlatAppearance.BorderSize = 0;
        this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnThem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.btnSua.Text = "Sửa";
        this.btnSua.Location = new System.Drawing.Point(122, 150);
        this.btnSua.Size = new System.Drawing.Size(90, 32);
        this.btnSua.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
        this.btnSua.ForeColor = System.Drawing.Color.White;
        this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSua.FlatAppearance.BorderSize = 0;
        this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.btnXoa.Text = "Xóa";
        this.btnXoa.Location = new System.Drawing.Point(222, 150);
        this.btnXoa.Size = new System.Drawing.Size(88, 32);
        this.btnXoa.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
        this.btnXoa.ForeColor = System.Drawing.Color.White;
        this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnXoa.FlatAppearance.BorderSize = 0;
        this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.btnLamMoi.Text = "Làm mới";
        this.btnLamMoi.Location = new System.Drawing.Point(320, 150);
        this.btnLamMoi.Size = new System.Drawing.Size(96, 32);
        this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(108, 117, 125);
        this.btnLamMoi.ForeColor = System.Drawing.Color.White;
        this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnLamMoi.FlatAppearance.BorderSize = 0;
        this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.lblTimKiem.Text = "Tìm kiếm:";
        this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblTimKiem.Location = new System.Drawing.Point(520, 240);
        this.lblTimKiem.AutoSize = true;
        this.lblTimKiem.Visible = false;

        this.txtTimKiem.Location = new System.Drawing.Point(680, 152);
        this.txtTimKiem.Size = new System.Drawing.Size(285, 28);
        this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.txtTimKiem.PlaceholderText = "Nhập tên khóa học cần tìm...";
        this.txtTimKiem.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Left
            | System.Windows.Forms.AnchorStyles.Right;

        this.btnTim.Text = "⌕ Tìm kiếm";
        this.btnTim.Location = new System.Drawing.Point(975, 150);
        this.btnTim.Size = new System.Drawing.Size(120, 32);
        this.btnTim.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
        this.btnTim.ForeColor = System.Drawing.Color.White;
        this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTim.FlatAppearance.BorderSize = 0;
        this.btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnTim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnTim.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

        this.lblDanhSach.Text = "Danh sách khóa học";
        this.lblDanhSach.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblDanhSach.ForeColor = System.Drawing.Color.FromArgb(40, 60, 90);
        this.lblDanhSach.Location = new System.Drawing.Point(18, 194);
        this.lblDanhSach.AutoSize = true;

        this.dgvKhoaHoc.Location = new System.Drawing.Point(18, 222);
        this.dgvKhoaHoc.Size = new System.Drawing.Size(1144, 370);
        this.dgvKhoaHoc.Anchor = System.Windows.Forms.AnchorStyles.Top
            | System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left
            | System.Windows.Forms.AnchorStyles.Right;
        this.dgvKhoaHoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvKhoaHoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvKhoaHoc.MultiSelect = false;
        this.dgvKhoaHoc.ReadOnly = true;
        this.dgvKhoaHoc.AllowUserToAddRows = false;
        this.dgvKhoaHoc.AllowUserToDeleteRows = false;
        this.dgvKhoaHoc.RowHeadersVisible = false;
        this.dgvKhoaHoc.ColumnHeadersHeight = 28;
        this.dgvKhoaHoc.BackgroundColor = System.Drawing.Color.White;
        this.dgvKhoaHoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.dgvKhoaHoc.EnableHeadersVisualStyles = false;
        this.dgvKhoaHoc.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 238, 242);
        this.dgvKhoaHoc.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(35, 45, 60);
        this.dgvKhoaHoc.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.dgvKhoaHoc.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(235, 238, 242);
        this.dgvKhoaHoc.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.dgvKhoaHoc.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(0, 120, 215);
        this.dgvKhoaHoc.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
        this.dgvKhoaHoc.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 249, 255);
        this.dgvKhoaHoc.GridColor = System.Drawing.Color.FromArgb(220, 228, 240);
        this.dgvKhoaHoc.RowTemplate.Height = 24;

        this.lblTongKhoa.Text = "Tổng số: 0 khóa học";
        this.lblTongKhoa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblTongKhoa.ForeColor = System.Drawing.Color.FromArgb(40, 60, 90);
        this.lblTongKhoa.Location = new System.Drawing.Point(18, 606);
        this.lblTongKhoa.AutoSize = true;
        this.lblTongKhoa.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.btnXuatExcel.Text = "Xuất Excel";
        this.btnXuatExcel.Location = new System.Drawing.Point(220, 598);
        this.btnXuatExcel.Size = new System.Drawing.Size(130, 36);
        this.btnXuatExcel.BackColor = System.Drawing.Color.FromArgb(230, 236, 245);
        this.btnXuatExcel.ForeColor = System.Drawing.Color.FromArgb(35, 55, 90);
        this.btnXuatExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnXuatExcel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 215, 235);
        this.btnXuatExcel.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnXuatExcel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnXuatExcel.Visible = false;

        this.btnDong.Text = "Đóng";
        this.btnDong.Location = new System.Drawing.Point(1042, 598);
        this.btnDong.Size = new System.Drawing.Size(120, 36);
        this.btnDong.BackColor = System.Drawing.Color.White;
        this.btnDong.ForeColor = System.Drawing.Color.FromArgb(35, 55, 90);
        this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDong.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 215, 235);
        this.btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDong.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.btnDong.Visible = false;

        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1180, 650);
        this.Text = "Quản lý danh mục khóa học";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.MinimumSize = new System.Drawing.Size(1000, 620);
        this.BackColor = System.Drawing.Color.FromArgb(245, 245, 243);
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
        this.Controls.Add(this.dgvKhoaHoc);
        this.Controls.Add(this.lblTongKhoa);
        this.Controls.Add(this.btnXuatExcel);
        this.Controls.Add(this.btnDong);

        this.grpThongTin.ResumeLayout(false);
        this.grpThongTin.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)this.numSoBuoi).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.numHocPhi).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.dgvKhoaHoc).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}
