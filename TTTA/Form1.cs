// using System;
// using System.Data;
// using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadDuLieuLenBang();
        }

        private void LoadDuLieuLenBang()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM HocVien";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    long soLuongHV = (long)cmd.ExecuteScalar();
                    MessageBox.Show($"Kết nối SQLite thành công! Tổng số học viên hiện có trong DB là: {soLuongHV}");
                }
            }
        }
    }
}