using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class ChinhSachUuDai : Form
{
    private int maUuDaiDangChon = 0;
    
    public ChinhSachUuDai()
    {
        InitializeComponent();
        KhoiTaoDoiTuong();
        TaiDanhSachUuDai();

        dgvUuDai.CellClick += dgvUuDai_CellClick;
        
        btnThem.Click += btnThem_Click;
    }
    
    //khoi tao ds doi tuong ap dung uu dai
    private void KhoiTaoDoiTuong()
    {
        cboDoiTuong.Items.Clear();
        cboDoiTuong.Items.Add("Tất cả học viên");
        cboDoiTuong.Items.Add("Học viên cũ");
        cboDoiTuong.Items.Add("Học viên mới");
        cboDoiTuong.Items.Add("Đăng ký theo nhóm");
        cboDoiTuong.SelectedIndex = 0;
    }

    //tai ds chinh sach uu dai tu database
    private void TaiDanhSachUuDai()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Mã ưu đãi");
        dt.Columns.Add("Tên chương trình ưu đãi");
        dt.Columns.Add("Mức giảm (%)");
        dt.Columns.Add("Ghi chú / Điều kiện");

        int tong = 0;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = "SELECT MaUuDai, TenUuDai, PhanTramGiam, GhiChu FROM ChinhSachUuDai WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                sql += " AND (TenUuDai LIKE @tuKhoa OR GhiChu LIKE @tuKhoa)";
            }

            using (var cmd = new SqliteCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                {
                    cmd.Parameters.AddWithValue("@tuKhoa", "%" + txtTimKiem.Text.Trim() + "%");
                }

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tong++;
                        dt.Rows.Add(
                            "UD-" + reader["MaUuDai"].ToString(),
                            reader["TenUuDai"].ToString(),
                            reader["PhanTramGiam"].ToString(),
                            reader["GhiChu"].ToString()
                        );
                    }
                }
            }
        }

        dgvUuDai.DataSource = dt;
        lblTongUuDai.Text = $"Tổng: {tong} chính sách";
    }

    //xuat thong tin len cac o phia tren khi chon 1 dong trong table
    private void dgvUuDai_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvUuDai.CurrentRow == null) return;

        DataGridViewRow row = dgvUuDai.CurrentRow;
        string maText = row.Cells["Mã ưu đãi"].Value?.ToString() ?? "";
        if (string.IsNullOrEmpty(maText)) return;

        maUuDaiDangChon = Convert.ToInt32(maText.Replace("UD-", ""));
        txtTenUuDai.Text = row.Cells["Tên chương trình ưu đãi"].Value?.ToString() ?? "";

        if (decimal.TryParse(row.Cells["Mức giảm (%)"].Value?.ToString(), out decimal mucGiam))
        {
            numPhanTramGiam.Value = mucGiam;
        }

        txtDieuKien.Text = row.Cells["Ghi chú / Điều kiện"].Value?.ToString() ?? "";
    }
    
    //them uu dai moi
    private void btnThem_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTenUuDai.Text))
        {
            MessageBox.Show("Vui lòng nhập tên chương trình ưu đãi!", "Thông báo");
            return;
        }

        string ghiChu = string.IsNullOrWhiteSpace(txtDieuKien.Text)
            ? cboDoiTuong.Text
            : txtDieuKien.Text.Trim();

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                INSERT INTO ChinhSachUuDai (TenUuDai, PhanTramGiam, GhiChu)
                VALUES (@ten, @phanTram, @ghiChu)";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ten", txtTenUuDai.Text.Trim());
                cmd.Parameters.AddWithValue("@phanTram", (double)numPhanTramGiam.Value);
                cmd.Parameters.AddWithValue("@ghiChu", ghiChu);

                cmd.ExecuteNonQuery();
            }
        }

        TaiDanhSachUuDai();
        MessageBox.Show("Thêm chính sách ưu đãi mới thành công!", "Thông báo");
    }
}