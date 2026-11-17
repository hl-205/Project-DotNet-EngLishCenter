using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class QuanLiDanhMucPhongHoc : Form
{
    private int maPhongDangChon;

    public QuanLiDanhMucPhongHoc()
    {
        InitializeComponent();
        cboTrangThai.Items.AddRange(new object[] { "Hoạt động", "Đang sửa chữa" });
        cboTrangThai.SelectedIndex = 0;
        TaiDanhSachPhong();
        btnThem.Click += btnThem_Click;
        btnSua.Click += btnSua_Click;
        btnXoa.Click += btnXoa_Click;
        btnLamMoi.Click += (_, _) => LamMoi();
        btnTim.Click += (_, _) => TaiDanhSachPhong();
        btnDong.Click += (_, _) => Close();
        btnXuatExcel.Click += btnXuatExcel_Click;
        dgvPhong.CellClick += dgvPhong_CellClick;
        txtTimKiem.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { TaiDanhSachPhong(); e.SuppressKeyPress = true; } };
    }

    private void TaiDanhSachPhong()
    {
        var dt = new DataTable();
        dt.Columns.Add("MaPhong", typeof(int)); dt.Columns.Add("STT", typeof(int));
        dt.Columns.Add("Mã phòng"); dt.Columns.Add("Tên phòng"); dt.Columns.Add("Sức chứa", typeof(int));
        dt.Columns.Add("Trạng thái"); dt.Columns.Add("Ghi chú");
        int stt = 0;
        using var conn = DatabaseHelper.GetConnection(); conn.Open();
        string sql = @"SELECT MaPhong, TenPhong, SucChua, TrangThai, IFNULL(GhiChu, '') AS GhiChu
                       FROM PhongHoc WHERE 1=1";
        if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
            sql += " AND (CAST(MaPhong AS TEXT) LIKE @q OR ('PH-' || printf('%03d', MaPhong)) LIKE @q OR TenPhong LIKE @q OR IFNULL(GhiChu,'') LIKE @q)";
        sql += " ORDER BY MaPhong";
        using var cmd = new SqliteCommand(sql, conn);
        if (!string.IsNullOrWhiteSpace(txtTimKiem.Text)) cmd.Parameters.AddWithValue("@q", "%" + txtTimKiem.Text.Trim() + "%");
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            int id = Convert.ToInt32(rd["MaPhong"]);
            string trangThai = rd["TrangThai"].ToString() ?? "Hoạt động";
            if (trangThai.Equals("Hoat dong", StringComparison.OrdinalIgnoreCase)) trangThai = "Hoạt động";
            dt.Rows.Add(id, ++stt, $"PH-{id:000}", rd["TenPhong"].ToString(), Convert.ToInt32(rd["SucChua"]), trangThai, rd["GhiChu"].ToString());
        }
        dgvPhong.DataSource = dt;
        if (dgvPhong.Columns.Count > 0)
        {
            dgvPhong.Columns["MaPhong"]!.Visible = false;
            dgvPhong.Columns["STT"]!.FillWeight = 45; dgvPhong.Columns["Mã phòng"]!.FillWeight = 75;
            dgvPhong.Columns["Tên phòng"]!.FillWeight = 180; dgvPhong.Columns["Sức chứa"]!.FillWeight = 80;
            dgvPhong.Columns["Trạng thái"]!.FillWeight = 110; dgvPhong.Columns["Ghi chú"]!.FillWeight = 170;
        }
        lblTong.Text = $"Tổng số phòng: {stt}";
    }

    private void dgvPhong_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvPhong.CurrentRow == null) return;
        var row = dgvPhong.CurrentRow;
        maPhongDangChon = Convert.ToInt32(row.Cells["MaPhong"].Value);
        txtTenPhong.Text = row.Cells["Tên phòng"].Value?.ToString() ?? "";
        txtGhiChu.Text = row.Cells["Ghi chú"].Value?.ToString() ?? "";
        numSucChua.Value = Math.Clamp(Convert.ToDecimal(row.Cells["Sức chứa"].Value), numSucChua.Minimum, numSucChua.Maximum);
        cboTrangThai.SelectedItem = row.Cells["Trạng thái"].Value?.ToString() ?? "Hoạt động";
    }

    private bool HopLe()
    {
        if (string.IsNullOrWhiteSpace(txtTenPhong.Text))
        { MessageBox.Show("Vui lòng nhập tên phòng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtTenPhong.Focus(); return false; }
        return true;
    }

    private bool TrungTen(SqliteConnection conn, string ten)
    {
        using var cmd = new SqliteCommand("SELECT COUNT(*) FROM PhongHoc WHERE LOWER(TRIM(TenPhong))=LOWER(TRIM(@ten)) AND MaPhong<>@ma", conn);
        cmd.Parameters.AddWithValue("@ten", ten); cmd.Parameters.AddWithValue("@ma", maPhongDangChon);
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }

    private void btnThem_Click(object? sender, EventArgs e)
    {
        if (!HopLe()) return;
        using var conn = DatabaseHelper.GetConnection(); conn.Open();
        if (TrungTen(conn, txtTenPhong.Text.Trim())) { MessageBox.Show("Tên phòng đã tồn tại!"); return; }
        using var cmd = new SqliteCommand("INSERT INTO PhongHoc(TenPhong,SucChua,TrangThai,GhiChu) VALUES(@ten,@suc,@tt,@gc)", conn);
        GanThamSo(cmd); cmd.ExecuteNonQuery();
        LamMoi(); MessageBox.Show("Thêm phòng học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (maPhongDangChon == 0) { MessageBox.Show("Vui lòng chọn phòng cần sửa!"); return; }
        if (!HopLe()) return;
        using var conn = DatabaseHelper.GetConnection(); conn.Open();
        if (TrungTen(conn, txtTenPhong.Text.Trim())) { MessageBox.Show("Tên phòng đã tồn tại!"); return; }
        using var cmd = new SqliteCommand("UPDATE PhongHoc SET TenPhong=@ten,SucChua=@suc,TrangThai=@tt,GhiChu=@gc WHERE MaPhong=@ma", conn);
        GanThamSo(cmd); cmd.Parameters.AddWithValue("@ma", maPhongDangChon); cmd.ExecuteNonQuery();
        TaiDanhSachPhong(); MessageBox.Show("Cập nhật phòng học thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void GanThamSo(SqliteCommand cmd)
    {
        cmd.Parameters.AddWithValue("@ten", txtTenPhong.Text.Trim()); cmd.Parameters.AddWithValue("@suc", (int)numSucChua.Value);
        cmd.Parameters.AddWithValue("@tt", cboTrangThai.Text == "Hoạt động" ? "Hoat dong" : "Dang sua chua");
        cmd.Parameters.AddWithValue("@gc", txtGhiChu.Text.Trim());
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (maPhongDangChon == 0) { MessageBox.Show("Vui lòng chọn phòng cần xóa!"); return; }
        if (MessageBox.Show("Bạn có chắc muốn xóa phòng học này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        using var conn = DatabaseHelper.GetConnection(); conn.Open();
        using (var check = new SqliteCommand("SELECT COUNT(*) FROM LopHoc WHERE MaPhong=@ma", conn))
        {
            check.Parameters.AddWithValue("@ma", maPhongDangChon);
            if (Convert.ToInt64(check.ExecuteScalar()) > 0) { MessageBox.Show("Phòng đang được sử dụng cho lớp học, không thể xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        }
        using var cmd = new SqliteCommand("DELETE FROM PhongHoc WHERE MaPhong=@ma", conn); cmd.Parameters.AddWithValue("@ma", maPhongDangChon); cmd.ExecuteNonQuery();
        LamMoi(); MessageBox.Show("Đã xóa phòng học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void LamMoi()
    {
        maPhongDangChon = 0; txtTimKiem.Clear(); txtTenPhong.Clear(); txtGhiChu.Clear(); numSucChua.Value = 25;
        cboTrangThai.SelectedIndex = 0; TaiDanhSachPhong();
    }

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        if (dgvPhong.Rows.Count == 0) { MessageBox.Show("Không có dữ liệu phòng để xuất!"); return; }
        using var sfd = new SaveFileDialog { Filter = "Excel CSV (*.csv)|*.csv", FileName = "DanhMucPhongHoc.csv" };
        if (sfd.ShowDialog() != DialogResult.OK) return;
        var sb = new StringBuilder("STT,Mã phòng,Tên phòng,Sức chứa,Trạng thái,Ghi chú\r\n");
        foreach (DataGridViewRow row in dgvPhong.Rows)
            sb.AppendLine(string.Join(",", new[] { "STT", "Mã phòng", "Tên phòng", "Sức chứa", "Trạng thái", "Ghi chú" }.Select(c => Csv(row.Cells[c].Value))));
        File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
        MessageBox.Show("Đã xuất danh mục phòng học!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static string Csv(object? value) => "\"" + (value?.ToString() ?? "").Replace("\"", "\"\"") + "\"";
}
