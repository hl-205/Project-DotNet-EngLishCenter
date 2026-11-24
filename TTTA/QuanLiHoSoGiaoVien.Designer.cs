namespace TTTA;

partial class QuanLiHoSoGiaoVien
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTieuDe, lblMaGV, lblHoTen, lblDienThoai, lblEmail, lblChuyenMon, lblTrinhDo, lblTimKiem, lblDanhSach, lblTong;
    private GroupBox grpThongTin;
    private TextBox txtMaGV, txtHoTen, txtDienThoai, txtEmail, txtTrinhDo, txtTimKiem;
    private ComboBox cboChuyenMon;
    private Button btnThem, btnSua, btnXoa, btnLamMoi, btnTim;
    private DataGridView dgvGiaoVien;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblTieuDe = new Label();
        grpThongTin = new GroupBox();
        lblMaGV = new Label(); txtMaGV = new TextBox();
        lblHoTen = new Label(); txtHoTen = new TextBox();
        lblDienThoai = new Label(); txtDienThoai = new TextBox();
        lblEmail = new Label(); txtEmail = new TextBox();
        lblChuyenMon = new Label(); cboChuyenMon = new ComboBox(); lblTrinhDo = new Label(); txtTrinhDo = new TextBox();
        btnThem = new Button(); btnSua = new Button(); btnXoa = new Button(); btnLamMoi = new Button();
        lblTimKiem = new Label(); txtTimKiem = new TextBox(); btnTim = new Button();
        lblDanhSach = new Label(); dgvGiaoVien = new DataGridView(); lblTong = new Label();
        grpThongTin.SuspendLayout(); ((System.ComponentModel.ISupportInitialize)dgvGiaoVien).BeginInit(); SuspendLayout();

        lblTieuDe.Text = "QU\u1ea2N L\u00dd H\u1ed2 S\u01a0 GI\u00c1O VI\u00caN";
        lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 51, 102);
        lblTieuDe.Dock = DockStyle.Top; lblTieuDe.Height = 48; lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        grpThongTin.Text = "Th\u00f4ng tin gi\u00e1o vi\u00ean";
        grpThongTin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        grpThongTin.ForeColor = System.Drawing.Color.FromArgb(40, 60, 90);
        grpThongTin.SetBounds(18, 52, 1144, 112); grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        TaoLabel(lblMaGV, "M\u00e3 GV:", 16, 29);
        txtMaGV.SetBounds(145, 26, 375, 27); txtMaGV.Font = new System.Drawing.Font("Segoe UI", 9F); txtMaGV.ReadOnly = true;
        TaoLabel(lblHoTen, "H\u1ecd t\u00ean GV (*):", 16, 61);
        txtHoTen.SetBounds(145, 58, 375, 27); txtHoTen.Font = new System.Drawing.Font("Segoe UI", 9F);
        TaoLabel(lblDienThoai, "S\u1ed1 \u0111i\u1ec7n tho\u1ea1i:", 16, 91);
        txtDienThoai.SetBounds(145, 88, 375, 27); txtDienThoai.Font = new System.Drawing.Font("Segoe UI", 9F);
        TaoLabel(lblEmail, "Email:", 535, 29);
        txtEmail.SetBounds(655, 26, 455, 27); txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F); txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        TaoLabel(lblChuyenMon, "Chuy\u00ean m\u00f4n:", 535, 61);
        cboChuyenMon.SetBounds(655, 58, 455, 27); cboChuyenMon.Font = new System.Drawing.Font("Segoe UI", 9F); cboChuyenMon.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cboChuyenMon.Items.AddRange(new object[] { "IELTS", "IELTS Advanced", "TOEIC", "Giao tiep", "Tieng Anh Thieu nhi", "Ngu phap", "Khac" });
        TaoLabel(lblTrinhDo, "Tr\u00ecnh \u0111\u1ed9:", 535, 91);
        txtTrinhDo.SetBounds(655, 88, 455, 27); txtTrinhDo.Font = new System.Drawing.Font("Segoe UI", 9F); txtTrinhDo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpThongTin.Controls.AddRange(new Control[] { lblMaGV, txtMaGV, lblHoTen, txtHoTen, lblDienThoai, txtDienThoai, lblEmail, txtEmail, lblChuyenMon, cboChuyenMon, lblTrinhDo, txtTrinhDo });

        TaoNut(btnThem, "+ Th\u00eam m\u1edbi", 18, 176, 110, Color.FromArgb(40, 167, 69));
        TaoNut(btnSua, "S\u1eeda", 136, 176, 95, Color.FromArgb(0, 123, 255));
        TaoNut(btnXoa, "X\u00f3a", 239, 176, 88, Color.FromArgb(220, 53, 69));
        TaoNut(btnLamMoi, "L\u00e0m m\u1edbi", 335, 176, 105, Color.FromArgb(108, 117, 125));
        lblTimKiem.Text = "T\u00ecm ki\u1ebfm:"; lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F); lblTimKiem.SetBounds(670, 184, 75, 22);
        txtTimKiem.SetBounds(747, 178, 260, 28); txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 9F); txtTimKiem.PlaceholderText = "Nh\u1eadp m\u00e3 ho\u1eb7c h\u1ecd t\u00ean..."; txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTim.Text = "T\u00ecm ki\u1ebfm"; btnTim.SetBounds(1015, 176, 130, 32); btnTim.BackColor = Color.FromArgb(0, 102, 204); btnTim.ForeColor = Color.White; btnTim.FlatStyle = FlatStyle.Flat; btnTim.FlatAppearance.BorderSize = 0; btnTim.Cursor = Cursors.Hand; btnTim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); btnTim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblDanhSach.Text = "Danh s\u00e1ch gi\u00e1o vi\u00ean"; lblDanhSach.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); lblDanhSach.ForeColor = Color.FromArgb(40, 60, 90); lblDanhSach.SetBounds(18, 218, 250, 24);
        dgvGiaoVien.SetBounds(18, 246, 1144, 340); dgvGiaoVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvGiaoVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgvGiaoVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvGiaoVien.MultiSelect = false; dgvGiaoVien.ReadOnly = true; dgvGiaoVien.AllowUserToAddRows = false; dgvGiaoVien.AllowUserToDeleteRows = false; dgvGiaoVien.RowHeadersVisible = false; dgvGiaoVien.ColumnHeadersHeight = 30; dgvGiaoVien.BackgroundColor = Color.White; dgvGiaoVien.BorderStyle = BorderStyle.FixedSingle; dgvGiaoVien.EnableHeadersVisualStyles = false; dgvGiaoVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 238, 242); dgvGiaoVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(35, 45, 60); dgvGiaoVien.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); dgvGiaoVien.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F); dgvGiaoVien.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215); dgvGiaoVien.DefaultCellStyle.SelectionForeColor = Color.White; dgvGiaoVien.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 249, 255); dgvGiaoVien.GridColor = Color.FromArgb(220, 228, 240); dgvGiaoVien.RowTemplate.Height = 28;
        lblTong.Text = "T\u1ed5ng s\u1ed1 gi\u00e1o vi\u00ean: 0"; lblTong.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); lblTong.ForeColor = Color.FromArgb(40, 60, 90); lblTong.SetBounds(18, 600, 280, 24); lblTong.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

        AutoScaleMode = AutoScaleMode.Font; ClientSize = new System.Drawing.Size(1180, 640); Text = "Qu\u1ea3n l\u00fd h\u1ed3 s\u01a1 gi\u00e1o vi\u00ean"; StartPosition = FormStartPosition.CenterParent; MinimumSize = new System.Drawing.Size(1000, 600); BackColor = Color.FromArgb(245, 245, 243); Font = new System.Drawing.Font("Segoe UI", 9F);
        Controls.AddRange(new Control[] { lblTieuDe, grpThongTin, btnThem, btnSua, btnXoa, btnLamMoi, lblTimKiem, txtTimKiem, btnTim, lblDanhSach, dgvGiaoVien, lblTong });
        grpThongTin.ResumeLayout(false); grpThongTin.PerformLayout(); ((System.ComponentModel.ISupportInitialize)dgvGiaoVien).EndInit(); ResumeLayout(false); PerformLayout();
    }

    private static void TaoLabel(Label label, string text, int x, int y)
    {
        label.Text = text; label.Font = new System.Drawing.Font("Segoe UI", 9F); label.SetBounds(x, y, 122, 22);
    }

    private static void TaoNut(Button button, string text, int x, int y, int width, Color color)
    {
        button.Text = text; button.SetBounds(x, y, width, 32); button.BackColor = color; button.ForeColor = Color.White; button.FlatStyle = FlatStyle.Flat; button.FlatAppearance.BorderSize = 0; button.Cursor = Cursors.Hand; button.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
    }
}
