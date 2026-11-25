using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace TTTA
{
    public class DatabaseHelper
    {
        //file db luon nam canh file .exe, chay tu dau cung dung 1 file
        private static string dbFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "trungtam.db");
        private static string connString = $"Data Source={dbFile}";

        //ten tai khoan dang dang nhap, dung de ghi nguoi thu tien
        public static string NguoiDangNhap = "admin";

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connString);
        }

        //tạo file trungtam.db và tạo thử bảng KhoaHoc
        public static void InitDatabase()
        {
            using (var conn = GetConnection())
            {
                conn.Open(); //nếu chưa có file trungtam.db thì nó tự tạo mới 

                string sql = @"
                    CREATE TABLE IF NOT EXISTS KhoaHoc (
                        MaKhoaHoc INTEGER PRIMARY KEY AUTOINCREMENT,
                        TenKhoaHoc TEXT NOT NULL,
                        MucTieuDauRa TEXT,
                        SoBuoiHoc INTEGER NOT NULL,
                        HocPhiGoc REAL NOT NULL,
                        MoTa TEXT
                    );

                    CREATE TABLE IF NOT EXISTS TaiKhoan (
                        MaTK INTEGER PRIMARY KEY AUTOINCREMENT,
                        TenDangNhap TEXT NOT NULL UNIQUE,
                        MatKhau TEXT NOT NULL,
                        HoTen TEXT NOT NULL,
                        VaiTro TEXT NOT NULL,
                        Email TEXT,
                        TrangThai TEXT DEFAULT 'Hoạt động',
                        NgayTao TEXT
                    );

                    CREATE TABLE IF NOT EXISTS PhongHoc (
                        MaPhong INTEGER PRIMARY KEY AUTOINCREMENT,
                        TenPhong TEXT NOT NULL,
                        SucChua INTEGER NOT NULL,
                        TrangThai TEXT DEFAULT 'Hoat dong'
                    );

                    CREATE TABLE IF NOT EXISTS GiaoVien (
                        MaGV INTEGER PRIMARY KEY AUTOINCREMENT,
                        HoTenGV TEXT NOT NULL,
                        SoDienThoai TEXT,
                        Email TEXT,
                        ChuyenMon TEXT,
                        TrinhDo TEXT
                    );

                    CREATE TABLE IF NOT EXISTS LopHoc (
                        MaLop INTEGER PRIMARY KEY AUTOINCREMENT,
                        TenLop TEXT NOT NULL,
                        MaKhoaHoc INTEGER NOT NULL,
                        MaPhong INTEGER NOT NULL,
                        MaGV INTEGER NOT NULL,
                        ThuHoc TEXT NOT NULL,
                        CaHoc TEXT NOT NULL,
                        NgayKhaiGiang TEXT,
                        SiSoToiDa INTEGER DEFAULT 25,
                        TrangThai TEXT DEFAULT 'Dang mo'
                    );

                    CREATE TABLE IF NOT EXISTS HocVien (
                        MaHV INTEGER PRIMARY KEY AUTOINCREMENT,
                        HoTenHV TEXT NOT NULL,
                        NgaySinh TEXT,
                        GioiTinh TEXT,
                        SoDienThoai TEXT NOT NULL,
                        Email TEXT,
                        DiaChi TEXT,
                        LaHocVienCu INTEGER DEFAULT 0
                    );

                    CREATE TABLE IF NOT EXISTS ChinhSachUuDai (
                        MaUuDai INTEGER PRIMARY KEY AUTOINCREMENT,
                        TenUuDai TEXT NOT NULL,
                        PhanTramGiam REAL NOT NULL,
                        GhiChu TEXT
                    );

                    CREATE TABLE IF NOT EXISTS DangKyHoc (
                        MaDangKy INTEGER PRIMARY KEY AUTOINCREMENT,
                        MaHV INTEGER NOT NULL,
                        MaLop INTEGER NOT NULL,
                        NgayDangKy TEXT NOT NULL,
                        MaUuDai INTEGER,
                        TongHocPhi REAL NOT NULL,
                        SoTienGiam REAL DEFAULT 0,
                        HocPhiPhaiDong REAL NOT NULL,
                        DaDong REAL DEFAULT 0,
                        ConNo REAL NOT NULL,
                        TrangThaiDong TEXT
                    );

                    CREATE TABLE IF NOT EXISTS PhieuThuHocPhi (
                        MaPhieuThu INTEGER PRIMARY KEY AUTOINCREMENT,
                        MaDangKy INTEGER NOT NULL,
                        DotDong INTEGER NOT NULL,
                        NgayThu TEXT NOT NULL,
                        SoTienThu REAL NOT NULL,
                        HinhThucThanhToan TEXT DEFAULT 'Tien mat',
                        NguoiThu TEXT,
                        GhiChu TEXT
                    );

                    CREATE TABLE IF NOT EXISTS DiemDanh (
                        MaDiemDanh INTEGER PRIMARY KEY AUTOINCREMENT,
                        MaLop INTEGER NOT NULL,
                        MaHV INTEGER NOT NULL,
                        NgayDiemDanh TEXT NOT NULL,
                        BuoiSo INTEGER NOT NULL,
                        TrangThai TEXT NOT NULL,
                        DaNhacNho INTEGER DEFAULT 0,
                        GhiChu TEXT
                    );

                    CREATE TABLE IF NOT EXISTS KetQuaHocTap (
                        MaKetQua INTEGER PRIMARY KEY AUTOINCREMENT,
                        MaLop INTEGER NOT NULL,
                        MaHV INTEGER NOT NULL,
                        DiemGiuaKy REAL DEFAULT 0,
                        DiemCuoiKy REAL DEFAULT 0,
                        DiemTrungBinh REAL DEFAULT 0,
                        XepLoai TEXT,
                        DuDieuKienCapChungNhan INTEGER DEFAULT 0,
                        NgayCapChungNhan TEXT
                    );";
                
                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                DamBaoCotEmailTaiKhoan(conn);
                DamBaoCotTrangThaiNgayTaoTaiKhoan(conn);
                DamBaoCotGhiChuPhongHoc(conn);
                DamBaoCotTrangThaiUuDai(conn);
                DamBaoCotTrinhDoGiaoVien(conn);

                //ham them du lieu mau ban dau
                ThemDuLieuMau(conn);
            }
        }

        private static void DamBaoCotTrinhDoGiaoVien(SqliteConnection conn)
        {
            using var check = new SqliteCommand("PRAGMA table_info(GiaoVien)", conn);
            using var reader = check.ExecuteReader();
            bool coTrinhDo = false;
            while (reader.Read())
                if (string.Equals(reader["name"].ToString(), "TrinhDo", StringComparison.OrdinalIgnoreCase))
                    coTrinhDo = true;
            reader.Close();
            if (!coTrinhDo)
            {
                using var alter = new SqliteCommand("ALTER TABLE GiaoVien ADD COLUMN TrinhDo TEXT", conn);
                alter.ExecuteNonQuery();
            }
        }

        private static void DamBaoCotGhiChuPhongHoc(SqliteConnection conn)
        {
            using var check = new SqliteCommand("PRAGMA table_info(PhongHoc)", conn);
            using var reader = check.ExecuteReader();
            bool coGhiChu = false;
            while (reader.Read())
                if (string.Equals(reader["name"].ToString(), "GhiChu", StringComparison.OrdinalIgnoreCase))
                    coGhiChu = true;
            reader.Close();
            if (!coGhiChu)
            {
                using var alter = new SqliteCommand("ALTER TABLE PhongHoc ADD COLUMN GhiChu TEXT", conn);
                alter.ExecuteNonQuery();
            }
        }
        
        
        private static void DamBaoCotTrangThaiUuDai(SqliteConnection conn)
        {
            bool coTrangThai = false;
            using (var cmd = new SqliteCommand("PRAGMA table_info(ChinhSachUuDai)", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (reader["name"].ToString() == "TrangThai")
                    {
                        coTrangThai = true;
                    }
                }
            }

            //1 la dang ap dung, 0 la ngung ap dung
            if (!coTrangThai)
            {
                using (var alter = new SqliteCommand("ALTER TABLE ChinhSachUuDai ADD COLUMN TrangThai INTEGER DEFAULT 1", conn))
                {
                    alter.ExecuteNonQuery();
                }
            }
        }
        
        private static void DamBaoCotEmailTaiKhoan(SqliteConnection conn)
        {
            bool coEmail = false;
            using (var cmd = new SqliteCommand("PRAGMA table_info(TaiKhoan)", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (string.Equals(reader["name"].ToString(), "Email", StringComparison.OrdinalIgnoreCase))
                    {
                        coEmail = true;
                        break;
                    }
                }
            }

            if (!coEmail)
            {
                using var alter = new SqliteCommand("ALTER TABLE TaiKhoan ADD COLUMN Email TEXT", conn);
                alter.ExecuteNonQuery();
            }

            using var update = new SqliteCommand(@"
                UPDATE TaiKhoan SET Email = 'quantri.poly@gmail.com' WHERE TenDangNhap = 'admin' AND (Email IS NULL OR Email = '');
                UPDATE TaiKhoan SET Email = 'letan.poly@gmail.com' WHERE TenDangNhap = 'letan' AND (Email IS NULL OR Email = '');
                UPDATE TaiKhoan SET Email = 'giaovien.poly@gmail.com' WHERE TenDangNhap = 'giaovien' AND (Email IS NULL OR Email = '');
            ", conn);
            update.ExecuteNonQuery();
        }

        private static void DamBaoCotTrangThaiNgayTaoTaiKhoan(SqliteConnection conn)
        {
            var cotHienCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var cmd = new SqliteCommand("PRAGMA table_info(TaiKhoan)", conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    cotHienCo.Add(reader["name"].ToString() ?? "");
            }

            if (!cotHienCo.Contains("TrangThai"))
            {
                using var alter = new SqliteCommand(
                    "ALTER TABLE TaiKhoan ADD COLUMN TrangThai TEXT DEFAULT 'Hoạt động'", conn);
                alter.ExecuteNonQuery();
            }

            if (!cotHienCo.Contains("NgayTao"))
            {
                using var alter = new SqliteCommand("ALTER TABLE TaiKhoan ADD COLUMN NgayTao TEXT", conn);
                alter.ExecuteNonQuery();
            }

            using var update = new SqliteCommand(@"
                UPDATE TaiKhoan SET TrangThai = 'Hoạt động'
                WHERE TrangThai IS NULL OR TrangThai = '';
                UPDATE TaiKhoan SET NgayTao = date('now')
                WHERE NgayTao IS NULL OR NgayTao = '';
            ", conn);
            update.ExecuteNonQuery();
        }

        private static void ThemDuLieuMau(SqliteConnection conn)
        {
            //neu co tai khoan roi thi khong them lai nua
            using (var check = new SqliteCommand("SELECT COUNT(*) FROM TaiKhoan", conn))
            {
                long count = (long)check.ExecuteScalar();
                if (count > 0) return;
            }

            string sqlMau = @"
                INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, VaiTro, Email, TrangThai, NgayTao) VALUES
                ('admin', '123', 'Nguyễn Quản Trị', 'Admin', 'quantri.poly@gmail.com', 'Hoạt động', '2024-01-15'),
                ('gv_minhtuan', '123', 'Trần Minh Tuấn', 'GiaoVien', 'giaovien.poly@gmail.com', 'Hoạt động', '2024-01-20'),
                ('letan_nga', '123', 'Lê Thanh Nga', 'LeTan', 'letan.poly@gmail.com', 'Hoạt động', '2024-02-10'),
                ('gv_huongly', '123', 'Phạm Hương Ly', 'GiaoVien', 'huongly@ttta.edu.vn', 'Hoạt động', '2024-03-05'),
                ('letan_khoa', '123', 'Đỗ Đăng Khoa', 'LeTan', 'khoa@ttta.edu.vn', 'Đã khóa', '2024-04-05'),
                ('letan', '123', 'Lê Thanh Nga', 'LeTan', 'letan.poly@gmail.com', 'Hoạt động', '2024-02-10'),
                ('giaovien', '123', 'Trần Minh Tuấn', 'GiaoVien', 'giaovien.poly@gmail.com', 'Hoạt động', '2024-01-20');

                INSERT INTO KhoaHoc (TenKhoaHoc, MucTieuDauRa, SoBuoiHoc, HocPhiGoc, MoTa) VALUES
                ('TOEIC 550+', 'TOEIC 550', 24, 4500000, 'Luyen thi TOEIC co ban'),
                ('IELTS 6.5+', 'IELTS 6.5', 36, 8500000, 'Luyen thi IELTS cap toc');

                INSERT INTO PhongHoc (TenPhong, SucChua, TrangThai) VALUES
                ('PH-101', 25, 'Hoat dong'),
                ('PH-201', 30, 'Hoat dong');

                INSERT INTO GiaoVien (HoTenGV, SoDienThoai, Email, ChuyenMon) VALUES
                ('Nguyen Thuy Linh', '0912345678', 'linh@ttta.edu.vn', 'IELTS'),
                ('Tran Minh Tuan', '0903456789', 'tuan@ttta.edu.vn', 'TOEIC');

                INSERT INTO ChinhSachUuDai (TenUuDai, PhanTramGiam, GhiChu) VALUES
                ('Khong uu dai', 0, 'Hoc vien moi'),
                ('Hoc vien cu', 10, 'Giam 10% cho hoc vien cu'),
                ('Dang ky nhom', 15, 'Giam 15% nhom 3 nguoi');

                INSERT INTO LopHoc (TenLop, MaKhoaHoc, MaPhong, MaGV, ThuHoc, CaHoc, NgayKhaiGiang, TrangThai) VALUES
                ('IELTS-6.5-K24', 2, 2, 1, 'T2-T4-T6', 'Ca 2 (19:30-21:00)', '2026-05-15', 'Da ket thuc'),
                ('TOEIC-550-K12', 1, 1, 2, 'T3-T5-T7', 'Ca 1 (18:00-19:30)', '2026-05-18', 'Dang hoc');

                INSERT INTO HocVien (HoTenHV, NgaySinh, GioiTinh, SoDienThoai, Email, DiaChi, LaHocVienCu) VALUES
                ('Hoang Anh Dung', '2004-08-12', 'Nam', '0987654321', 'dung@gmail.com', 'TP.HCM', 1),
                ('Tran Mai Phuong', '2003-11-25', 'Nu', '0912889900', 'phuong@gmail.com', 'Dong Nai', 0),
                ('Pham Thuy Hang', '2005-09-19', 'Nu', '0978445566', 'hang@gmail.com', 'Binh Duong', 0);

                INSERT INTO DangKyHoc (MaHV, MaLop, NgayDangKy, MaUuDai, TongHocPhi, SoTienGiam, HocPhiPhaiDong, DaDong, ConNo, TrangThaiDong) VALUES
                (1, 1, '2026-05-01', 2, 8500000, 850000, 7650000, 7650000, 0, 'Hoan tat'),
                (2, 2, '2026-05-02', 1, 4500000, 0, 4500000, 2000000, 2500000, 'Dong nhieu dot'),
                (3, 1, '2026-05-03', 1, 8500000, 0, 8500000, 8500000, 0, 'Hoan tat');

                INSERT INTO PhieuThuHocPhi (MaDangKy, DotDong, NgayThu, SoTienThu, HinhThucThanhToan, NguoiThu, GhiChu) VALUES
                (1, 1, '2026-05-01', 3825000, 'Chuyen khoan', 'letan', 'Thu dot 1 lop IELTS'),
                (2, 1, '2026-05-02', 2000000, 'Tien mat', 'letan', 'Thu dot 1 lop TOEIC'),
                (1, 2, '2026-06-01', 3825000, 'Chuyen khoan', 'letan', 'Thu dot 2 lop IELTS'),
                (3, 1, '2026-05-03', 8500000, 'Tien mat', 'admin', 'Dong du 1 lan');

                INSERT INTO DiemDanh (MaLop, MaHV, NgayDiemDanh, BuoiSo, TrangThai, DaNhacNho, GhiChu) VALUES
                (1, 1, '2026-05-15', 1, 'Co mat', 0, 'Dung gio'),
                (1, 1, '2026-05-18', 2, 'Co mat', 0, ''),
                (1, 1, '2026-05-20', 3, 'Co mat', 0, ''),
                (1, 1, '2026-05-22', 4, 'Co mat', 0, ''),
                (1, 3, '2026-05-15', 1, 'Vang khong phep', 0, 'Nghi buoi 1'),
                (1, 3, '2026-05-18', 2, 'Vang khong phep', 0, 'Nghi buoi 2'),
                (1, 3, '2026-05-20', 3, 'Vang co phep', 1, 'Xin nghi om'),
                (1, 3, '2026-05-22', 4, 'Vang khong phep', 0, 'Vang qua 3 buoi can nhac');

                INSERT INTO KetQuaHocTap (MaLop, MaHV, DiemGiuaKy, DiemCuoiKy, DiemTrungBinh, XepLoai, DuDieuKienCapChungNhan, NgayCapChungNhan) VALUES
                (1, 1, 7.5, 8.0, 7.8, 'Gioi', 1, '2026-08-25'),
                (2, 2, 6.5, 7.0, 6.8, 'Kha', 0, ''),
                (1, 3, 0, 0, 0, 'Cam thi', 0, '');
            ";

            using (var cmd = new SqliteCommand(sqlMau, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}
