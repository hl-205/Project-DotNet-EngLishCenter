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
                    );";

                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}