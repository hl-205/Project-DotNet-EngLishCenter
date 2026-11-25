using System.Drawing.Drawing2D;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class FormDangNhap : Form
{
    public string TenDangNhap { get; private set; } = "";
    public string HoTen { get; private set; } = "";
    public string VaiTro { get; private set; } = "";

    private readonly Dictionary<string, string> _vaiTroMap = new()
    {
        { "Admin - Quản trị viên", "Admin" },
        { "LeTan - Lễ tân", "LeTan" },
        { "GiaoVien - Giáo viên", "GiaoVien" }
    };

    public FormDangNhap()
    {
        InitializeComponent();
        KhoiTaoGiaoDien();

        btnDangNhap.Click += btnDangNhap_Click;
        btnThoat.Click += btnThoat_Click;
        picLogo.Paint += picLogo_Paint;
    }

    private void KhoiTaoGiaoDien()
    {
        cboVaiTro.Items.Clear();
        foreach (var item in _vaiTroMap.Keys)
            cboVaiTro.Items.Add(item);
        cboVaiTro.SelectedIndex = 0;

        txtTenDangNhap.Text = "admin";
        txtMatKhau.Focus();
    }

    private void picLogo_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var g = e.Graphics;
        int w = picLogo.ClientSize.Width;
        int h = picLogo.ClientSize.Height;

        using (var brush = new SolidBrush(Color.FromArgb(0, 120, 215)))
        {
            // vòng tròn đầu
            g.FillEllipse(brush, w / 2 - 10, 8, 20, 20);
            // thân người
            g.FillEllipse(brush, w / 2 - 16, 28, 32, 22);
        }
    }

    private void btnDangNhap_Click(object? sender, EventArgs e)
    {
        string tenDN = txtTenDangNhap.Text.Trim();
        string matKhau = txtMatKhau.Text;

        if (string.IsNullOrWhiteSpace(tenDN) || string.IsNullOrWhiteSpace(matKhau))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTenDangNhap.Focus();
            return;
        }

        if (cboVaiTro.SelectedItem == null)
        {
            MessageBox.Show("Vui lòng chọn vai trò!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string vaiTroChon = _vaiTroMap[cboVaiTro.SelectedItem.ToString()!];

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT HoTen, VaiTro, IFNULL(TrangThai, 'Hoạt động') AS TrangThai
                FROM TaiKhoan
                WHERE TenDangNhap = @tenDN AND MatKhau = @matKhau AND VaiTro = @vaiTro
                LIMIT 1";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@tenDN", tenDN);
                cmd.Parameters.AddWithValue("@matKhau", matKhau);
                cmd.Parameters.AddWithValue("@vaiTro", vaiTroChon);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        //tai khoan bi admin khoa thi khong cho vao
                        if (reader["TrangThai"].ToString() == "Đã khóa")
                        {
                            MessageBox.Show("Tài khoản này đã bị khóa, vui lòng liên hệ quản trị viên!", "Đăng nhập thất bại",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        TenDangNhap = tenDN;
                        HoTen = reader["HoTen"].ToString() ?? "";
                        VaiTro = reader["VaiTro"].ToString() ?? "";

                        MessageBox.Show($"Xin chào {HoTen}!\nVai trò: {VaiTro}", "Đăng nhập thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                        return;
                    }
                }
            }
        }

        MessageBox.Show("Sai tên đăng nhập, mật khẩu hoặc vai trò!", "Đăng nhập thất bại",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
        txtMatKhau.Clear();
        txtMatKhau.Focus();
    }

    private void btnThoat_Click(object? sender, EventArgs e)
    {
        this.DialogResult = DialogResult.Cancel;
        this.Close();
    }
}
