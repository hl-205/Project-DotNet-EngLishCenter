using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class QuanLyLopHoc : Form
{
    private int maLopDangChon = 0;
    
    public QuanLyLopHoc()
    {
        InitializeComponent();
        NapDanhMucComboBox();
        TaiDanhSachLopHoc();
        
        dgvLopHoc.CellClick += dgvLopHoc_CellClick;
        
        btnThem.Click += btnThem_Click;
        
        btnSua.Click += btnSua_Click;
        btnXoa.Click += btnXoa_Click;
        
        btnLamMoi.Click += btnLamMoi_Click;
        btnTim.Click += btnTim_Click;
        btnXuatExcel.Click += btnXuatExcel_Click;
        btnDong.Click += btnDong_Click;
    }
    
    //lay du lieu khoa hoc, phong hoc, giao vien va ca hoc 
    private void NapDanhMucComboBox()
    {
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            //them ds khoa hoc
            DataTable dtKhoa = new DataTable();
            dtKhoa.Columns.Add("MaKhoaHoc", typeof(int));
            dtKhoa.Columns.Add("TenKhoaHoc", typeof(string));
            using (var cmd = new SqliteCommand("SELECT MaKhoaHoc, TenKhoaHoc FROM KhoaHoc", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dtKhoa.Rows.Add(Convert.ToInt32(r["MaKhoaHoc"]), r["TenKhoaHoc"].ToString());
                }
            }
            cboKhoaHoc.DataSource = dtKhoa;
            cboKhoaHoc.DisplayMember = "TenKhoaHoc";
            cboKhoaHoc.ValueMember = "MaKhoaHoc";

            //them ds phong hoc
            DataTable dtPhong = new DataTable();
            dtPhong.Columns.Add("MaPhong", typeof(int));
            dtPhong.Columns.Add("TenPhong", typeof(string));
            using (var cmd = new SqliteCommand("SELECT MaPhong, TenPhong FROM PhongHoc", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dtPhong.Rows.Add(Convert.ToInt32(r["MaPhong"]), r["TenPhong"].ToString());
                }
            }
            cboPhongHoc.DataSource = dtPhong;
            cboPhongHoc.DisplayMember = "TenPhong";
            cboPhongHoc.ValueMember = "MaPhong";

            //them ds giang vien
            DataTable dtGV = new DataTable();
            dtGV.Columns.Add("MaGV", typeof(int));
            dtGV.Columns.Add("HoTenGV", typeof(string));
            using (var cmd = new SqliteCommand("SELECT MaGV, HoTenGV FROM GiaoVien", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dtGV.Rows.Add(Convert.ToInt32(r["MaGV"]), r["HoTenGV"].ToString());
                }
            }
            cboGiaoVien.DataSource = dtGV;
            cboGiaoVien.DisplayMember = "HoTenGV";
            cboGiaoVien.ValueMember = "MaGV";
        }

        //them thu, ca hoc va trang thai
        cboThuHoc.Items.Clear();
        cboThuHoc.Items.Add("T2-T4-T6");
        cboThuHoc.Items.Add("T3-T5-T7");
        cboThuHoc.Items.Add("T7-CN");
        cboThuHoc.SelectedIndex = 0;

        cboCaHoc.Items.Clear();
        cboCaHoc.Items.Add("Ca 1 (18:00-19:30)");
        cboCaHoc.Items.Add("Ca 2 (19:30-21:00)");
        cboCaHoc.Items.Add("Ca sang (08:30-10:00)");
        cboCaHoc.SelectedIndex = 0;

        cboTrangThai.Items.Clear();
        cboTrangThai.Items.Add("Dang mo");
        cboTrangThai.Items.Add("Dang hoc");
        cboTrangThai.Items.Add("Da ket thuc");
        cboTrangThai.SelectedIndex = 0;
    }
    
    //lay ds lop hoc ket noi voi khoa hoc, phong hoc va giao vien
    private void TaiDanhSachLopHoc()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Mã lớp");
        dt.Columns.Add("Tên lớp");
        dt.Columns.Add("Khóa học");
        dt.Columns.Add("Phòng");
        dt.Columns.Add("Giảng viên");
        dt.Columns.Add("Thứ học");
        dt.Columns.Add("Ca học");
        dt.Columns.Add("Khai giảng");
        dt.Columns.Add("Sĩ số");
        dt.Columns.Add("Trạng thái");

        int dem = 0;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT lh.MaLop, lh.TenLop, kh.TenKhoaHoc, ph.TenPhong, gv.HoTenGV,
                       lh.ThuHoc, lh.CaHoc, lh.NgayKhaiGiang, lh.SiSoToiDa, lh.TrangThai
                FROM LopHoc lh
                JOIN KhoaHoc kh ON lh.MaKhoaHoc = kh.MaKhoaHoc
                JOIN PhongHoc ph ON lh.MaPhong = ph.MaPhong
                JOIN GiaoVien gv ON lh.MaGV = gv.MaGV
                WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                sql += " AND (lh.TenLop LIKE @tuKhoa OR kh.TenKhoaHoc LIKE @tuKhoa OR gv.HoTenGV LIKE @tuKhoa)";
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
                        dt.Rows.Add(
                            "LH-" + reader["MaLop"].ToString(),
                            reader["TenLop"].ToString(),
                            reader["TenKhoaHoc"].ToString(),
                            reader["TenPhong"].ToString(),
                            reader["HoTenGV"].ToString(),
                            reader["ThuHoc"].ToString(),
                            reader["CaHoc"].ToString(),
                            reader["NgayKhaiGiang"].ToString(),
                            reader["SiSoToiDa"].ToString(),
                            reader["TrangThai"].ToString()
                        );
                    }
                }
            }
        }

        dgvLopHoc.DataSource = dt;
        lblTongLop.Text = $"Tổng: {dem} lớp";
    }

    //lay thong tin vao cac o nhap
    private void dgvLopHoc_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvLopHoc.CurrentRow == null) return;

        DataGridViewRow row = dgvLopHoc.CurrentRow;
        string maText = row.Cells["Mã lớp"].Value?.ToString() ?? "";
        if (string.IsNullOrEmpty(maText)) return;

        maLopDangChon = Convert.ToInt32(maText.Replace("LH-", ""));
        txtTenLop.Text = row.Cells["Tên lớp"].Value?.ToString() ?? "";
        cboKhoaHoc.Text = row.Cells["Khóa học"].Value?.ToString() ?? "";
        cboPhongHoc.Text = row.Cells["Phòng"].Value?.ToString() ?? "";
        cboGiaoVien.Text = row.Cells["Giảng viên"].Value?.ToString() ?? "";
        cboThuHoc.Text = row.Cells["Thứ học"].Value?.ToString() ?? "";
        cboCaHoc.Text = row.Cells["Ca học"].Value?.ToString() ?? "";

        string ngayKG = row.Cells["Khai giảng"].Value?.ToString() ?? "";
        if (DateTime.TryParse(ngayKG, out DateTime kg))
        {
            dtpNgayKhaiGiang.Value = kg;
        }

        if (decimal.TryParse(row.Cells["Sĩ số"].Value?.ToString(), out decimal siSo))
        {
            numSiSoToiDa.Value = siSo;
        }

        cboTrangThai.Text = row.Cells["Trạng thái"].Value?.ToString() ?? "Dang mo";
    }
    
    //them lop hoc moi vao bang (kiem tra trung phong hoac giao vien cung ca)
    private void btnThem_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTenLop.Text))
        {
            MessageBox.Show("Vui lòng nhập tên lớp học!", "Thông báo");
            return;
        }

        int maKhoa = Convert.ToInt32(cboKhoaHoc.SelectedValue);
        int maPhong = Convert.ToInt32(cboPhongHoc.SelectedValue);
        int maGV = Convert.ToInt32(cboGiaoVien.SelectedValue);
        string thuHoc = cboThuHoc.Text;
        string caHoc = cboCaHoc.Text;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            //phong dang sua chua thi khong mo lop moi duoc
            using (var cmdPhong = new SqliteCommand("SELECT TrangThai FROM PhongHoc WHERE MaPhong = @phong", conn))
            {
                cmdPhong.Parameters.AddWithValue("@phong", maPhong);
                if (Convert.ToString(cmdPhong.ExecuteScalar()) != "Hoat dong")
                {
                    MessageBox.Show("Phòng học này đang sửa chữa, vui lòng chọn phòng khác!", "Thông báo");
                    return;
                }
            }

            //kiem tra phong hoc hoac giang vien co bi trung lich voi cac lop chua ket thuc khong
            string sqlCheck = @"
                SELECT COUNT(*) FROM LopHoc
                WHERE ThuHoc = @thu AND CaHoc = @ca AND TrangThai <> 'Da ket thuc'
                  AND (MaPhong = @phong OR MaGV = @gv)";

            using (var cmdCheck = new SqliteCommand(sqlCheck, conn))
            {
                cmdCheck.Parameters.AddWithValue("@thu", thuHoc);
                cmdCheck.Parameters.AddWithValue("@ca", caHoc);
                cmdCheck.Parameters.AddWithValue("@phong", maPhong);
                cmdCheck.Parameters.AddWithValue("@gv", maGV);

                long biTrung = (long)cmdCheck.ExecuteScalar();
                if (biTrung > 0)
                {
                    MessageBox.Show("Phòng học hoặc Giảng viên này đã có lịch dạy ở lớp khác trong cùng Thứ và Ca học!", "Cảnh báo trùng lịch");
                    return;
                }
            }

            string sqlInsert = @"
                INSERT INTO LopHoc (TenLop, MaKhoaHoc, MaPhong, MaGV, ThuHoc, CaHoc, NgayKhaiGiang, SiSoToiDa, TrangThai)
                VALUES (@ten, @maKhoa, @maPhong, @maGV, @thu, @ca, @ngayKG, @siSo, @trangThai)";

            using (var cmd = new SqliteCommand(sqlInsert, conn))
            {
                cmd.Parameters.AddWithValue("@ten", txtTenLop.Text.Trim());
                cmd.Parameters.AddWithValue("@maKhoa", maKhoa);
                cmd.Parameters.AddWithValue("@maPhong", maPhong);
                cmd.Parameters.AddWithValue("@maGV", maGV);
                cmd.Parameters.AddWithValue("@thu", thuHoc);
                cmd.Parameters.AddWithValue("@ca", caHoc);
                cmd.Parameters.AddWithValue("@ngayKG", dtpNgayKhaiGiang.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@siSo", (int)numSiSoToiDa.Value);
                cmd.Parameters.AddWithValue("@trangThai", cboTrangThai.Text);

                cmd.ExecuteNonQuery();
            }
        }

        TaiDanhSachLopHoc();
        MessageBox.Show("Mở lớp học mới thành công!", "Thông báo");
    }
    
    //cap nhat thong tin lop hoc dang chon
    private void btnSua_Click(object sender, EventArgs e)
    {
        if (maLopDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn lớp học cần sửa dưới bảng!", "Thông báo");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtTenLop.Text))
        {
            MessageBox.Show("Tên lớp học không được để trống!", "Thông báo");
            return;
        }

        int maKhoa = Convert.ToInt32(cboKhoaHoc.SelectedValue);
        int maPhong = Convert.ToInt32(cboPhongHoc.SelectedValue);
        int maGV = Convert.ToInt32(cboGiaoVien.SelectedValue);
        string thuHoc = cboThuHoc.Text;
        string caHoc = cboCaHoc.Text;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            //kiem tra trung lich nhung ko tinh chinh lop dang sua
            string sqlCheck = @"
                SELECT COUNT(*) FROM LopHoc
                WHERE MaLop <> @maLop AND ThuHoc = @thu AND CaHoc = @ca AND TrangThai <> 'Da ket thuc'
                  AND (MaPhong = @phong OR MaGV = @gv)";

            using (var cmdCheck = new SqliteCommand(sqlCheck, conn))
            {
                cmdCheck.Parameters.AddWithValue("@maLop", maLopDangChon);
                cmdCheck.Parameters.AddWithValue("@thu", thuHoc);
                cmdCheck.Parameters.AddWithValue("@ca", caHoc);
                cmdCheck.Parameters.AddWithValue("@phong", maPhong);
                cmdCheck.Parameters.AddWithValue("@gv", maGV);

                long biTrung = (long)cmdCheck.ExecuteScalar();
                if (biTrung > 0)
                {
                    MessageBox.Show("Phòng học hoặc Giảng viên đã bị trùng lịch với một lớp khác cùng ca!", "Cảnh báo");
                    return;
                }
            }

            string sqlUpdate = @"
                UPDATE LopHoc
                SET TenLop = @ten, MaKhoaHoc = @maKhoa, MaPhong = @maPhong, MaGV = @maGV,
                    ThuHoc = @thu, CaHoc = @ca, NgayKhaiGiang = @ngayKG, SiSoToiDa = @siSo, TrangThai = @trangThai
                WHERE MaLop = @maLop";

            using (var cmd = new SqliteCommand(sqlUpdate, conn))
            {
                cmd.Parameters.AddWithValue("@ten", txtTenLop.Text.Trim());
                cmd.Parameters.AddWithValue("@maKhoa", maKhoa);
                cmd.Parameters.AddWithValue("@maPhong", maPhong);
                cmd.Parameters.AddWithValue("@maGV", maGV);
                cmd.Parameters.AddWithValue("@thu", thuHoc);
                cmd.Parameters.AddWithValue("@ca", caHoc);
                cmd.Parameters.AddWithValue("@ngayKG", dtpNgayKhaiGiang.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@siSo", (int)numSiSoToiDa.Value);
                cmd.Parameters.AddWithValue("@trangThai", cboTrangThai.Text);
                cmd.Parameters.AddWithValue("@maLop", maLopDangChon);

                cmd.ExecuteNonQuery();
            }
        }

        TaiDanhSachLopHoc();
        MessageBox.Show("Đã cập nhật thông tin lớp học thành công!", "Thông báo");
    }

    //xoa lop hoc (neu lop da co hoc vien dang ky thi khong dc xoa)
    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (maLopDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn lớp học cần xóa dưới bảng!", "Thông báo");
            return;
        }

        DialogResult hoi = MessageBox.Show("Bạn có chắc chắn muốn xóa lớp học này không?", "Xác nhận xóa",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (hoi != DialogResult.Yes) return;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            //kiem tra xem lop hoc da co hoc vien dang ky chua
            string sqlCheck = "SELECT COUNT(*) FROM DangKyHoc WHERE MaLop = @maLop";
            using (var cmdCheck = new SqliteCommand(sqlCheck, conn))
            {
                cmdCheck.Parameters.AddWithValue("@maLop", maLopDangChon);
                long soHocVien = (long)cmdCheck.ExecuteScalar();
                if (soHocVien > 0)
                {
                    MessageBox.Show("Lớp học này đã có học viên đăng ký, không thể xóa!", "Cảnh báo");
                    return;
                }
            }

            string sqlDel = "DELETE FROM LopHoc WHERE MaLop = @maLop";
            using (var cmdDel = new SqliteCommand(sqlDel, conn))
            {
                cmdDel.Parameters.AddWithValue("@maLop", maLopDangChon);
                cmdDel.ExecuteNonQuery();
            }
        }

        maLopDangChon = 0;
        txtTenLop.Clear();
        TaiDanhSachLopHoc();
        MessageBox.Show("Đã xóa lớp học thành công!", "Thông báo");
    }
    
    //refresh cac o nhap
    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        maLopDangChon = 0;
        txtTenLop.Clear();
        txtTimKiem.Clear();

        if (cboKhoaHoc.Items.Count > 0) cboKhoaHoc.SelectedIndex = 0;
        if (cboPhongHoc.Items.Count > 0) cboPhongHoc.SelectedIndex = 0;
        if (cboGiaoVien.Items.Count > 0) cboGiaoVien.SelectedIndex = 0;
        cboThuHoc.SelectedIndex = 0;
        cboCaHoc.SelectedIndex = 0;
        cboTrangThai.SelectedIndex = 0;

        dtpNgayKhaiGiang.Value = DateTime.Now;
        numSiSoToiDa.Value = 25;

        TaiDanhSachLopHoc();
    }

    //tim kiem theo ten lop, khoa hoc hoac giang vien
    private void btnTim_Click(object sender, EventArgs e)
    {
        TaiDanhSachLopHoc();
    }
    
    private void btnXuatExcel_Click(object sender, EventArgs e)
    {
        if (dgvLopHoc.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu lớp học để xuất!", "Thông báo");
            return;
        }

        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Filter = "Excel CSV (*.csv)|*.csv";
            sfd.FileName = "DanhSachLopHoc.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Mã lớp,Tên lớp,Khóa học,Phòng,Giảng viên,Thứ học,Ca học,Khai giảng,Sĩ số,Trạng thái");

                foreach (DataGridViewRow row in dgvLopHoc.Rows)
                {
                    string dong = $"\"{row.Cells[0].Value}\",\"{row.Cells[1].Value}\",\"{row.Cells[2].Value}\",\"{row.Cells[3].Value}\",\"{row.Cells[4].Value}\",\"{row.Cells[5].Value}\",\"{row.Cells[6].Value}\",\"{row.Cells[7].Value}\",\"{row.Cells[8].Value}\",\"{row.Cells[9].Value}\"";
                    sb.AppendLine(dong);
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Xuất danh sách lớp học ra file Excel thành công!", "Thông báo");
            }
        }
    }

    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}