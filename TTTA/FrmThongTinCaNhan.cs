using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class FrmThongTinCaNhan : Form
{
    private readonly string _tenDangNhap;
    private string _matKhauHienTai = "";

    public string HoTenMoi { get; private set; } = "";
    public string EmailMoi { get; private set; } = "";
    public bool DaCapNhat { get; private set; }

    public FrmThongTinCaNhan(string tenDangNhap)
    {
        _tenDangNhap = tenDangNhap;
        InitializeComponent();
        NapThongTin();

        btnLuu.Click += BtnLuu_Click;
        btnDong.Click += (_, _) => Close();
    }

    private void NapThongTin()
    {
        using var conn = DatabaseHelper.GetConnection();
        conn.Open();

        using var cmd = new SqliteCommand(
            "SELECT TenDangNhap, HoTen, VaiTro, IFNULL(Email, '') AS Email, MatKhau FROM TaiKhoan WHERE TenDangNhap = @ten LIMIT 1",
            conn);
        cmd.Parameters.AddWithValue("@ten", _tenDangNhap);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
        {
            MessageBox.Show("Không tìm thấy tài khoản!", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            DialogResult = DialogResult.Cancel;
            Close();
            return;
        }

        txtTenDangNhap.Text = reader["TenDangNhap"].ToString() ?? "";
        txtHoTen.Text = reader["HoTen"].ToString() ?? "";
        txtEmail.Text = reader["Email"].ToString() ?? "";
        _matKhauHienTai = reader["MatKhau"].ToString() ?? "";
        HoTenMoi = txtHoTen.Text;
        EmailMoi = txtEmail.Text;

        string vaiTro = reader["VaiTro"].ToString() ?? "";
        txtVaiTro.Text = vaiTro switch
        {
            "Admin" => "Quản trị viên (Administrator)",
            "LeTan" => "Lễ tân (Receptionist)",
            "GiaoVien" => "Giáo viên (Teacher)",
            _ => vaiTro
        };

        lblTrangThai.Text = "Sẵn sàng nhập dữ liệu";
        txtHoTen.Focus();
        txtHoTen.Select(txtHoTen.TextLength, 0);
    }

    private void BtnLuu_Click(object? sender, EventArgs e)
    {
        string hoTen = txtHoTen.Text.Trim();
        string email = txtEmail.Text.Trim();
        string mkCu = txtMatKhauCu.Text;
        string mkMoi = txtMatKhauMoi.Text;
        string mkLai = txtNhapLaiMK.Text;

        if (string.IsNullOrWhiteSpace(hoTen))
        {
            MessageBox.Show("Họ và tên không được để trống!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtHoTen.Focus();
            return;
        }

        if (!string.IsNullOrEmpty(email) && !email.Contains('@'))
        {
            MessageBox.Show("Email không hợp lệ!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtEmail.Focus();
            return;
        }

        bool doiMatKhau = !string.IsNullOrEmpty(mkCu)
                          || !string.IsNullOrEmpty(mkMoi)
                          || !string.IsNullOrEmpty(mkLai);

        if (doiMatKhau)
        {
            if (string.IsNullOrEmpty(mkCu) || string.IsNullOrEmpty(mkMoi) || string.IsNullOrEmpty(mkLai))
            {
                MessageBox.Show("Vui lòng nhập đủ mật khẩu cũ, mật khẩu mới và nhập lại!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (mkCu != _matKhauHienTai)
            {
                MessageBox.Show("Mật khẩu cũ không đúng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatKhauCu.Clear();
                txtMatKhauCu.Focus();
                return;
            }

            if (mkMoi.Length < 3)
            {
                MessageBox.Show("Mật khẩu mới phải có ít nhất 3 ký tự!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhauMoi.Focus();
                return;
            }

            if (mkMoi != mkLai)
            {
                MessageBox.Show("Mật khẩu mới và nhập lại không khớp!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNhapLaiMK.Clear();
                txtNhapLaiMK.Focus();
                return;
            }
        }

        try
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = doiMatKhau
                ? @"UPDATE TaiKhoan SET HoTen = @hoTen, Email = @email, MatKhau = @matKhau
                    WHERE TenDangNhap = @ten"
                : @"UPDATE TaiKhoan SET HoTen = @hoTen, Email = @email
                    WHERE TenDangNhap = @ten";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@hoTen", hoTen);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@ten", _tenDangNhap);
            if (doiMatKhau)
                cmd.Parameters.AddWithValue("@matKhau", mkMoi);

            cmd.ExecuteNonQuery();

            HoTenMoi = hoTen;
            EmailMoi = email;
            DaCapNhat = true;
            if (doiMatKhau)
                _matKhauHienTai = mkMoi;

            txtMatKhauCu.Clear();
            txtMatKhauMoi.Clear();
            txtNhapLaiMK.Clear();
            lblTrangThai.Text = "Đã lưu thay đổi thành công";

            MessageBox.Show("Cập nhật thông tin cá nhân thành công!", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblTrangThai.Text = "Lưu thất bại";
        }
    }
}
