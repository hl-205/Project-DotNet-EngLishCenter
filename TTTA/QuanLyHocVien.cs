using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class QuanLyHocVien : Form
{
    private int maHVDangChon = 0;
    
    public QuanLyHocVien()
    {
        InitializeComponent();
        KhoiTaoMacDinh();
        TaiDanhSachHocVien();
        
        btnTim.Click += btnTim_Click;
        dgvHocVien.CellClick += dgvHocVien_CellClick;
        
        btnThem.Click += btnThem_Click;
        btnSua.Click += btnSua_Click;
        
        btnXoa.Click += btnXoa_Click;
        btnLamMoi.Click += btnLamMoi_Click;
        btnDong.Click += btnDong_Click;
    }
    
    //gia tri ban dau cua gioi tinh
    private void KhoiTaoMacDinh()
    {
        cboGioiTinh.Items.Clear();
        cboGioiTinh.Items.Add("Nam");
        cboGioiTinh.Items.Add("Nu");
        cboGioiTinh.SelectedIndex = 0;
    }

    //load danh sach hoc vien tu bang HocVien
    private void TaiDanhSachHocVien()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Mã HV");
        dt.Columns.Add("Họ tên học viên");
        dt.Columns.Add("Ngày sinh");
        dt.Columns.Add("Giới tính");
        dt.Columns.Add("Số điện thoại");
        dt.Columns.Add("Email");
        dt.Columns.Add("Địa chỉ");
        dt.Columns.Add("Phân loại");

        int dem = 0;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = "SELECT * FROM HocVien WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                sql += " AND (HoTenHV LIKE @tuKhoa OR SoDienThoai LIKE @tuKhoa)";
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
                        dem++;
                        int laHVCu = Convert.ToInt32(reader["LaHocVienCu"]);

                        dt.Rows.Add(
                            "HV-" + reader["MaHV"].ToString(),
                            reader["HoTenHV"].ToString(),
                            reader["NgaySinh"].ToString(),
                            reader["GioiTinh"].ToString(),
                            reader["SoDienThoai"].ToString(),
                            reader["Email"].ToString(),
                            reader["DiaChi"].ToString(),
                            laHVCu == 1 ? "Học viên cũ" : "Học viên mới"
                        );
                    }
                }
            }
        }

        dgvHocVien.DataSource = dt;
        lblTongHV.Text = $"Tổng số: {dem} học viên";
    }

    //thao tac btn tim kiem theo ten hoac sdt
    private void btnTim_Click(object sender, EventArgs e)
    {
        TaiDanhSachHocVien();
    }

    //click vao dong tren bang thi do du lieu nguoc len cac o textbox
    private void dgvHocVien_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvHocVien.CurrentRow == null) return;

        DataGridViewRow row = dgvHocVien.CurrentRow;
        string maText = row.Cells["Mã HV"].Value?.ToString() ?? "";
        if (string.IsNullOrEmpty(maText)) return;

        maHVDangChon = Convert.ToInt32(maText.Replace("HV-", ""));
        txtHoTen.Text = row.Cells["Họ tên học viên"].Value?.ToString() ?? "";
        txtSDT.Text = row.Cells["Số điện thoại"].Value?.ToString() ?? "";
        txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
        txtDiaChi.Text = row.Cells["Địa chỉ"].Value?.ToString() ?? "";

        string gt = row.Cells["Giới tính"].Value?.ToString() ?? "Nam";
        cboGioiTinh.Text = gt;

        string ngaySinhStr = row.Cells["Ngày sinh"].Value?.ToString() ?? "";
        if (DateTime.TryParse(ngaySinhStr, out DateTime ns))
        {
            dtpNgaySinh.Value = ns;
        }

        string phanLoai = row.Cells["Phân loại"].Value?.ToString() ?? "";
        chkHocVienCu.Checked = (phanLoai == "Học viên cũ");
    }
    
    //them hoc vien moi
    private void btnThem_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtHoTen.Text) || string.IsNullOrWhiteSpace(txtSDT.Text))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ Họ tên và Số điện thoại học viên!", "Thông báo");
            return;
        }

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                INSERT INTO HocVien (HoTenHV, NgaySinh, GioiTinh, SoDienThoai, Email, DiaChi, LaHocVienCu)
                VALUES (@ten, @ngaySinh, @gioiTinh, @sdt, @email, @diaChi, @hvCu)";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ten", txtHoTen.Text.Trim());
                cmd.Parameters.AddWithValue("@ngaySinh", dtpNgaySinh.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@gioiTinh", cboGioiTinh.Text);
                cmd.Parameters.AddWithValue("@sdt", txtSDT.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@diaChi", txtDiaChi.Text.Trim());
                cmd.Parameters.AddWithValue("@hvCu", chkHocVienCu.Checked ? 1 : 0);

                cmd.ExecuteNonQuery();
            }
        }

        TaiDanhSachHocVien();
        MessageBox.Show("Đã thêm học viên mới thành công!", "Thông báo");
    }

    //cap nhat thong tin hoc vien
    private void btnSua_Click(object sender, EventArgs e)
    {
        if (maHVDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn một học viên dưới bảng trước khi cập nhật!", "Thông báo");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtHoTen.Text) || string.IsNullOrWhiteSpace(txtSDT.Text))
        {
            MessageBox.Show("Họ tên và Số điện thoại không được để trống!", "Thông báo");
            return;
        }

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                UPDATE HocVien
                SET HoTenHV = @ten, NgaySinh = @ngaySinh, GioiTinh = @gioiTinh,
                    SoDienThoai = @sdt, Email = @email, DiaChi = @diaChi, LaHocVienCu = @hvCu
                WHERE MaHV = @maHV";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ten", txtHoTen.Text.Trim());
                cmd.Parameters.AddWithValue("@ngaySinh", dtpNgaySinh.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@gioiTinh", cboGioiTinh.Text);
                cmd.Parameters.AddWithValue("@sdt", txtSDT.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@diaChi", txtDiaChi.Text.Trim());
                cmd.Parameters.AddWithValue("@hvCu", chkHocVienCu.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("@maHV", maHVDangChon);

                cmd.ExecuteNonQuery();
            }
        }

        TaiDanhSachHocVien();
        MessageBox.Show("Cập nhật thông tin học viên thành công!", "Thông báo");
    }
    
    //xoa hoc vien dang chon (neu da dang ky lop thi khong dc xoa)
    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (maHVDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn học viên cần xóa dưới bảng!", "Thông báo");
            return;
        }

        DialogResult hoi = MessageBox.Show("Bạn có chắc chắn muốn xóa hồ sơ học viên này?", "Xác nhận xóa",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (hoi != DialogResult.Yes) return;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            //kiem tra hoc vien da co trong bang DangKyHoc chua
            string sqlCheck = "SELECT COUNT(*) FROM DangKyHoc WHERE MaHV = @maHV";
            using (var cmdCheck = new SqliteCommand(sqlCheck, conn))
            {
                cmdCheck.Parameters.AddWithValue("@maHV", maHVDangChon);
                long daDangKy = (long)cmdCheck.ExecuteScalar();
                if (daDangKy > 0)
                {
                    MessageBox.Show("Học viên này đã đăng ký lớp học, không thể xóa hồ sơ!", "Cảnh báo");
                    return;
                }
            }

            string sqlDel = "DELETE FROM HocVien WHERE MaHV = @maHV";
            using (var cmdDel = new SqliteCommand(sqlDel, conn))
            {
                cmdDel.Parameters.AddWithValue("@maHV", maHVDangChon);
                cmdDel.ExecuteNonQuery();
            }
        }

        LamMoiOThongTin();
        TaiDanhSachHocVien();
        MessageBox.Show("Đã xóa hồ sơ học viên thành công!", "Thông báo");
    }

    //refresh o de nhap hoc vien moi
    private void LamMoiOThongTin()
    {
        maHVDangChon = 0;
        txtHoTen.Clear();
        txtSDT.Clear();
        txtEmail.Clear();
        txtDiaChi.Clear();
        txtTimKiem.Clear();
        cboGioiTinh.SelectedIndex = 0;
        dtpNgaySinh.Value = DateTime.Now;
        chkHocVienCu.Checked = false;
    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        LamMoiOThongTin();
        TaiDanhSachHocVien();
    }

    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}