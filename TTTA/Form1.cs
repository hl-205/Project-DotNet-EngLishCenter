using System.Data;

namespace TTTA
{
    public partial class Form1 : Form
    {
        private readonly string _tenDangNhap;
        private string _hoTen;
        private readonly string _vaiTro;

        public bool DaDangXuat { get; private set; }

        public Form1() : this("admin", "Quản trị viên", "Admin")
        {
        }

        public Form1(string tenDangNhap, string hoTen, string vaiTro)
        {
            _tenDangNhap = tenDangNhap;
            _hoTen = hoTen;
            _vaiTro = vaiTro;

            InitializeComponent();
            KhoiTaoGiaoDien();
            DangKySuKien();
        }

        private void KhoiTaoGiaoDien()
        {
            string vaiTroHienThi = _vaiTro switch
            {
                "Admin" => "Quản trị viên",
                "LeTan" => "Lễ tân",
                "GiaoVien" => "Giáo viên",
                _ => _vaiTro
            };

            lblNguoiDung.Text = $"Người dùng: {_tenDangNhap} ({vaiTroHienThi})";
            grpLichHoc.Text = $"  Lịch học trong ngày - {DateTime.Now:dd/MM/yyyy}";

            NapLichHocMau();
            NapThongBaoMau();
            CanChinhTheThongKe();
        }

        private void DangKySuKien()
        {
            Load += (_, _) => CanChinhTheThongKe();
            Resize += (_, _) => CanChinhTheThongKe();
            pnlTheThongKe.Resize += (_, _) => CanChinhTheThongKe();
            grpLichHoc.Resize += (_, _) => CanChinhChanLichHoc();

            btnDangXuat.Click += (_, _) =>
            {
                if (MessageBox.Show("Bạn có muốn đăng xuất?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    DaDangXuat = true;
                    Close();
                }
            };

            btnKhoaMay.Click += (_, _) =>
                MessageBox.Show("Chức năng khóa máy đang được phát triển.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            void ThongBaoChuaLam(string ten)
            {
                MessageBox.Show($"Giao diện \"{ten}\" sẽ được kết nối ở bước sau.",
                    "Chức năng đang phát triển", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            btnThemHV.Click += (_, _) => ThongBaoChuaLam("Thêm học viên");
            btnLopHoc.Click += (_, _) => ThongBaoChuaLam("Lớp học");
            btnThuHocPhi.Click += (_, _) => ThongBaoChuaLam("Thu học phí");
            btnBaoCao.Click += (_, _) => ThongBaoChuaLam("Báo cáo");

            btnQLHocVien.Click += (_, _) => ThongBaoChuaLam("Quản lý Học viên");
            btnQLLopHoc.Click += (_, _) => ThongBaoChuaLam("Quản lý Lớp học");
            btnQLKhoaHoc.Click += (_, _) => MoQuanLyDanhMucKhoaHoc();
            btnQLTaiKhoan.Click += (_, _) => MoQuanLyTaiKhoan();
            btnThuHocPhiBienLai.Click += (_, _) => ThongBaoChuaLam("Thu học phí & Biên lai");
            btnDiemDanh.Click += (_, _) => ThongBaoChuaLam("Điểm danh buổi học");
            btnBaoCaoThongKe.Click += (_, _) => ThongBaoChuaLam("Báo cáo thống kê");
            btnThongTinCaNhan.Click += (_, _) => MoThongTinCaNhan();

            mnuHocVien.Click += (_, _) => ThongBaoChuaLam("Học viên");
            mnuDanhMucPhongHoc.Click += (_, _) => MoQuanLyDanhMucPhongHoc();
            mnuGiangVien.Click += (_, _) => MoQuanLiHoSoGiaoVien();
            mnuHocPhi.Click += (_, _) => ThongBaoChuaLam("Học phí");
            mnuBaoCao.Click += (_, _) => ThongBaoChuaLam("Báo cáo");
            mnuTroGiup.Click += (_, _) =>
                MessageBox.Show("Hệ thống Quản lý Trung tâm Tiếng Anh\nPhiên bản 1.0.4",
                    "Trợ giúp", MessageBoxButtons.OK, MessageBoxIcon.Information);
            mnuHoSo.Click += (_, _) => MoThongTinCaNhan();

            lnkXemTKB.LinkClicked += (_, _) => ThongBaoChuaLam("Thời khóa biểu");
            btnCauHinhThongBao.Click += (_, _) => ThongBaoChuaLam("Cấu hình thông báo");

            KeyPreview = true;
            KeyDown += Form1_KeyDown;
        }

        private void MoThongTinCaNhan()
        {
            using var frm = new FrmThongTinCaNhan(_tenDangNhap);
            if (frm.ShowDialog(this) == DialogResult.OK && frm.DaCapNhat)
            {
                _hoTen = frm.HoTenMoi;
            }
        }

        private void MoQuanLyDanhMucKhoaHoc()
        {
            using var frm = new QuanLiDanhMucKhoaHoc();
            frm.ShowDialog(this);
        }

        private void MoQuanLyDanhMucPhongHoc()
        {
            using var frm = new QuanLiDanhMucPhongHoc();
            frm.ShowDialog(this);
        }

        private void MoQuanLiHoSoGiaoVien()
        {
            using var frm = new QuanLiHoSoGiaoVien();
            frm.ShowDialog(this);
        }

        private void MoQuanLyTaiKhoan()
        {
            if (_vaiTro != "Admin")
            {
                MessageBox.Show("Chỉ Quản trị viên mới được quản lý tài khoản người dùng!",
                    "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var frm = new FrmQuanLyTaiKhoan(_tenDangNhap);
            frm.ShowDialog(this);
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2: btnQLHocVien.PerformClick(); break;
                case Keys.F3: btnQLLopHoc.PerformClick(); break;
                case Keys.F4: btnQLKhoaHoc.PerformClick(); break;
                case Keys.F5: btnQLTaiKhoan.PerformClick(); break;
                case Keys.F6: btnThuHocPhiBienLai.PerformClick(); break;
                case Keys.F7: btnDiemDanh.PerformClick(); break;
                case Keys.F8: btnBaoCaoThongKe.PerformClick(); break;
                case Keys.F9: btnThongTinCaNhan.PerformClick(); break;
            }
        }

        private void CanChinhTheThongKe()
        {
            if (pnlTheThongKe.Width <= 0) return;

            const int gap = 12;
            int cardCount = 4;
            int totalGap = gap * (cardCount - 1);
            int cardWidth = Math.Max(200, (pnlTheThongKe.ClientSize.Width - totalGap) / cardCount);
            int cardHeight = 100;

            Panel[] cards = { cardHocVien, cardLopHoc, cardDoanhThu, cardCanhBao };
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].SetBounds(i * (cardWidth + gap), 4, cardWidth, cardHeight);
            }

            DichIcon(lblCardHVIcon, cardHocVien);
            DichIcon(lblCardLopIcon, cardLopHoc);
            DichIcon(lblCardDTIcon, cardDoanhThu);
            DichIcon(lblCardCBIcon, cardCanhBao);
        }

        private static void DichIcon(Label icon, Panel card)
        {
            icon.Left = Math.Max(card.Width - 56, 180);
            icon.Top = 28;
        }

        private void CanChinhChanLichHoc()
        {
            int bottomY = grpLichHoc.ClientSize.Height - 28;
            lblTongCa.Location = new Point(14, bottomY);
            lnkXemTKB.Location = new Point(grpLichHoc.ClientSize.Width - lnkXemTKB.Width - 18, bottomY);
            dgvLichHoc.Height = Math.Max(80, bottomY - dgvLichHoc.Top - 8);
            dgvLichHoc.Width = Math.Max(100, grpLichHoc.ClientSize.Width - 26);
        }

        private void NapLichHocMau()
        {
            var table = new DataTable();
            table.Columns.Add("Mã Lớp");
            table.Columns.Add("Tên Lớp / Khóa học");
            table.Columns.Add("Phòng");
            table.Columns.Add("Thời gian");
            table.Columns.Add("Giảng viên");
            table.Columns.Add("Trạng thái");

            table.Rows.Add("ENG-B1", "IELTS Intensive 6.5+", "P.302", "17:30 - 19:00", "Mr. David Smith", "Đang học");
            table.Rows.Add("TOE-A2", "TOEIC Foundation", "P.105", "19:15 - 20:45", "Ms. Lan Anh", "Chuẩn bị");
            table.Rows.Add("KID-C1", "Kids Explorer Level 3", "P.201", "08:00 - 09:30", "Cô Minh Thu", "Chưa bắt đầu");
            table.Rows.Add("COM-B2", "Business Communication", "P.401", "14:00 - 15:30", "Mr. John Park", "Chưa bắt đầu");

            dgvLichHoc.DataSource = table;
            lblTongCa.Text = $"Tổng số: {table.Rows.Count} ca dạy được xếp lịch hôm nay";

            dgvLichHoc.CellFormatting -= DgvLichHoc_CellFormatting;
            dgvLichHoc.CellFormatting += DgvLichHoc_CellFormatting;
        }

        private void DgvLichHoc_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvLichHoc.Columns[e.ColumnIndex].HeaderText != "Trạng thái" || e.Value == null)
                return;

            string trangThai = e.Value.ToString() ?? "";
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            switch (trangThai)
            {
                case "Đang học":
                    e.CellStyle.ForeColor = Color.FromArgb(0, 102, 204);
                    break;
                case "Chuẩn bị":
                    e.CellStyle.ForeColor = Color.FromArgb(230, 126, 34);
                    break;
                default:
                    e.CellStyle.ForeColor = Color.FromArgb(120, 120, 120);
                    break;
            }
        }

        private void NapThongBaoMau()
        {
            rtbThongBao.Clear();

            void ThemDong(string tieuDe, string noiDung, Color mauTieuDe)
            {
                rtbThongBao.SelectionStart = rtbThongBao.TextLength;
                rtbThongBao.SelectionColor = mauTieuDe;
                rtbThongBao.SelectionFont = new Font("Segoe UI", 9.25F, FontStyle.Bold);
                rtbThongBao.AppendText("• " + tieuDe + "\n");

                rtbThongBao.SelectionColor = Color.FromArgb(70, 70, 70);
                rtbThongBao.SelectionFont = new Font("Segoe UI", 9F);
                rtbThongBao.AppendText("   " + noiDung + "\n\n");
            }

            ThemDong("Hạn nộp học phí Khóa 05",
                "Nhắc học viên đóng học phí trước 20/" + DateTime.Now.ToString("MM/yyyy") + ".",
                Color.FromArgb(200, 40, 40));

            ThemDong("Sao lưu CSDL tự động",
                "Đã sao lưu thành công lúc 02:00 hôm nay.",
                Color.FromArgb(0, 102, 204));

            ThemDong("Bảo trì máy chủ thi thử",
                "Hệ thống thi thử tạm ngưng 22:00 - 23:00 tối nay.",
                Color.FromArgb(60, 60, 60));
        }
    }
}
