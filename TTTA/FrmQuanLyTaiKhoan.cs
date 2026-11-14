using System.Data;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class FrmQuanLyTaiKhoan : Form
{
    private readonly string _tenDangNhapHienTai;
    private int maTKDangChon;
    private string matKhauDangChon = "";

    private static readonly Dictionary<string, string> VaiTroHienThi = new()
    {
        { "Admin", "Admin" },
        { "GiaoVien", "Giáo viên" },
        { "LeTan", "Lễ tân" }
    };

    private static readonly Dictionary<string, string> VaiTroLuuDb = new()
    {
        { "Admin", "Admin" },
        { "Giáo viên", "GiaoVien" },
        { "Lễ tân", "LeTan" }
    };

    public FrmQuanLyTaiKhoan(string tenDangNhapHienTai)
    {
        _tenDangNhapHienTai = tenDangNhapHienTai;
        InitializeComponent();
        KhoiTaoMacDinh();
        TaiDanhSachTaiKhoan();

        btnThem.Click += btnThem_Click;
        btnSua.Click += btnSua_Click;
        btnXoa.Click += btnXoa_Click;
        btnLamMoi.Click += btnLamMoi_Click;
        btnTim.Click += (_, _) => TaiDanhSachTaiKhoan();
        btnDong.Click += (_, _) => Close();
        dgvTaiKhoan.CellClick += dgvTaiKhoan_CellClick;
        dgvTaiKhoan.CellFormatting += dgvTaiKhoan_CellFormatting;
        txtTimKiem.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                TaiDanhSachTaiKhoan();
                e.SuppressKeyPress = true;
            }
        };
    }

    private void KhoiTaoMacDinh()
    {
        cboVaiTro.Items.Clear();
        cboVaiTro.Items.Add("Admin");
        cboVaiTro.Items.Add("Giáo viên");
        cboVaiTro.Items.Add("Lễ tân");
        cboVaiTro.SelectedIndex = 0;
        radHoatDong.Checked = true;
    }

    private static string HienThiVaiTro(string vaiTroDb)
    {
        return VaiTroHienThi.TryGetValue(vaiTroDb, out var ten) ? ten : vaiTroDb;
    }

    private static string LuuVaiTro(string vaiTroHienThi)
    {
        return VaiTroLuuDb.TryGetValue(vaiTroHienThi, out var ma) ? ma : vaiTroHienThi;
    }

    private string LayTrangThaiDangChon()
    {
        return radDaKhoa.Checked ? "Đã khóa" : "Hoạt động";
    }

    private void TaiDanhSachTaiKhoan()
    {
        var dt = new DataTable();
        dt.Columns.Add("#", typeof(int));
        dt.Columns.Add("MaTK", typeof(int));
        dt.Columns.Add("Tên đăng nhập");
        dt.Columns.Add("Họ và tên");
        dt.Columns.Add("Vai trò");
        dt.Columns.Add("Trạng thái");
        dt.Columns.Add("Ngày tạo");
        dt.Columns.Add("MatKhau");

        int dem = 0;
        using var conn = DatabaseHelper.GetConnection();
        conn.Open();

        string sql = @"
            SELECT MaTK, TenDangNhap, MatKhau, HoTen, VaiTro,
                   IFNULL(TrangThai, 'Hoạt động') AS TrangThai,
                   IFNULL(NgayTao, '') AS NgayTao
            FROM TaiKhoan
            WHERE 1=1";

        if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
            sql += " AND (TenDangNhap LIKE @tuKhoa OR HoTen LIKE @tuKhoa)";

        sql += " ORDER BY MaTK";

        using var cmd = new SqliteCommand(sql, conn);
        if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
            cmd.Parameters.AddWithValue("@tuKhoa", "%" + txtTimKiem.Text.Trim() + "%");

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            dem++;
            string ngayTao = reader["NgayTao"].ToString() ?? "";
            if (DateTime.TryParse(ngayTao, out var ns))
                ngayTao = ns.ToString("dd/MM/yyyy");

            dt.Rows.Add(
                dem,
                Convert.ToInt32(reader["MaTK"]),
                reader["TenDangNhap"].ToString(),
                reader["HoTen"].ToString(),
                HienThiVaiTro(reader["VaiTro"].ToString() ?? ""),
                reader["TrangThai"].ToString(),
                ngayTao,
                reader["MatKhau"].ToString()
            );
        }

        dgvTaiKhoan.DataSource = dt;
        if (dgvTaiKhoan.Columns.Contains("MaTK"))
            dgvTaiKhoan.Columns["MaTK"]!.Visible = false;
        if (dgvTaiKhoan.Columns.Contains("MatKhau"))
            dgvTaiKhoan.Columns["MatKhau"]!.Visible = false;
        if (dgvTaiKhoan.Columns.Contains("#"))
            dgvTaiKhoan.Columns["#"]!.FillWeight = 30;

        lblTongTK.Text = $"Tổng số tài khoản: {dem}";
        CapNhatDongDangChon();
    }

    private void CapNhatDongDangChon()
    {
        if (dgvTaiKhoan.CurrentRow == null || maTKDangChon == 0)
        {
            lblTongTK.Text = lblTongTK.Text.Split('|')[0].Trim();
            return;
        }

        string ten = txtTenDangNhap.Text.Trim();
        int dong = dgvTaiKhoan.CurrentRow.Index + 1;
        lblTongTK.Text = $"Tổng số tài khoản: {dgvTaiKhoan.Rows.Count} | Đang chọn dòng: {dong}" +
                         (string.IsNullOrEmpty(ten) ? "" : $" ({ten})");
    }

    private void dgvTaiKhoan_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvTaiKhoan.CurrentRow == null) return;

        var row = dgvTaiKhoan.CurrentRow;
        maTKDangChon = Convert.ToInt32(row.Cells["MaTK"].Value);
        txtTenDangNhap.Text = row.Cells["Tên đăng nhập"].Value?.ToString() ?? "";
        txtHoTen.Text = row.Cells["Họ và tên"].Value?.ToString() ?? "";
        matKhauDangChon = row.Cells["MatKhau"].Value?.ToString() ?? "";
        txtMatKhau.Text = matKhauDangChon;

        string vaiTro = row.Cells["Vai trò"].Value?.ToString() ?? "Admin";
        int idx = cboVaiTro.Items.IndexOf(vaiTro);
        cboVaiTro.SelectedIndex = idx >= 0 ? idx : 0;

        string trangThai = row.Cells["Trạng thái"].Value?.ToString() ?? "Hoạt động";
        radDaKhoa.Checked = trangThai == "Đã khóa";
        radHoatDong.Checked = !radDaKhoa.Checked;

        // Không cho đổi tên đăng nhập khi đang sửa (tránh trùng)
        txtTenDangNhap.ReadOnly = true;
        CapNhatDongDangChon();
    }

    private void dgvTaiKhoan_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (dgvTaiKhoan.Columns[e.ColumnIndex].HeaderText != "Trạng thái" || e.Value == null)
            return;

        string tt = e.Value.ToString() ?? "";
        if (tt == "Đã khóa")
        {
            e.CellStyle.ForeColor = Color.FromArgb(200, 40, 40);
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }
        else
        {
            e.CellStyle.ForeColor = Color.FromArgb(40, 167, 69);
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        }
    }

    private bool KiemTraHopLe(bool dangThem)
    {
        if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
        {
            MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTenDangNhap.Focus();
            return false;
        }

        if (dangThem && string.IsNullOrWhiteSpace(txtMatKhau.Text))
        {
            MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMatKhau.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtHoTen.Text))
        {
            MessageBox.Show("Vui lòng nhập họ và tên!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtHoTen.Focus();
            return false;
        }

        if (cboVaiTro.SelectedItem == null)
        {
            MessageBox.Show("Vui lòng chọn vai trò!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private bool TenDangNhapDaTonTai(string tenDN, int? boQuaMaTK = null)
    {
        using var conn = DatabaseHelper.GetConnection();
        conn.Open();
        string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @ten";
        if (boQuaMaTK.HasValue)
            sql += " AND MaTK <> @ma";

        using var cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ten", tenDN);
        if (boQuaMaTK.HasValue)
            cmd.Parameters.AddWithValue("@ma", boQuaMaTK.Value);

        return (long)cmd.ExecuteScalar()! > 0;
    }

    private void btnThem_Click(object? sender, EventArgs e)
    {
        // Nếu đang chọn dòng (readonly), cho phép thêm mới sau khi làm sạch ô
        if (txtTenDangNhap.ReadOnly)
        {
            MessageBox.Show("Nhấn \"Làm mới\" trước khi thêm tài khoản mới.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!KiemTraHopLe(dangThem: true)) return;

        string tenDN = txtTenDangNhap.Text.Trim();
        if (TenDangNhapDaTonTai(tenDN))
        {
            MessageBox.Show("Tên đăng nhập đã tồn tại, vui lòng chọn tên khác!", "Cảnh báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTenDangNhap.Focus();
            return;
        }

        using var conn = DatabaseHelper.GetConnection();
        conn.Open();
        string sql = @"
            INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, VaiTro, TrangThai, NgayTao)
            VALUES (@ten, @mk, @hoTen, @vaiTro, @trangThai, @ngayTao)";

        using var cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ten", tenDN);
        cmd.Parameters.AddWithValue("@mk", txtMatKhau.Text);
        cmd.Parameters.AddWithValue("@hoTen", txtHoTen.Text.Trim());
        cmd.Parameters.AddWithValue("@vaiTro", LuuVaiTro(cboVaiTro.SelectedItem!.ToString()!));
        cmd.Parameters.AddWithValue("@trangThai", LayTrangThaiDangChon());
        cmd.Parameters.AddWithValue("@ngayTao", DateTime.Now.ToString("yyyy-MM-dd"));
        cmd.ExecuteNonQuery();

        LamMoiOThongTin();
        TaiDanhSachTaiKhoan();
        MessageBox.Show("Đã thêm tài khoản mới thành công!", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (maTKDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn một tài khoản dưới bảng trước khi sửa!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!KiemTraHopLe(dangThem: false)) return;

        string matKhauMoi = string.IsNullOrWhiteSpace(txtMatKhau.Text)
            ? matKhauDangChon
            : txtMatKhau.Text;

        using var conn = DatabaseHelper.GetConnection();
        conn.Open();
        string sql = @"
            UPDATE TaiKhoan
            SET MatKhau = @mk, HoTen = @hoTen, VaiTro = @vaiTro, TrangThai = @trangThai
            WHERE MaTK = @ma";

        using var cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@mk", matKhauMoi);
        cmd.Parameters.AddWithValue("@hoTen", txtHoTen.Text.Trim());
        cmd.Parameters.AddWithValue("@vaiTro", LuuVaiTro(cboVaiTro.SelectedItem!.ToString()!));
        cmd.Parameters.AddWithValue("@trangThai", LayTrangThaiDangChon());
        cmd.Parameters.AddWithValue("@ma", maTKDangChon);
        cmd.ExecuteNonQuery();

        matKhauDangChon = matKhauMoi;
        TaiDanhSachTaiKhoan();
        MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (maTKDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn tài khoản cần xóa dưới bảng!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string tenDN = txtTenDangNhap.Text.Trim();
        if (string.Equals(tenDN, _tenDangNhapHienTai, StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Không thể xóa tài khoản đang đăng nhập!", "Cảnh báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.Equals(tenDN, "admin", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Không thể xóa tài khoản quản trị mặc định!", "Cảnh báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var hoi = MessageBox.Show($"Bạn có chắc muốn xóa tài khoản \"{tenDN}\"?",
            "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (hoi != DialogResult.Yes) return;

        using var conn = DatabaseHelper.GetConnection();
        conn.Open();
        using var cmd = new SqliteCommand("DELETE FROM TaiKhoan WHERE MaTK = @ma", conn);
        cmd.Parameters.AddWithValue("@ma", maTKDangChon);
        cmd.ExecuteNonQuery();

        LamMoiOThongTin();
        TaiDanhSachTaiKhoan();
        MessageBox.Show("Đã xóa tài khoản thành công!", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void LamMoiOThongTin()
    {
        maTKDangChon = 0;
        matKhauDangChon = "";
        txtTenDangNhap.Clear();
        txtMatKhau.Clear();
        txtHoTen.Clear();
        txtTimKiem.Clear();
        txtTenDangNhap.ReadOnly = false;
        cboVaiTro.SelectedIndex = 0;
        radHoatDong.Checked = true;
        txtTenDangNhap.Focus();
    }

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        LamMoiOThongTin();
        TaiDanhSachTaiKhoan();
    }
}
