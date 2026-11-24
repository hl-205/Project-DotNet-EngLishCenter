using System.Data;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class QuanLiHoSoGiaoVien : Form
{
    private int maGiaoVienDangChon;

    public QuanLiHoSoGiaoVien()
    {
        InitializeComponent();
        btnThem.Click += (_, _) => ThemGiaoVien();
        btnSua.Click += (_, _) => SuaGiaoVien();
        btnXoa.Click += (_, _) => XoaGiaoVien();
        btnLamMoi.Click += (_, _) => LamMoi();
        btnTim.Click += (_, _) => TaiDanhSach();
        dgvGiaoVien.CellClick += ChonGiaoVien;
        txtTimKiem.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            TaiDanhSach();
            e.SuppressKeyPress = true;
        };
        TaiDanhSach();
    }

    private void TaiDanhSach()
    {
        var bang = new DataTable();
        bang.Columns.Add("MaGV", typeof(int));
        bang.Columns.Add("STT");
        bang.Columns.Add("MaHienThi");
        bang.Columns.Add("HoTen");
        bang.Columns.Add("DienThoai");
        bang.Columns.Add("Email");
        bang.Columns.Add("ChuyenMon");
        bang.Columns.Add("TrinhDo");
        int stt = 0;

        using var conn = DatabaseHelper.GetConnection();
        conn.Open();
        string sql = "SELECT MaGV, HoTenGV, SoDienThoai, Email, ChuyenMon, TrinhDo FROM GiaoVien WHERE 1=1";
        if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
            sql += " AND (CAST(MaGV AS TEXT) LIKE @tuKhoa OR HoTenGV LIKE @tuKhoa OR IFNULL(Email,'') LIKE @tuKhoa)";
        sql += " ORDER BY MaGV";
        using var cmd = new SqliteCommand(sql, conn);
        if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
            cmd.Parameters.AddWithValue("@tuKhoa", "%" + txtTimKiem.Text.Trim() + "%");
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            int ma = Convert.ToInt32(reader["MaGV"]);
            bang.Rows.Add(ma, ++stt, $"GV{ma:000}", reader["HoTenGV"].ToString(),
                reader["SoDienThoai"].ToString(), reader["Email"].ToString(), reader["ChuyenMon"].ToString(), reader["TrinhDo"].ToString());
        }

        dgvGiaoVien.DataSource = bang;
        if (dgvGiaoVien.Columns.Count > 0)
        {
            dgvGiaoVien.Columns["MaGV"]!.Visible = false;
            dgvGiaoVien.Columns["STT"]!.HeaderText = "STT";
            dgvGiaoVien.Columns["MaHienThi"]!.HeaderText = "M\u00e3 GV";
            dgvGiaoVien.Columns["HoTen"]!.HeaderText = "H\u1ecd v\u00e0 t\u00ean";
            dgvGiaoVien.Columns["DienThoai"]!.HeaderText = "\u0110i\u1ec7n tho\u1ea1i";
            dgvGiaoVien.Columns["ChuyenMon"]!.HeaderText = "Chuy\u00ean m\u00f4n";
            dgvGiaoVien.Columns["TrinhDo"]!.HeaderText = "Tr\u00ecnh \u0111\u1ed9";
            dgvGiaoVien.Columns["STT"]!.FillWeight = 35;
            dgvGiaoVien.Columns["MaHienThi"]!.FillWeight = 70;
            dgvGiaoVien.Columns["HoTen"]!.FillWeight = 120;
            dgvGiaoVien.Columns["DienThoai"]!.FillWeight = 90;
            dgvGiaoVien.Columns["Email"]!.FillWeight = 170;
            dgvGiaoVien.Columns["ChuyenMon"]!.FillWeight = 120;
            dgvGiaoVien.Columns["TrinhDo"]!.FillWeight = 85;
        }
        lblTong.Text = "T\u1ed5ng s\u1ed1 gi\u00e1o vi\u00ean: " + stt;
    }

    private void ChonGiaoVien(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvGiaoVien.CurrentRow == null) return;
        var row = dgvGiaoVien.CurrentRow;
        maGiaoVienDangChon = Convert.ToInt32(row.Cells["MaGV"].Value);
        txtMaGV.Text = row.Cells["MaHienThi"].Value?.ToString();
        txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
        txtDienThoai.Text = row.Cells["DienThoai"].Value?.ToString();
        txtEmail.Text = row.Cells["Email"].Value?.ToString();
        cboChuyenMon.Text = row.Cells["ChuyenMon"].Value?.ToString();
        txtTrinhDo.Text = row.Cells["TrinhDo"].Value?.ToString();
    }

    private bool HopLe()
    {
        if (!string.IsNullOrWhiteSpace(txtHoTen.Text)) return true;
        MessageBox.Show("Vui l\u00f2ng nh\u1eadp h\u1ecd t\u00ean gi\u00e1o vi\u00ean.", "Th\u00f4ng b\u00e1o", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        txtHoTen.Focus();
        return false;
    }

    private void ThemGiaoVien()
    {
        if (!HopLe()) return;
        using var conn = DatabaseHelper.GetConnection();
        conn.Open();
        using var cmd = new SqliteCommand("INSERT INTO GiaoVien (HoTenGV, SoDienThoai, Email, ChuyenMon, TrinhDo) VALUES (@ten,@sdt,@email,@cm,@td)", conn);
        GanThamSo(cmd);
        cmd.ExecuteNonQuery();
        LamMoi();
        MessageBox.Show("\u0110\u00e3 th\u00eam gi\u00e1o vi\u00ean.", "Th\u00f4ng b\u00e1o", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void SuaGiaoVien()
    {
        if (maGiaoVienDangChon == 0) { MessageBox.Show("Vui l\u00f2ng ch\u1ecdn gi\u00e1o vi\u00ean trong danh s\u00e1ch."); return; }
        if (!HopLe()) return;
        using var conn = DatabaseHelper.GetConnection();
        conn.Open();
        using var cmd = new SqliteCommand("UPDATE GiaoVien SET HoTenGV=@ten, SoDienThoai=@sdt, Email=@email, ChuyenMon=@cm, TrinhDo=@td WHERE MaGV=@ma", conn);
        GanThamSo(cmd);
        cmd.Parameters.AddWithValue("@ma", maGiaoVienDangChon);
        cmd.ExecuteNonQuery();
        LamMoi();
        MessageBox.Show("\u0110\u00e3 c\u1eadp nh\u1eadt h\u1ed3 s\u01a1 gi\u00e1o vi\u00ean.", "Th\u00f4ng b\u00e1o", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void XoaGiaoVien()
    {
        if (maGiaoVienDangChon == 0) { MessageBox.Show("Vui l\u00f2ng ch\u1ecdn gi\u00e1o vi\u00ean trong danh s\u00e1ch."); return; }
        if (MessageBox.Show("B\u1ea1n c\u00f3 ch\u1eafc mu\u1ed1n x\u00f3a gi\u00e1o vi\u00ean n\u00e0y?", "X\u00e1c nh\u1eadn x\u00f3a", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        using var conn = DatabaseHelper.GetConnection();
        conn.Open();
        using (var check = new SqliteCommand("SELECT COUNT(*) FROM LopHoc WHERE MaGV=@ma", conn))
        {
            check.Parameters.AddWithValue("@ma", maGiaoVienDangChon);
            if ((long)check.ExecuteScalar()! > 0)
            {
                MessageBox.Show("Gi\u00e1o vi\u00ean \u0111ang \u0111\u01b0\u1ee3c ph\u00e2n c\u00f4ng l\u1edbp h\u1ecdc n\u00ean kh\u00f4ng th\u1ec3 x\u00f3a.", "C\u1ea3nh b\u00e1o", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        using var cmd = new SqliteCommand("DELETE FROM GiaoVien WHERE MaGV=@ma", conn);
        cmd.Parameters.AddWithValue("@ma", maGiaoVienDangChon);
        cmd.ExecuteNonQuery();
        LamMoi();
    }

    private void GanThamSo(SqliteCommand cmd)
    {
        cmd.Parameters.AddWithValue("@ten", txtHoTen.Text.Trim());
        cmd.Parameters.AddWithValue("@sdt", txtDienThoai.Text.Trim());
        cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
        cmd.Parameters.AddWithValue("@cm", cboChuyenMon.Text.Trim());
        cmd.Parameters.AddWithValue("@td", txtTrinhDo.Text.Trim());
    }

    private void LamMoi()
    {
        maGiaoVienDangChon = 0;
        txtTimKiem.Clear();
        txtMaGV.Clear();
        txtHoTen.Clear();
        txtDienThoai.Clear();
        txtEmail.Clear();
        cboChuyenMon.SelectedIndex = -1;
        cboChuyenMon.Text = "";
        txtTrinhDo.Clear();
        TaiDanhSach();
    }
}
