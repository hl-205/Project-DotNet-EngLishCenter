using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace TTTA
{
    public class DatabaseHelper
    {
        private static string dbFile = "trungtam.db";
        private static string connString = $"Data Source={dbFile}";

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
                        HocPhi REAL NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS TaiKhoan (
                        MaTK INTEGER PRIMARY KEY AUTOINCREMENT,
                        TenDangNhap TEXT NOT NULL UNIQUE,
                        MatKhau TEXT NOT NULL,
                        HoTen TEXT NOT NULL,
                        VaiTro TEXT NOT NULL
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
                        ChuyenMon TEXT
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
            }
        }
    }
}