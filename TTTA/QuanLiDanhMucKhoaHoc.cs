using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class QuanLiDanhMucKhoaHoc : Form
{
    private int maKhoaHocDangChon;
    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

    public QuanLiDanhMucKhoaHoc()
    {
        InitializeComponent();
        TaiDanhSachKhoaHoc();

        btnThem.Click += btnThem_Click;
        btnSua.Click += btnSua_Click;
        btnXoa.Click += btnXoa_Click;
        btnLamMoi.Click += btnLamMoi_Click;
        btnTim.Click += (_, _) => TaiDanhSachKhoaHoc();
        btnXuatExcel.Click += btnXuatExcel_Click;
        btnDong.Click += (_, _) => Close();
        dgvKhoaHoc.CellClick += dgvKhoaHoc_CellClick;
        txtTimKiem.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            TaiDanhSachKhoaHoc();
            e.SuppressKeyPress = true;
        };
    }

    private void TaiDanhSachKhoaHoc()
    {
        var dt = new DataTable();
        dt.Columns.Add("MaKhoaHoc", typeof(int));
        dt.Columns.Add("Mã khóa");
        dt.Columns.Add("Tên khóa học");
        dt.Columns.Add("Mục tiêu đầu ra");
        dt.Columns.Add("Số buổi", typeof(int));
        dt.Columns.Add("Học phí gốc");
        dt.Columns.Add("Mô tả");
        dt.Columns.Add("Số lớp", typeof(int));

        int tong = 0;
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT kh.MaKhoaHoc, kh.TenKhoaHoc, kh.MucTieuDauRa, kh.SoBuoiHoc,
                       kh.HocPhiGoc, kh.MoTa,
                       (SELECT COUNT(*) FROM LopHoc lh WHERE lh.MaKhoaHoc = kh.MaKhoaHoc) AS SoLop
                FROM KhoaHoc kh
                WHERE 1 = 1";

            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                sql += @" AND (kh.TenKhoaHoc LIKE @tuKhoa
                            OR IFNULL(kh.MucTieuDauRa, '') LIKE @tuKhoa
                            OR IFNULL(kh.MoTa, '') LIKE @tuKhoa)";
            }

            sql += " ORDER BY kh.MaKhoaHoc";

            using var cmd = new SqliteCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                cmd.Parameters.AddWithValue("@tuKhoa", "%" + txtTimKiem.Text.Trim() + "%");

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                tong++;
                double hocPhi = Convert.ToDouble(reader["HocPhiGoc"]);
                dt.Rows.Add(
                    Convert.ToInt32(reader["MaKhoaHoc"]),
                    "KH-" + reader["MaKhoaHoc"],
                    reader["TenKhoaHoc"].ToString(),
                    reader["MucTieuDauRa"].ToString(),
                    Convert.ToInt32(reader["SoBuoiHoc"]),
                    hocPhi.ToString("N0", Vi) + " đ",
                    reader["MoTa"].ToString(),
                    Convert.ToInt32(reader["SoLop"]));
            }
        }

        dgvKhoaHoc.DataSource = dt;
        if (dgvKhoaHoc.Columns.Count > 0)
        {
            dgvKhoaHoc.Columns["MaKhoaHoc"]!.Visible = false;
            dgvKhoaHoc.Columns["Mã khóa"]!.FillWeight = 70;
            dgvKhoaHoc.Columns["Tên khóa học"]!.FillWeight = 160;
            dgvKhoaHoc.Columns["Mục tiêu đầu ra"]!.FillWeight = 120;
            dgvKhoaHoc.Columns["Số buổi"]!.FillWeight = 60;
            dgvKhoaHoc.Columns["Học phí gốc"]!.FillWeight = 110;
            dgvKhoaHoc.Columns["Mô tả"]!.FillWeight = 180;
            dgvKhoaHoc.Columns["Số lớp"]!.FillWeight = 55;
            dgvKhoaHoc.Columns["Mô tả"]!.Visible = false;
            dgvKhoaHoc.Columns["Số lớp"]!.Visible = false;
            dgvKhoaHoc.Columns["Mục tiêu đầu ra"]!.HeaderText = "Mục tiêu";
            dgvKhoaHoc.Columns["Số buổi"]!.DefaultCellStyle.Format = "0' buổi'";
        }

        lblTongKhoa.Text = $"Tổng số: {tong} khóa học";
    }

    private void dgvKhoaHoc_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvKhoaHoc.CurrentRow == null) return;

        DataGridViewRow row = dgvKhoaHoc.CurrentRow;
        if (row.Cells["MaKhoaHoc"].Value == null) return;

        maKhoaHocDangChon = Convert.ToInt32(row.Cells["MaKhoaHoc"].Value);
        txtTenKhoaHoc.Text = row.Cells["Tên khóa học"].Value?.ToString() ?? "";
        txtMucTieu.Text = row.Cells["Mục tiêu đầu ra"].Value?.ToString() ?? "";
        txtMoTa.Text = row.Cells["Mô tả"].Value?.ToString() ?? "";

        int soBuoi = Convert.ToInt32(row.Cells["Số buổi"].Value);
        numSoBuoi.Value = Math.Clamp(soBuoi, (int)numSoBuoi.Minimum, (int)numSoBuoi.Maximum);

        string hocPhiText = (row.Cells["Học phí gốc"].Value?.ToString() ?? "")
            .Replace("đ", "", StringComparison.OrdinalIgnoreCase)
            .Trim();
        if (decimal.TryParse(hocPhiText, NumberStyles.Number, Vi, out decimal hocPhi))
            numHocPhi.Value = Math.Clamp(hocPhi, numHocPhi.Minimum, numHocPhi.Maximum);
    }

    private bool HopLe()
    {
        if (string.IsNullOrWhiteSpace(txtTenKhoaHoc.Text))
        {
            MessageBox.Show("Vui lòng nhập tên khóa học!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTenKhoaHoc.Focus();
            return false;
        }

        if (numHocPhi.Value <= 0)
        {
            MessageBox.Show("Học phí gốc phải lớn hơn 0!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            numHocPhi.Focus();
            return false;
        }

        return true;
    }

    private bool TrungTen(SqliteConnection conn, string ten, int maBoQua)
    {
        using var cmd = new SqliteCommand(
            "SELECT COUNT(*) FROM KhoaHoc WHERE LOWER(TRIM(TenKhoaHoc)) = LOWER(TRIM(@ten)) AND MaKhoaHoc <> @ma",
            conn);
        cmd.Parameters.AddWithValue("@ten", ten);
        cmd.Parameters.AddWithValue("@ma", maBoQua);
        return (long)cmd.ExecuteScalar()! > 0;
    }

    private void btnThem_Click(object? sender, EventArgs e)
    {
        if (!HopLe()) return;

        string ten = txtTenKhoaHoc.Text.Trim();
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            if (TrungTen(conn, ten, 0))
            {
                MessageBox.Show("Tên khóa học đã tồn tại!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var cmd = new SqliteCommand(@"
                INSERT INTO KhoaHoc (TenKhoaHoc, MucTieuDauRa, SoBuoiHoc, HocPhiGoc, MoTa)
                VALUES (@ten, @mucTieu, @soBuoi, @hocPhi, @moTa)", conn);
            cmd.Parameters.AddWithValue("@ten", ten);
            cmd.Parameters.AddWithValue("@mucTieu", txtMucTieu.Text.Trim());
            cmd.Parameters.AddWithValue("@soBuoi", (int)numSoBuoi.Value);
            cmd.Parameters.AddWithValue("@hocPhi", (double)numHocPhi.Value);
            cmd.Parameters.AddWithValue("@moTa", txtMoTa.Text.Trim());
            cmd.ExecuteNonQuery();
        }

        XoaONhap();
        TaiDanhSachKhoaHoc();
        MessageBox.Show("Thêm khóa học mới thành công!", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (maKhoaHocDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn một khóa học dưới bảng để cập nhật!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!HopLe()) return;

        string ten = txtTenKhoaHoc.Text.Trim();
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            if (TrungTen(conn, ten, maKhoaHocDangChon))
            {
                MessageBox.Show("Tên khóa học đã tồn tại!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var cmd = new SqliteCommand(@"
                UPDATE KhoaHoc
                SET TenKhoaHoc = @ten, MucTieuDauRa = @mucTieu, SoBuoiHoc = @soBuoi,
                    HocPhiGoc = @hocPhi, MoTa = @moTa
                WHERE MaKhoaHoc = @ma", conn);
            cmd.Parameters.AddWithValue("@ten", ten);
            cmd.Parameters.AddWithValue("@mucTieu", txtMucTieu.Text.Trim());
            cmd.Parameters.AddWithValue("@soBuoi", (int)numSoBuoi.Value);
            cmd.Parameters.AddWithValue("@hocPhi", (double)numHocPhi.Value);
            cmd.Parameters.AddWithValue("@moTa", txtMoTa.Text.Trim());
            cmd.Parameters.AddWithValue("@ma", maKhoaHocDangChon);
            cmd.ExecuteNonQuery();
        }

        TaiDanhSachKhoaHoc();
        MessageBox.Show("Đã cập nhật khóa học thành công!", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (maKhoaHocDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn khóa học cần xóa dưới bảng!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Bạn có chắc muốn xóa khóa học này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            using (var cmdCheck = new SqliteCommand(
                       "SELECT COUNT(*) FROM LopHoc WHERE MaKhoaHoc = @ma", conn))
            {
                cmdCheck.Parameters.AddWithValue("@ma", maKhoaHocDangChon);
                long soLop = (long)cmdCheck.ExecuteScalar()!;
                if (soLop > 0)
                {
                    MessageBox.Show("Khóa học này đã được dùng để mở lớp, không thể xóa!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            using var cmdDel = new SqliteCommand("DELETE FROM KhoaHoc WHERE MaKhoaHoc = @ma", conn);
            cmdDel.Parameters.AddWithValue("@ma", maKhoaHocDangChon);
            cmdDel.ExecuteNonQuery();
        }

        XoaONhap();
        TaiDanhSachKhoaHoc();
        MessageBox.Show("Đã xóa khóa học thành công!", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        txtTimKiem.Clear();
        XoaONhap();
        TaiDanhSachKhoaHoc();
    }

    private void XoaONhap()
    {
        maKhoaHocDangChon = 0;
        txtTenKhoaHoc.Clear();
        txtMucTieu.Clear();
        txtMoTa.Clear();
        numSoBuoi.Value = 24;
        numHocPhi.Value = 4500000;
    }

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        if (dgvKhoaHoc.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu khóa học để xuất!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog();
        sfd.Filter = "Excel CSV (*.csv)|*.csv";
        sfd.FileName = "DanhMucKhoaHoc.csv";
        if (sfd.ShowDialog() != DialogResult.OK) return;

        var sb = new StringBuilder();
        sb.AppendLine("Mã khóa,Tên khóa học,Mục tiêu đầu ra,Số buổi,Học phí gốc,Mô tả,Số lớp");
        foreach (DataGridViewRow row in dgvKhoaHoc.Rows)
        {
            if (row.IsNewRow) continue;
            sb.AppendLine(string.Join(",",
                Csv(row.Cells["Mã khóa"].Value),
                Csv(row.Cells["Tên khóa học"].Value),
                Csv(row.Cells["Mục tiêu đầu ra"].Value),
                Csv(row.Cells["Số buổi"].Value),
                Csv(row.Cells["Học phí gốc"].Value),
                Csv(row.Cells["Mô tả"].Value),
                Csv(row.Cells["Số lớp"].Value)));
        }

        File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
        MessageBox.Show("Đã xuất danh mục khóa học ra file Excel thành công!", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static string Csv(object? value)
    {
        string text = value?.ToString() ?? "";
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }
}
