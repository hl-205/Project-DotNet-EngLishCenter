using System.Data;

namespace TTTA
{
    using Microsoft.Data.Sqlite;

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
            DatabaseHelper.NguoiDangNhap = tenDangNhap;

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

            btnCauHinhThongBao.Text = "⟳  Làm mới số liệu";
            TaoMenuChucNang();
            PhanQuyenNut();
            CapNhatManHinhChinh();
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

            btnKhoaMay.Click += (_, _) => KhoaMay();

            btnThemHV.Click += (_, _) => MoChucNang("HocVien");
            btnLopHoc.Click += (_, _) => MoChucNang("LopHoc");
            btnThuHocPhi.Click += (_, _) => MoChucNang("ThuHocPhi");
            btnBaoCao.Click += (_, _) => MoChucNang("BaoCao");

            btnQLHocVien.Click += (_, _) => MoChucNang("HocVien");
            btnQLLopHoc.Click += (_, _) => MoChucNang("LopHoc");
            btnQLKhoaHoc.Click += (_, _) => MoChucNang("KhoaHoc");
            btnQLTaiKhoan.Click += (_, _) => MoQuanLyTaiKhoan();
            btnThuHocPhiBienLai.Click += (_, _) => MoChucNang("ThuHocPhi");
            btnDiemDanh.Click += (_, _) => MoChucNang("DiemDanh");
            btnBaoCaoThongKe.Click += (_, _) => MoChucNang("BaoCao");
            btnThongTinCaNhan.Click += (_, _) => MoThongTinCaNhan();

            mnuDanhMucPhongHoc.Click += (_, _) => MoChucNang("PhongHoc");
            mnuTroGiup.Click += (_, _) =>
                MessageBox.Show("Hệ thống Quản lý Trung tâm Tiếng Anh\nPhiên bản 1.0.4",
                    "Trợ giúp", MessageBoxButtons.OK, MessageBoxIcon.Information);
            mnuHoSo.Click += (_, _) => MoThongTinCaNhan();

            lnkXemTKB.LinkClicked += (_, _) => MoChucNang("XepLich");
            btnCauHinhThongBao.Click += (_, _) => CapNhatManHinhChinh();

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

        //admin dung duoc tat ca, le tan lo hoc vien va hoc phi, giao vien lo diem danh va diem
        private bool CoQuyen(string chucNang)
        {
            if (_vaiTro == "Admin") return true;

            string[] quyenLeTan = { "HocVien", "DangKy", "LopHoc", "XepLich", "ThuHocPhi", "BienLai", "CongNo", "InChungNhan" };
            string[] quyenGiaoVien = { "DiemDanh", "CanhBaoVang", "NhapDiem" };

            if (_vaiTro == "LeTan") return quyenLeTan.Contains(chucNang);
            if (_vaiTro == "GiaoVien") return quyenGiaoVien.Contains(chucNang);
            return false;
        }

        //mo form theo ten chuc nang, dong form xong thi cap nhat lai so lieu man hinh chinh
        private void MoChucNang(string chucNang)
        {
            if (!CoQuyen(chucNang))
            {
                MessageBox.Show("Tài khoản của bạn không có quyền dùng chức năng này!", "Không có quyền",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form frm;
            switch (chucNang)
            {
                case "HocVien": frm = new QuanLyHocVien(); break;
                case "DangKy": frm = new DangKyLopHoc(); break;
                case "UuDai": frm = new ChinhSachUuDai(); break;
                case "LopHoc": frm = new QuanLyLopHoc(); break;
                case "XepLich": frm = new XepLichHoc(); break;
                case "KhoaHoc": frm = new QuanLiDanhMucKhoaHoc(); break;
                case "PhongHoc": frm = new QuanLiDanhMucPhongHoc(); break;
                case "GiaoVien": frm = new QuanLiHoSoGiaoVien(); break;
                case "DiemDanh": frm = new DiemDanhBuoiHoc(); break;
                case "CanhBaoVang": frm = new CanhBaoVangHoc(); break;
                case "NhapDiem": frm = new NhapDiemKetQua(); break;
                case "ThuHocPhi": frm = new ThuHocPhi(); break;
                case "BienLai": frm = new BienLaiHocPhi(); break;
                case "CongNo": frm = new TheoDoiCongNo(); break;
                case "BaoCao": frm = new BaoCaoThongKe(); break;
                case "XetDuyet": frm = new XetDuyetChungNhan(); break;
                case "InChungNhan": frm = new InChungNhan(); break;
                default: return;
            }

            using (frm)
            {
                frm.Shown += (_, _) => BoChonDongMacDinh(frm);
                frm.ShowDialog(this);
            }
            CapNhatManHinhChinh();
        }

        //bang luon tu chon dong dau khi vua mo form, bo chon di cho do nham
        private void BoChonDongMacDinh(Control cha)
        {
            foreach (Control c in cha.Controls)
            {
                if (c is DataGridView dgv)
                {
                    dgv.ClearSelection();
                    dgv.CurrentCell = null;
                }
                BoChonDongMacDinh(c);
            }
        }

        private void ThemMenu(ToolStripMenuItem menuCha, string tenMenu, string chucNang)
        {
            var item = new ToolStripMenuItem(tenMenu);
            item.Enabled = CoQuyen(chucNang);
            item.Click += (_, _) => MoChucNang(chucNang);
            menuCha.DropDownItems.Add(item);
        }

        private void TaoMenuChucNang()
        {
            ThemMenu(mnuHocVien, "Quản lý học viên", "HocVien");
            ThemMenu(mnuHocVien, "Đăng ký lớp học", "DangKy");
            ThemMenu(mnuHocVien, "Chính sách ưu đãi", "UuDai");

            ThemMenu(mnuLopHoc, "Quản lý lớp học", "LopHoc");
            ThemMenu(mnuLopHoc, "Xếp lịch học", "XepLich");
            ThemMenu(mnuLopHoc, "Quản lý khóa học", "KhoaHoc");
            mnuDanhMucPhongHoc.Enabled = CoQuyen("PhongHoc");

            ThemMenu(mnuGiangVien, "Hồ sơ giáo viên", "GiaoVien");
            ThemMenu(mnuGiangVien, "Điểm danh buổi học", "DiemDanh");
            ThemMenu(mnuGiangVien, "Cảnh báo vắng học", "CanhBaoVang");
            ThemMenu(mnuGiangVien, "Nhập điểm và kết quả", "NhapDiem");

            ThemMenu(mnuHocPhi, "Thu học phí", "ThuHocPhi");
            ThemMenu(mnuHocPhi, "Biên lai học phí", "BienLai");
            ThemMenu(mnuHocPhi, "Theo dõi công nợ", "CongNo");

            ThemMenu(mnuBaoCao, "Báo cáo thống kê", "BaoCao");
            ThemMenu(mnuBaoCao, "Xét duyệt chứng nhận", "XetDuyet");
            ThemMenu(mnuBaoCao, "In chứng nhận", "InChungNhan");
        }

        //nut nao khong co quyen thi lam mo di
        private void PhanQuyenNut()
        {
            btnThemHV.Enabled = CoQuyen("HocVien");
            btnLopHoc.Enabled = CoQuyen("LopHoc");
            btnThuHocPhi.Enabled = CoQuyen("ThuHocPhi");
            btnBaoCao.Enabled = CoQuyen("BaoCao");

            btnQLHocVien.Enabled = CoQuyen("HocVien");
            btnQLLopHoc.Enabled = CoQuyen("LopHoc");
            btnQLKhoaHoc.Enabled = CoQuyen("KhoaHoc");
            btnQLTaiKhoan.Enabled = _vaiTro == "Admin";
            btnThuHocPhiBienLai.Enabled = CoQuyen("ThuHocPhi");
            btnDiemDanh.Enabled = CoQuyen("DiemDanh");
            btnBaoCaoThongKe.Enabled = CoQuyen("BaoCao");
        }

        //khoa may: thu nho man hinh, phai dang nhap lai dung tai khoan moi mo lai duoc
        private void KhoaMay()
        {
            FormWindowState trangThaiCu = WindowState;
            WindowState = FormWindowState.Minimized;

            while (true)
            {
                using var frm = new FormDangNhap();
                if (frm.ShowDialog() == DialogResult.OK && frm.TenDangNhap == _tenDangNhap)
                    break;

                if (MessageBox.Show("Cần đăng nhập lại đúng tài khoản " + _tenDangNhap + " để mở khóa.\nBạn có muốn thoát chương trình không?",
                        "Đang khóa máy", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Close();
                    return;
                }
            }

            WindowState = trangThaiCu;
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
            frm.Shown += (_, _) => BoChonDongMacDinh(frm);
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

        //lay cac lop co hoc vao thu cua hom nay, vd T3-T5-T7 thi hoc thu 3
        private void NapLichHocHomNay()
        {
            var table = new DataTable();
            table.Columns.Add("Mã Lớp");
            table.Columns.Add("Tên Lớp / Khóa học");
            table.Columns.Add("Phòng");
            table.Columns.Add("Thời gian");
            table.Columns.Add("Giảng viên");
            table.Columns.Add("Trạng thái");

            string[] thuTrongTuan = { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };
            string homNay = thuTrongTuan[(int)DateTime.Now.DayOfWeek];

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT lh.MaLop, lh.TenLop, kh.TenKhoaHoc, ph.TenPhong, lh.ThuHoc, lh.CaHoc, gv.HoTenGV, lh.TrangThai
                    FROM LopHoc lh
                    JOIN KhoaHoc kh ON lh.MaKhoaHoc = kh.MaKhoaHoc
                    JOIN PhongHoc ph ON lh.MaPhong = ph.MaPhong
                    JOIN GiaoVien gv ON lh.MaGV = gv.MaGV
                    WHERE lh.TrangThai <> 'Da ket thuc'";

                using (var cmd = new SqliteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string[] ngayHoc = reader["ThuHoc"].ToString()!.Split('-');
                        if (!ngayHoc.Contains(homNay)) continue;

                        string trangThai = reader["TrangThai"].ToString() == "Dang hoc" ? "Đang học" : "Đang mở";
                        table.Rows.Add("LH-" + reader["MaLop"], reader["TenLop"] + " / " + reader["TenKhoaHoc"],
                            reader["TenPhong"].ToString(), reader["CaHoc"].ToString(), reader["HoTenGV"].ToString(), trangThai);
                    }
                }
            }

            dgvLichHoc.DataSource = table;
            if (table.Rows.Count == 0)
                lblTongCa.Text = "Hôm nay không có ca học nào";
            else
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
                case "Đang mở":
                    e.CellStyle.ForeColor = Color.FromArgb(230, 126, 34);
                    break;
                default:
                    e.CellStyle.ForeColor = Color.FromArgb(120, 120, 120);
                    break;
            }
        }

        //thong bao lay tu du lieu that: cong no, vang hoc, chung nhan
        private void NapThongBao()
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

            double soHoSoNo = LaySo("SELECT COUNT(*) FROM DangKyHoc WHERE ConNo > 0");
            double tongNo = LaySo("SELECT IFNULL(SUM(ConNo), 0) FROM DangKyHoc");
            double soVang = LaySo(@"SELECT COUNT(*) FROM (SELECT MaLop, MaHV FROM DiemDanh
                                    WHERE TrangThai LIKE 'Vang%' AND DaNhacNho = 0
                                    GROUP BY MaLop, MaHV HAVING COUNT(*) >= 3)");
            double soChoDuyet = LaySo(@"SELECT COUNT(*) FROM KetQuaHocTap kq JOIN LopHoc lh ON kq.MaLop = lh.MaLop
                                        WHERE kq.DuDieuKienCapChungNhan = 0 AND lh.TrangThai = 'Da ket thuc'");

            if (soHoSoNo > 0)
                ThemDong("Công nợ học phí", $"Còn {soHoSoNo} hồ sơ chưa đóng đủ, tổng nợ {tongNo:N0} đ.", Color.FromArgb(200, 40, 40));
            if (soVang > 0)
                ThemDong("Cảnh báo vắng học", $"Có {soVang} học viên vắng từ 3 buổi chưa được nhắc nhở.", Color.FromArgb(230, 126, 34));
            if (soChoDuyet > 0)
                ThemDong("Chứng nhận", $"Có {soChoDuyet} học viên của lớp đã kết thúc chưa được cấp chứng nhận.", Color.FromArgb(0, 102, 204));
            if (rtbThongBao.TextLength == 0)
                ThemDong("Không có thông báo mới", "Mọi thứ đều ổn.", Color.FromArgb(60, 60, 60));
        }

        //dung chung cho cac cau lenh chi tra ve 1 so
        private double LaySo(string sql)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@thang", DateTime.Now.ToString("yyyy-MM"));
                    return Convert.ToDouble(cmd.ExecuteScalar());
                }
            }
        }

        private void NapThongKe()
        {
            lblCardHVValue.Text = LaySo("SELECT COUNT(*) FROM HocVien").ToString();
            lblCardHVSub.Text = "Học viên trong hệ thống";

            lblCardLopValue.Text = LaySo("SELECT COUNT(*) FROM LopHoc WHERE TrangThai <> 'Da ket thuc'").ToString();
            lblCardLopSub.Text = "Lớp đang mở và đang học";

            double doanhThu = LaySo("SELECT IFNULL(SUM(SoTienThu), 0) FROM PhieuThuHocPhi WHERE substr(NgayThu, 1, 7) = @thang");
            lblCardDTValue.Text = doanhThu.ToString("N0") + " đ";
            lblCardDTSub.Text = "Tháng " + DateTime.Now.ToString("MM/yyyy");

            lblCardCBValue.Text = LaySo(@"SELECT COUNT(*) FROM (SELECT MaLop, MaHV FROM DiemDanh
                                          WHERE TrangThai LIKE 'Vang%' GROUP BY MaLop, MaHV HAVING COUNT(*) >= 3)").ToString();
            lblCardCBSub.Text = "Học viên vắng từ 3 buổi";
        }

        //goi lai moi khi dong 1 form con de so lieu luon moi
        private void CapNhatManHinhChinh()
        {
            NapThongKe();
            NapLichHocHomNay();
            NapThongBao();
            CanChinhTheThongKe();
        }
    }
}
