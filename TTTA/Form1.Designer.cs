namespace TTTA;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.MenuStrip menuStrip;
    private System.Windows.Forms.ToolStripMenuItem mnuHocVien;
    private System.Windows.Forms.ToolStripMenuItem mnuLopHoc;
    private System.Windows.Forms.ToolStripMenuItem mnuDanhMucPhongHoc;
    private System.Windows.Forms.ToolStripMenuItem mnuGiangVien;
    private System.Windows.Forms.ToolStripMenuItem mnuHocPhi;
    private System.Windows.Forms.ToolStripMenuItem mnuBaoCao;
    private System.Windows.Forms.ToolStripMenuItem mnuTroGiup;
    private System.Windows.Forms.ToolStripMenuItem mnuHoSo;

    private System.Windows.Forms.ToolStrip toolStrip;
    private System.Windows.Forms.ToolStripButton btnThemHV;
    private System.Windows.Forms.ToolStripButton btnLopHoc;
    private System.Windows.Forms.ToolStripButton btnThuHocPhi;
    private System.Windows.Forms.ToolStripButton btnBaoCao;
    private System.Windows.Forms.ToolStripSeparator toolSep1;
    private System.Windows.Forms.ToolStripButton btnKhoaMay;
    private System.Windows.Forms.ToolStripButton btnDangXuat;
    private System.Windows.Forms.ToolStripLabel lblCheDo;

    private System.Windows.Forms.Panel pnlNoiDung;
    private System.Windows.Forms.Panel pnlTheThongKe;
    private System.Windows.Forms.Panel cardHocVien;
    private System.Windows.Forms.Panel cardLopHoc;
    private System.Windows.Forms.Panel cardDoanhThu;
    private System.Windows.Forms.Panel cardCanhBao;

    private System.Windows.Forms.Label lblCardHVTitle;
    private System.Windows.Forms.Label lblCardHVValue;
    private System.Windows.Forms.Label lblCardHVSub;
    private System.Windows.Forms.Label lblCardHVIcon;

    private System.Windows.Forms.Label lblCardLopTitle;
    private System.Windows.Forms.Label lblCardLopValue;
    private System.Windows.Forms.Label lblCardLopSub;
    private System.Windows.Forms.Label lblCardLopIcon;

    private System.Windows.Forms.Label lblCardDTTitle;
    private System.Windows.Forms.Label lblCardDTValue;
    private System.Windows.Forms.Label lblCardDTSub;
    private System.Windows.Forms.Label lblCardDTIcon;

    private System.Windows.Forms.Label lblCardCBTitle;
    private System.Windows.Forms.Label lblCardCBValue;
    private System.Windows.Forms.Label lblCardCBSub;
    private System.Windows.Forms.Label lblCardCBIcon;

    private System.Windows.Forms.GroupBox grpThaoTacNhanh;
    private System.Windows.Forms.TableLayoutPanel tblThaoTac;
    private System.Windows.Forms.Button btnQLHocVien;
    private System.Windows.Forms.Button btnQLLopHoc;
    private System.Windows.Forms.Button btnQLKhoaHoc;
    private System.Windows.Forms.Button btnQLTaiKhoan;
    private System.Windows.Forms.Button btnThuHocPhiBienLai;
    private System.Windows.Forms.Button btnDiemDanh;
    private System.Windows.Forms.Button btnBaoCaoThongKe;
    private System.Windows.Forms.Button btnThongTinCaNhan;

    private System.Windows.Forms.Panel pnlDuoi;
    private System.Windows.Forms.GroupBox grpLichHoc;
    private System.Windows.Forms.DataGridView dgvLichHoc;
    private System.Windows.Forms.Label lblTongCa;
    private System.Windows.Forms.LinkLabel lnkXemTKB;

    private System.Windows.Forms.GroupBox grpThongBao;
    private System.Windows.Forms.RichTextBox rtbThongBao;
    private System.Windows.Forms.Button btnCauHinhThongBao;

    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel lblSanSang;
    private System.Windows.Forms.ToolStripStatusLabel lblNguoiDung;
    private System.Windows.Forms.ToolStripStatusLabel lblServer;
    private System.Windows.Forms.ToolStripStatusLabel lblCaps;
    private System.Windows.Forms.ToolStripStatusLabel lblNum;
    private System.Windows.Forms.ToolStripStatusLabel lblCheDoStatus;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();

        this.menuStrip = new System.Windows.Forms.MenuStrip();
        this.mnuHocVien = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuLopHoc = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuDanhMucPhongHoc = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuGiangVien = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuHocPhi = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuBaoCao = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuTroGiup = new System.Windows.Forms.ToolStripMenuItem();
        this.mnuHoSo = new System.Windows.Forms.ToolStripMenuItem();

        this.toolStrip = new System.Windows.Forms.ToolStrip();
        this.btnThemHV = new System.Windows.Forms.ToolStripButton();
        this.btnLopHoc = new System.Windows.Forms.ToolStripButton();
        this.btnThuHocPhi = new System.Windows.Forms.ToolStripButton();
        this.btnBaoCao = new System.Windows.Forms.ToolStripButton();
        this.toolSep1 = new System.Windows.Forms.ToolStripSeparator();
        this.btnKhoaMay = new System.Windows.Forms.ToolStripButton();
        this.btnDangXuat = new System.Windows.Forms.ToolStripButton();
        this.lblCheDo = new System.Windows.Forms.ToolStripLabel();

        this.pnlNoiDung = new System.Windows.Forms.Panel();
        this.pnlTheThongKe = new System.Windows.Forms.Panel();
        this.cardHocVien = new System.Windows.Forms.Panel();
        this.cardLopHoc = new System.Windows.Forms.Panel();
        this.cardDoanhThu = new System.Windows.Forms.Panel();
        this.cardCanhBao = new System.Windows.Forms.Panel();

        this.lblCardHVTitle = new System.Windows.Forms.Label();
        this.lblCardHVValue = new System.Windows.Forms.Label();
        this.lblCardHVSub = new System.Windows.Forms.Label();
        this.lblCardHVIcon = new System.Windows.Forms.Label();

        this.lblCardLopTitle = new System.Windows.Forms.Label();
        this.lblCardLopValue = new System.Windows.Forms.Label();
        this.lblCardLopSub = new System.Windows.Forms.Label();
        this.lblCardLopIcon = new System.Windows.Forms.Label();

        this.lblCardDTTitle = new System.Windows.Forms.Label();
        this.lblCardDTValue = new System.Windows.Forms.Label();
        this.lblCardDTSub = new System.Windows.Forms.Label();
        this.lblCardDTIcon = new System.Windows.Forms.Label();

        this.lblCardCBTitle = new System.Windows.Forms.Label();
        this.lblCardCBValue = new System.Windows.Forms.Label();
        this.lblCardCBSub = new System.Windows.Forms.Label();
        this.lblCardCBIcon = new System.Windows.Forms.Label();

        this.grpThaoTacNhanh = new System.Windows.Forms.GroupBox();
        this.tblThaoTac = new System.Windows.Forms.TableLayoutPanel();
        this.btnQLHocVien = new System.Windows.Forms.Button();
        this.btnQLLopHoc = new System.Windows.Forms.Button();
        this.btnQLKhoaHoc = new System.Windows.Forms.Button();
        this.btnQLTaiKhoan = new System.Windows.Forms.Button();
        this.btnThuHocPhiBienLai = new System.Windows.Forms.Button();
        this.btnDiemDanh = new System.Windows.Forms.Button();
        this.btnBaoCaoThongKe = new System.Windows.Forms.Button();
        this.btnThongTinCaNhan = new System.Windows.Forms.Button();

        this.pnlDuoi = new System.Windows.Forms.Panel();
        this.grpLichHoc = new System.Windows.Forms.GroupBox();
        this.dgvLichHoc = new System.Windows.Forms.DataGridView();
        this.lblTongCa = new System.Windows.Forms.Label();
        this.lnkXemTKB = new System.Windows.Forms.LinkLabel();

        this.grpThongBao = new System.Windows.Forms.GroupBox();
        this.rtbThongBao = new System.Windows.Forms.RichTextBox();
        this.btnCauHinhThongBao = new System.Windows.Forms.Button();

        this.statusStrip = new System.Windows.Forms.StatusStrip();
        this.lblSanSang = new System.Windows.Forms.ToolStripStatusLabel();
        this.lblNguoiDung = new System.Windows.Forms.ToolStripStatusLabel();
        this.lblServer = new System.Windows.Forms.ToolStripStatusLabel();
        this.lblCaps = new System.Windows.Forms.ToolStripStatusLabel();
        this.lblNum = new System.Windows.Forms.ToolStripStatusLabel();
        this.lblCheDoStatus = new System.Windows.Forms.ToolStripStatusLabel();

        this.menuStrip.SuspendLayout();
        this.toolStrip.SuspendLayout();
        this.pnlNoiDung.SuspendLayout();
        this.pnlTheThongKe.SuspendLayout();
        this.cardHocVien.SuspendLayout();
        this.cardLopHoc.SuspendLayout();
        this.cardDoanhThu.SuspendLayout();
        this.cardCanhBao.SuspendLayout();
        this.grpThaoTacNhanh.SuspendLayout();
        this.tblThaoTac.SuspendLayout();
        this.pnlDuoi.SuspendLayout();
        this.grpLichHoc.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvLichHoc)).BeginInit();
        this.grpThongBao.SuspendLayout();
        this.statusStrip.SuspendLayout();
        this.SuspendLayout();

        // ===== MenuStrip =====
        this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHocVien, this.mnuLopHoc, this.mnuGiangVien,
            this.mnuHocPhi, this.mnuBaoCao, this.mnuTroGiup, this.mnuHoSo
        });
        this.menuStrip.Location = new System.Drawing.Point(0, 0);
        this.menuStrip.Name = "menuStrip";
        this.menuStrip.Size = new System.Drawing.Size(1280, 28);
        this.menuStrip.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.menuStrip.BackColor = System.Drawing.Color.FromArgb(245, 248, 252);

        this.mnuHocVien.Text = "&Học viên";
        this.mnuLopHoc.Text = "&Lớp học";
        this.mnuDanhMucPhongHoc.Text = "Quản lý danh mục phòng học";
        this.mnuLopHoc.DropDownItems.Add(this.mnuDanhMucPhongHoc);
        this.mnuGiangVien.Text = "&Giảng viên";
        this.mnuHocPhi.Text = "&Học phí";
        this.mnuBaoCao.Text = "&Báo cáo";
        this.mnuTroGiup.Text = "Trợ &Giúp";
        this.mnuHoSo.Text = "👤";
        this.mnuHoSo.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
        this.mnuHoSo.ToolTipText = "Hồ sơ người dùng";

        // ===== ToolStrip =====
        this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnThemHV, this.btnLopHoc, this.btnThuHocPhi, this.btnBaoCao,
            this.toolSep1, this.btnKhoaMay, this.btnDangXuat, this.lblCheDo
        });
        this.toolStrip.Location = new System.Drawing.Point(0, 28);
        this.toolStrip.Name = "toolStrip";
        this.toolStrip.Size = new System.Drawing.Size(1280, 36);
        this.toolStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.toolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
        this.toolStrip.BackColor = System.Drawing.Color.FromArgb(236, 242, 248);
        this.toolStrip.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);

        this.btnThemHV.Text = "➕ Thêm HV";
        this.btnThemHV.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.btnLopHoc.Text = "📘 Lớp học";
        this.btnLopHoc.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.btnThuHocPhi.Text = "💰 Thu học phí";
        this.btnThuHocPhi.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.btnBaoCao.Text = "📊 Báo cáo";
        this.btnBaoCao.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.btnKhoaMay.Text = "🔒 Khóa máy";
        this.btnKhoaMay.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
        this.btnDangXuat.Text = "🚪 Đăng xuất";
        this.btnDangXuat.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;

        this.lblCheDo.Text = "Chế độ: MDI Parent  [v1.0.4]";
        this.lblCheDo.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
        this.lblCheDo.ForeColor = System.Drawing.Color.FromArgb(80, 100, 130);
        this.lblCheDo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);

        // ===== Panel nội dung =====
        this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlNoiDung.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
        this.pnlNoiDung.Padding = new System.Windows.Forms.Padding(16, 12, 16, 8);
        this.pnlNoiDung.Controls.Add(this.pnlDuoi);
        this.pnlNoiDung.Controls.Add(this.grpThaoTacNhanh);
        this.pnlNoiDung.Controls.Add(this.pnlTheThongKe);

        // ===== 4 thẻ thống kê =====
        this.pnlTheThongKe.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlTheThongKe.Height = 118;
        this.pnlTheThongKe.Padding = new System.Windows.Forms.Padding(0, 0, 0, 8);
        this.pnlTheThongKe.Controls.Add(this.cardCanhBao);
        this.pnlTheThongKe.Controls.Add(this.cardDoanhThu);
        this.pnlTheThongKe.Controls.Add(this.cardLopHoc);
        this.pnlTheThongKe.Controls.Add(this.cardHocVien);

        TaoTheThongKe(this.cardHocVien, this.lblCardHVTitle, this.lblCardHVValue, this.lblCardHVSub, this.lblCardHVIcon,
            "Tổng số học viên", "1,248", "Đang hoạt động", "🎓",
            System.Drawing.Color.FromArgb(0, 120, 215), 0);
        TaoTheThongKe(this.cardLopHoc, this.lblCardLopTitle, this.lblCardLopValue, this.lblCardLopSub, this.lblCardLopIcon,
            "Số lớp đang mở", "32", "Khóa học 2025 - Kỳ 1", "📚",
            System.Drawing.Color.FromArgb(0, 150, 136), 1);
        TaoTheThongKe(this.cardDoanhThu, this.lblCardDTTitle, this.lblCardDTValue, this.lblCardDTSub, this.lblCardDTIcon,
            "Doanh thu tháng này", "485,200,000 đ", "Tính đến hiện tại", "💵",
            System.Drawing.Color.FromArgb(255, 152, 0), 2);
        TaoTheThongKe(this.cardCanhBao, this.lblCardCBTitle, this.lblCardCBValue, this.lblCardCBSub, this.lblCardCBIcon,
            "Cảnh báo vắng học", "14", "Học viên vắng > 3 buổi", "⚠️",
            System.Drawing.Color.FromArgb(220, 53, 69), 3);
        this.lblCardCBValue.ForeColor = System.Drawing.Color.FromArgb(220, 53, 69);

        // ===== Group thao tác nhanh =====
        this.grpThaoTacNhanh.Dock = System.Windows.Forms.DockStyle.Top;
        this.grpThaoTacNhanh.Height = 210;
        this.grpThaoTacNhanh.Text = "  Chức năng thao tác nhanh";
        this.grpThaoTacNhanh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.grpThaoTacNhanh.ForeColor = System.Drawing.Color.FromArgb(40, 60, 90);
        this.grpThaoTacNhanh.Padding = new System.Windows.Forms.Padding(12, 8, 12, 10);
        this.grpThaoTacNhanh.Controls.Add(this.tblThaoTac);

        this.tblThaoTac.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblThaoTac.ColumnCount = 4;
        this.tblThaoTac.RowCount = 2;
        this.tblThaoTac.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tblThaoTac.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tblThaoTac.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tblThaoTac.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        this.tblThaoTac.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tblThaoTac.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        this.tblThaoTac.Padding = new System.Windows.Forms.Padding(4, 18, 4, 4);

        TaoNutThaoTac(this.btnQLHocVien, "👥  Quản lý Học viên", "Phím tắt: F2");
        TaoNutThaoTac(this.btnQLLopHoc, "🏫  Quản lý Lớp học", "Phím tắt: F3");
        TaoNutThaoTac(this.btnQLKhoaHoc, "📖  Quản lý Khóa học", "Phím tắt: F4");
        TaoNutThaoTac(this.btnQLTaiKhoan, "🔑  Quản lý Tài khoản", "Phím tắt: F5");
        TaoNutThaoTac(this.btnThuHocPhiBienLai, "💳  Thu học phí & Biên lai", "Phím tắt: F6");
        TaoNutThaoTac(this.btnDiemDanh, "✅  Điểm danh buổi học", "Phím tắt: F7");
        TaoNutThaoTac(this.btnBaoCaoThongKe, "📈  Báo cáo thống kê", "Phím tắt: F8");
        TaoNutThaoTac(this.btnThongTinCaNhan, "👤  Thông tin cá nhân", "Phím tắt: F9");

        this.tblThaoTac.Controls.Add(this.btnQLHocVien, 0, 0);
        this.tblThaoTac.Controls.Add(this.btnQLLopHoc, 1, 0);
        this.tblThaoTac.Controls.Add(this.btnQLKhoaHoc, 2, 0);
        this.tblThaoTac.Controls.Add(this.btnQLTaiKhoan, 3, 0);
        this.tblThaoTac.Controls.Add(this.btnThuHocPhiBienLai, 0, 1);
        this.tblThaoTac.Controls.Add(this.btnDiemDanh, 1, 1);
        this.tblThaoTac.Controls.Add(this.btnBaoCaoThongKe, 2, 1);
        this.tblThaoTac.Controls.Add(this.btnThongTinCaNhan, 3, 1);

        // ===== Panel dưới: lịch học + thông báo =====
        this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlDuoi.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
        this.pnlDuoi.Controls.Add(this.grpLichHoc);
        this.pnlDuoi.Controls.Add(this.grpThongBao);

        this.grpThongBao.Dock = System.Windows.Forms.DockStyle.Right;
        this.grpThongBao.Width = 340;
        this.grpThongBao.Text = "  Thông báo hệ thống";
        this.grpThongBao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.grpThongBao.ForeColor = System.Drawing.Color.FromArgb(40, 60, 90);
        this.grpThongBao.Padding = new System.Windows.Forms.Padding(10, 8, 10, 10);
        this.grpThongBao.Controls.Add(this.rtbThongBao);
        this.grpThongBao.Controls.Add(this.btnCauHinhThongBao);

        this.btnCauHinhThongBao.Text = "⚙  Cấu hình thông báo...";
        this.btnCauHinhThongBao.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.btnCauHinhThongBao.Height = 36;
        this.btnCauHinhThongBao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCauHinhThongBao.BackColor = System.Drawing.Color.FromArgb(230, 236, 245);
        this.btnCauHinhThongBao.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnCauHinhThongBao.Cursor = System.Windows.Forms.Cursors.Hand;

        this.rtbThongBao.Dock = System.Windows.Forms.DockStyle.Fill;
        this.rtbThongBao.ReadOnly = true;
        this.rtbThongBao.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.rtbThongBao.BackColor = System.Drawing.Color.White;
        this.rtbThongBao.Font = new System.Drawing.Font("Segoe UI", 9.25F);
        this.rtbThongBao.DetectUrls = false;

        this.grpLichHoc.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpLichHoc.Text = "  Lịch học trong ngày";
        this.grpLichHoc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.grpLichHoc.ForeColor = System.Drawing.Color.FromArgb(40, 60, 90);
        this.grpLichHoc.Padding = new System.Windows.Forms.Padding(10, 8, 14, 10);
        this.grpLichHoc.Controls.Add(this.dgvLichHoc);
        this.grpLichHoc.Controls.Add(this.lblTongCa);
        this.grpLichHoc.Controls.Add(this.lnkXemTKB);

        this.lnkXemTKB.Text = "Xem toàn bộ thời khóa biểu >>";
        this.lnkXemTKB.AutoSize = true;
        this.lnkXemTKB.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lnkXemTKB.LinkColor = System.Drawing.Color.FromArgb(0, 102, 204);
        this.lnkXemTKB.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.lnkXemTKB.Location = new System.Drawing.Point(680, 318);

        this.lblTongCa.Text = "Tổng số: 4 ca dạy được xếp lịch hôm nay";
        this.lblTongCa.AutoSize = true;
        this.lblTongCa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
        this.lblTongCa.ForeColor = System.Drawing.Color.FromArgb(90, 90, 90);
        this.lblTongCa.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.lblTongCa.Location = new System.Drawing.Point(14, 318);

        this.dgvLichHoc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvLichHoc.Location = new System.Drawing.Point(12, 28);
        this.dgvLichHoc.Size = new System.Drawing.Size(870, 280);
        this.dgvLichHoc.BackgroundColor = System.Drawing.Color.White;
        this.dgvLichHoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.dgvLichHoc.AllowUserToAddRows = false;
        this.dgvLichHoc.AllowUserToDeleteRows = false;
        this.dgvLichHoc.ReadOnly = true;
        this.dgvLichHoc.RowHeadersVisible = false;
        this.dgvLichHoc.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvLichHoc.MultiSelect = false;
        this.dgvLichHoc.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvLichHoc.ColumnHeadersHeight = 34;
        this.dgvLichHoc.RowTemplate.Height = 32;
        this.dgvLichHoc.EnableHeadersVisualStyles = false;
        this.dgvLichHoc.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 102, 204);
        this.dgvLichHoc.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
        this.dgvLichHoc.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.dgvLichHoc.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.dgvLichHoc.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 249, 255);
        this.dgvLichHoc.GridColor = System.Drawing.Color.FromArgb(220, 228, 240);

        // ===== StatusStrip =====
        this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblSanSang, this.lblNguoiDung, this.lblServer,
            this.lblCaps, this.lblNum, this.lblCheDoStatus
        });
        this.statusStrip.SizingGrip = false;
        this.statusStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.statusStrip.BackColor = System.Drawing.Color.FromArgb(230, 235, 242);

        this.lblSanSang.Text = "● Sẵn sàng";
        this.lblSanSang.ForeColor = System.Drawing.Color.FromArgb(0, 140, 60);
        this.lblSanSang.Spring = false;
        this.lblSanSang.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
        this.lblSanSang.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
        this.lblSanSang.Margin = new System.Windows.Forms.Padding(4, 3, 8, 2);

        this.lblNguoiDung.Text = "Người dùng: admin (Quản trị viên)";
        this.lblNguoiDung.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
        this.lblNguoiDung.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
        this.lblNguoiDung.Margin = new System.Windows.Forms.Padding(4, 3, 8, 2);

        this.lblServer.Text = "Server: 127.0.0.1:1433  [SQL Server]";
        this.lblServer.Spring = true;
        this.lblServer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this.lblCaps.Text = "CAPS";
        this.lblCaps.Margin = new System.Windows.Forms.Padding(8, 3, 4, 2);
        this.lblNum.Text = "NUM";
        this.lblNum.Margin = new System.Windows.Forms.Padding(4, 3, 4, 2);
        this.lblCheDoStatus.Text = "WinForms Desktop Mode";
        this.lblCheDoStatus.ForeColor = System.Drawing.Color.FromArgb(80, 100, 130);
        this.lblCheDoStatus.Margin = new System.Windows.Forms.Padding(8, 3, 8, 2);

        // ===== Form =====
        this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1280, 780);
        this.Controls.Add(this.pnlNoiDung);
        this.Controls.Add(this.toolStrip);
        this.Controls.Add(this.statusStrip);
        this.Controls.Add(this.menuStrip);
        this.MainMenuStrip = this.menuStrip;
        this.MinimumSize = new System.Drawing.Size(1100, 700);
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Hệ thống Quản lý Trung tâm Tiếng Anh - [Form Chính]";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);

        this.menuStrip.ResumeLayout(false);
        this.menuStrip.PerformLayout();
        this.toolStrip.ResumeLayout(false);
        this.toolStrip.PerformLayout();
        this.pnlNoiDung.ResumeLayout(false);
        this.pnlTheThongKe.ResumeLayout(false);
        this.cardHocVien.ResumeLayout(false);
        this.cardHocVien.PerformLayout();
        this.cardLopHoc.ResumeLayout(false);
        this.cardLopHoc.PerformLayout();
        this.cardDoanhThu.ResumeLayout(false);
        this.cardDoanhThu.PerformLayout();
        this.cardCanhBao.ResumeLayout(false);
        this.cardCanhBao.PerformLayout();
        this.grpThaoTacNhanh.ResumeLayout(false);
        this.tblThaoTac.ResumeLayout(false);
        this.pnlDuoi.ResumeLayout(false);
        this.grpLichHoc.ResumeLayout(false);
        this.grpLichHoc.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvLichHoc)).EndInit();
        this.grpThongBao.ResumeLayout(false);
        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private void TaoTheThongKe(
        System.Windows.Forms.Panel card,
        System.Windows.Forms.Label lblTitle,
        System.Windows.Forms.Label lblValue,
        System.Windows.Forms.Label lblSub,
        System.Windows.Forms.Label lblIcon,
        string title, string value, string sub, string icon,
        System.Drawing.Color accent, int index)
    {
        card.BackColor = System.Drawing.Color.White;
        card.Size = new System.Drawing.Size(300, 100);
        card.Location = new System.Drawing.Point(index * 312, 4);
        card.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
        card.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
        card.Tag = accent;
        card.Paint += Card_Paint;

        lblTitle.Text = title;
        lblTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblTitle.ForeColor = System.Drawing.Color.FromArgb(100, 110, 130);
        lblTitle.AutoSize = true;
        lblTitle.Location = new System.Drawing.Point(16, 12);

        lblValue.Text = value;
        lblValue.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        lblValue.ForeColor = System.Drawing.Color.FromArgb(0, 90, 180);
        lblValue.AutoSize = true;
        lblValue.Location = new System.Drawing.Point(16, 34);

        lblSub.Text = sub;
        lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblSub.ForeColor = System.Drawing.Color.FromArgb(120, 130, 145);
        lblSub.AutoSize = true;
        lblSub.Location = new System.Drawing.Point(18, 72);

        lblIcon.Text = icon;
        lblIcon.Font = new System.Drawing.Font("Segoe UI", 22F);
        lblIcon.AutoSize = true;
        lblIcon.Location = new System.Drawing.Point(240, 28);
        lblIcon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

        card.Controls.Add(lblTitle);
        card.Controls.Add(lblValue);
        card.Controls.Add(lblSub);
        card.Controls.Add(lblIcon);
    }

    private void TaoNutThaoTac(System.Windows.Forms.Button btn, string title, string hotkey)
    {
        btn.Dock = System.Windows.Forms.DockStyle.Fill;
        btn.Margin = new System.Windows.Forms.Padding(6);
        btn.Text = title + "\n" + hotkey;
        btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        btn.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
        btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 215, 235);
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(230, 240, 255);
        btn.BackColor = System.Drawing.Color.White;
        btn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btn.ForeColor = System.Drawing.Color.FromArgb(35, 55, 90);
        btn.Cursor = System.Windows.Forms.Cursors.Hand;
        btn.UseVisualStyleBackColor = false;
    }

    private void Card_Paint(object? sender, System.Windows.Forms.PaintEventArgs e)
    {
        if (sender is not System.Windows.Forms.Panel card) return;

        var accent = card.Tag is System.Drawing.Color c ? c : System.Drawing.Color.SteelBlue;
        using var pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(210, 220, 235));
        e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);

        using var brush = new System.Drawing.SolidBrush(accent);
        e.Graphics.FillRectangle(brush, 0, 0, 5, card.Height);
    }

    #endregion
}
