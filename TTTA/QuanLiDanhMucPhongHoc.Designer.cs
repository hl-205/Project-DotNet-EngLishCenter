namespace TTTA;

partial class QuanLiDanhMucPhongHoc
{
    private System.ComponentModel.IContainer components = null!;
    private Label lblTieuDe = null!, lblTenPhong = null!, lblSucChua = null!, lblTrangThai = null!, lblGhiChu = null!, lblTimKiem = null!, lblDanhSach = null!, lblTong = null!;
    private GroupBox grpThongTin = null!;
    private TextBox txtTenPhong = null!, txtGhiChu = null!, txtTimKiem = null!;
    private NumericUpDown numSucChua = null!;
    private ComboBox cboTrangThai = null!;
    private Button btnThem = null!, btnSua = null!, btnXoa = null!, btnLamMoi = null!, btnTim = null!, btnXuatExcel = null!, btnDong = null!;
    private DataGridView dgvPhong = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTieuDe = new Label(); grpThongTin = new GroupBox();
        lblTenPhong = new Label(); txtTenPhong = new TextBox(); lblSucChua = new Label(); numSucChua = new NumericUpDown();
        lblTrangThai = new Label(); cboTrangThai = new ComboBox(); lblGhiChu = new Label(); txtGhiChu = new TextBox();
        btnThem = new Button(); btnSua = new Button(); btnXoa = new Button(); btnLamMoi = new Button();
        lblTimKiem = new Label(); txtTimKiem = new TextBox(); btnTim = new Button(); lblDanhSach = new Label();
        dgvPhong = new DataGridView(); lblTong = new Label(); btnXuatExcel = new Button(); btnDong = new Button();
        grpThongTin.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)numSucChua).BeginInit(); ((System.ComponentModel.ISupportInitialize)dgvPhong).BeginInit(); SuspendLayout();

        lblTieuDe.Text = "QUẢN LÝ DANH MỤC PHÒNG HỌC"; lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(0, 102, 204); lblTieuDe.Dock = DockStyle.Top; lblTieuDe.Height = 42; lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
        grpThongTin.Text = "Thông tin phòng học"; grpThongTin.Font = new Font("Segoe UI", 10F, FontStyle.Bold); grpThongTin.ForeColor = Color.FromArgb(40, 60, 90);
        grpThongTin.Location = new Point(18, 48); grpThongTin.Size = new Size(1144, 116); grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        lblTenPhong.Text = "Tên phòng (*):"; lblTenPhong.Location = new Point(24, 32); lblTenPhong.AutoSize = true; lblTenPhong.Font = new Font("Segoe UI", 9F);
        txtTenPhong.Location = new Point(145, 28); txtTenPhong.Size = new Size(375, 28); txtTenPhong.Font = new Font("Segoe UI", 9F);
        lblSucChua.Text = "Sức chứa (HV):"; lblSucChua.Location = new Point(555, 32); lblSucChua.AutoSize = true; lblSucChua.Font = new Font("Segoe UI", 9F);
        numSucChua.Location = new Point(680, 28); numSucChua.Size = new Size(430, 28); numSucChua.Minimum = 1; numSucChua.Maximum = 500; numSucChua.Value = 25; numSucChua.Font = new Font("Segoe UI", 9F);
        lblTrangThai.Text = "Trạng thái:"; lblTrangThai.Location = new Point(24, 72); lblTrangThai.AutoSize = true; lblTrangThai.Font = new Font("Segoe UI", 9F);
        cboTrangThai.Location = new Point(145, 68); cboTrangThai.Size = new Size(375, 28); cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList; cboTrangThai.Font = new Font("Segoe UI", 9F);
        lblGhiChu.Text = "Ghi chú:"; lblGhiChu.Location = new Point(555, 72); lblGhiChu.AutoSize = true; lblGhiChu.Font = new Font("Segoe UI", 9F);
        txtGhiChu.Location = new Point(680, 68); txtGhiChu.Size = new Size(430, 28); txtGhiChu.Font = new Font("Segoe UI", 9F); txtGhiChu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpThongTin.Controls.AddRange(new Control[] { lblTenPhong, txtTenPhong, lblSucChua, numSucChua, lblTrangThai, cboTrangThai, lblGhiChu, txtGhiChu });

        StyleButton(btnThem, "+ Thêm mới", 18, 174, 100, Color.FromArgb(40, 167, 69), Color.White);
        StyleButton(btnSua, "✎ Sửa", 126, 174, 88, Color.FromArgb(0, 123, 255), Color.White);
        StyleButton(btnXoa, "▣ Xóa", 222, 174, 88, Color.FromArgb(220, 53, 69), Color.White);
        StyleButton(btnLamMoi, "⟳ Làm mới", 318, 174, 105, Color.FromArgb(108, 117, 125), Color.White);
        lblTimKiem.Text = "Tìm kiếm:"; lblTimKiem.Location = new Point(560, 182); lblTimKiem.AutoSize = true; lblTimKiem.Font = new Font("Segoe UI", 9F);
        txtTimKiem.Location = new Point(635, 176); txtTimKiem.Size = new Size(380, 28); txtTimKiem.Font = new Font("Segoe UI", 9F); txtTimKiem.PlaceholderText = "Nhập mã hoặc tên phòng..."; txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        StyleButton(btnTim, "⌕ Tìm kiếm", 1025, 174, 137, Color.FromArgb(0, 102, 204), Color.White); btnTim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblDanhSach.Text = "Danh sách phòng học"; lblDanhSach.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblDanhSach.ForeColor = Color.FromArgb(40, 60, 90); lblDanhSach.Location = new Point(18, 218); lblDanhSach.AutoSize = true;

        dgvPhong.Location = new Point(18, 246); dgvPhong.Size = new Size(1144, 336); dgvPhong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgvPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvPhong.MultiSelect = false;
        dgvPhong.ReadOnly = true; dgvPhong.AllowUserToAddRows = false; dgvPhong.AllowUserToDeleteRows = false; dgvPhong.RowHeadersVisible = false;
        dgvPhong.ColumnHeadersHeight = 30; dgvPhong.BackgroundColor = Color.White; dgvPhong.BorderStyle = BorderStyle.FixedSingle; dgvPhong.EnableHeadersVisualStyles = false;
        dgvPhong.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 238, 242); dgvPhong.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 45, 60); dgvPhong.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvPhong.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 238, 242); dgvPhong.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        dgvPhong.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215); dgvPhong.DefaultCellStyle.SelectionForeColor = Color.White; dgvPhong.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 249, 255); dgvPhong.GridColor = Color.FromArgb(220, 228, 240); dgvPhong.RowTemplate.Height = 26;

        lblTong.Text = "Tổng số phòng: 0"; lblTong.Font = new Font("Segoe UI", 9F, FontStyle.Bold); lblTong.ForeColor = Color.FromArgb(40, 60, 90); lblTong.Location = new Point(18, 598); lblTong.AutoSize = true; lblTong.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        StyleButton(btnXuatExcel, "Xuất Excel", 220, 590, 130, Color.FromArgb(230, 236, 245), Color.FromArgb(35, 55, 90)); btnXuatExcel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDong.Text = "Đóng"; btnDong.Location = new Point(1042, 590); btnDong.Size = new Size(120, 36); btnDong.BackColor = Color.White; btnDong.ForeColor = Color.FromArgb(35, 55, 90); btnDong.FlatStyle = FlatStyle.Flat; btnDong.FlatAppearance.BorderColor = Color.FromArgb(200, 215, 235); btnDong.Font = new Font("Segoe UI", 9F, FontStyle.Bold); btnDong.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; btnDong.Cursor = Cursors.Hand;

        AutoScaleMode = AutoScaleMode.Font; ClientSize = new Size(1180, 650); Text = "Quản lý danh mục phòng học"; StartPosition = FormStartPosition.CenterParent; MinimumSize = new Size(1000, 620); BackColor = Color.FromArgb(245, 245, 243); Font = new Font("Segoe UI", 9F);
        Controls.AddRange(new Control[] { lblTieuDe, grpThongTin, btnThem, btnSua, btnXoa, btnLamMoi, lblTimKiem, txtTimKiem, btnTim, lblDanhSach, dgvPhong, lblTong, btnXuatExcel, btnDong });
        grpThongTin.ResumeLayout(false); grpThongTin.PerformLayout(); ((System.ComponentModel.ISupportInitialize)numSucChua).EndInit(); ((System.ComponentModel.ISupportInitialize)dgvPhong).EndInit(); ResumeLayout(false); PerformLayout();
    }

    private static void StyleButton(Button button, string text, int x, int y, int width, Color back, Color fore)
    {
        button.Text = text; button.Location = new Point(x, y); button.Size = new Size(width, 32); button.BackColor = back; button.ForeColor = fore;
        button.FlatStyle = FlatStyle.Flat; button.FlatAppearance.BorderSize = 0; button.Cursor = Cursors.Hand; button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
    }
}
