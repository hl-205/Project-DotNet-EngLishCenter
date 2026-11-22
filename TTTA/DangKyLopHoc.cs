using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using System.IO;
using System.Text;

namespace TTTA;

public partial class DangKyLopHoc : Form
{
    private double hocPhiGoc = 0;
    private double soTienGiam = 0;
    private double phaiDong = 0;
    private int maDKDangChon = 0;
    
    public DangKyLopHoc()
    {
        InitializeComponent();
        NapDanhMucComboBox();
        TaiDanhSachDangKy();
        TinhHocPhi();

        btnLamMoi.Click += btnLamMoi_Click;
        btnDong.Click += btnDong_Click;
        
        btnHuyDangKy.Click += btnHuyDangKy_Click;
        dgvDangKy.CellClick += dgvDangKy_CellClick;
        
        btnTim.Click += btnTim_Click;
        btnXuatExcel.Click += btnXuatExcel_Click;
        
        btnChuyenThuTien.Click += btnChuyenThuTien_Click;
        
        btnLuu.Click += btnLuu_Click;
        cboLopHoc.SelectedIndexChanged += ThayDoiThongTinHocPhi;
        cboUuDai.SelectedIndexChanged += ThayDoiThongTinHocPhi;
        radDongNhieuDot.CheckedChanged += ThayDoiThongTinHocPhi;
    }
    
    //lay ds hoc vien, lop hoc chua ket thuc va uu dai dang ap dung
    private void NapDanhMucComboBox()
    {
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            DataTable dtHV = new DataTable();
            dtHV.Columns.Add("MaHV", typeof(int));
            dtHV.Columns.Add("HienThi", typeof(string));
            using (var cmd = new SqliteCommand("SELECT MaHV, HoTenHV, SoDienThoai FROM HocVien", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dtHV.Rows.Add(Convert.ToInt32(r["MaHV"]), "HV-" + r["MaHV"] + " - " + r["HoTenHV"] + " - " + r["SoDienThoai"]);
                }
            }
            cboHocVien.DataSource = dtHV;
            cboHocVien.DisplayMember = "HienThi";
            cboHocVien.ValueMember = "MaHV";

            DataTable dtLop = new DataTable();
            dtLop.Columns.Add("MaLop", typeof(int));
            dtLop.Columns.Add("HienThi", typeof(string));
            using (var cmd = new SqliteCommand("SELECT MaLop, TenLop, ThuHoc, CaHoc FROM LopHoc WHERE TrangThai <> 'Da ket thuc'", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dtLop.Rows.Add(Convert.ToInt32(r["MaLop"]), r["TenLop"] + " (" + r["ThuHoc"] + ", " + r["CaHoc"] + ")");
                }
            }
            cboLopHoc.DataSource = dtLop;
            cboLopHoc.DisplayMember = "HienThi";
            cboLopHoc.ValueMember = "MaLop";

            DataTable dtUD = new DataTable();
            dtUD.Columns.Add("MaUuDai", typeof(int));
            dtUD.Columns.Add("HienThi", typeof(string));
            using (var cmd = new SqliteCommand("SELECT MaUuDai, TenUuDai, PhanTramGiam FROM ChinhSachUuDai WHERE TrangThai = 1", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dtUD.Rows.Add(Convert.ToInt32(r["MaUuDai"]), r["TenUuDai"] + " (giảm " + r["PhanTramGiam"] + "%)");
                }
            }
            cboUuDai.DataSource = dtUD;
            cboUuDai.DisplayMember = "HienThi";
            cboUuDai.ValueMember = "MaUuDai";
        }

        radDongMotLan.Checked = true;
        dtpNgayDangKy.Value = DateTime.Now;
    }

    //load ds dang ky hoc, moi nhat len dau
    private void TaiDanhSachDangKy()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Mã ĐK");
        dt.Columns.Add("Học viên");
        dt.Columns.Add("Lớp học");
        dt.Columns.Add("Học phí gốc");
        dt.Columns.Add("Miễn giảm");
        dt.Columns.Add("Phải nộp");
        dt.Columns.Add("Đã đóng");
        dt.Columns.Add("Còn nợ");
        dt.Columns.Add("Hình thức");
        dt.Columns.Add("Ngày ĐK");

        int dem = 0;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT dk.MaDangKy, hv.HoTenHV, lh.TenLop, dk.TongHocPhi, dk.SoTienGiam,
                       dk.HocPhiPhaiDong, dk.DaDong, dk.ConNo, dk.TrangThaiDong, dk.NgayDangKy
                FROM DangKyHoc dk
                JOIN HocVien hv ON dk.MaHV = hv.MaHV
                JOIN LopHoc lh ON dk.MaLop = lh.MaLop
                WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                sql += " AND (hv.HoTenHV LIKE @tuKhoa OR hv.SoDienThoai LIKE @tuKhoa)";
            sql += " ORDER BY dk.MaDangKy DESC";

            using var cmd = new SqliteCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                cmd.Parameters.AddWithValue("@tuKhoa", "%" + txtTimKiem.Text.Trim() + "%");
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    dem++;
                    dt.Rows.Add(
                        "DK-" + reader["MaDangKy"].ToString(),
                        reader["HoTenHV"].ToString(),
                        reader["TenLop"].ToString(),
                        Convert.ToDouble(reader["TongHocPhi"]).ToString("N0"),
                        Convert.ToDouble(reader["SoTienGiam"]).ToString("N0"),
                        Convert.ToDouble(reader["HocPhiPhaiDong"]).ToString("N0"),
                        Convert.ToDouble(reader["DaDong"]).ToString("N0"),
                        Convert.ToDouble(reader["ConNo"]).ToString("N0"),
                        reader["TrangThaiDong"].ToString(),
                        reader["NgayDangKy"].ToString()
                    );
                }
            }
        }

        dgvDangKy.DataSource = dt;
        lblTong.Text = $"Tổng: {dem} lượt đăng ký";
    }

        //tinh hoc phi theo khoa hoc cua lop va muc giam cua uu dai
    private void TinhHocPhi()
    {
        if (cboLopHoc.SelectedValue == null || cboUuDai.SelectedValue == null) return;

        int maLop = Convert.ToInt32(cboLopHoc.SelectedValue);
        int maUuDai = Convert.ToInt32(cboUuDai.SelectedValue);
        double phanTram = 0;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            string sqlHocPhi = @"
                SELECT kh.HocPhiGoc FROM LopHoc lh
                JOIN KhoaHoc kh ON lh.MaKhoaHoc = kh.MaKhoaHoc
                WHERE lh.MaLop = @maLop";
            using (var cmd = new SqliteCommand(sqlHocPhi, conn))
            {
                cmd.Parameters.AddWithValue("@maLop", maLop);
                hocPhiGoc = Convert.ToDouble(cmd.ExecuteScalar());
            }

            using (var cmd = new SqliteCommand("SELECT PhanTramGiam FROM ChinhSachUuDai WHERE MaUuDai = @ma", conn))
            {
                cmd.Parameters.AddWithValue("@ma", maUuDai);
                phanTram = Convert.ToDouble(cmd.ExecuteScalar());
            }
        }

        soTienGiam = hocPhiGoc * phanTram / 100;
        phaiDong = hocPhiGoc - soTienGiam;

        txtHocPhiGoc.Text = hocPhiGoc.ToString("N0") + " đ";
        txtSoTienGiam.Text = soTienGiam.ToString("N0") + " đ";
        txtPhaiDong.Text = phaiDong.ToString("N0") + " đ";

        if (radDongNhieuDot.Checked)
            txtDot1.Text = (phaiDong / 2).ToString("N0") + " đ";
        else
            txtDot1.Text = "Không chia đợt";
    }

    //doi lop, doi uu dai hoac doi hinh thuc dong thi tinh lai
    private void ThayDoiThongTinHocPhi(object sender, EventArgs e)
    {
        TinhHocPhi();
    }

    //luu dang ky moi (kiem tra trung dang ky va si so lop)
    private void btnLuu_Click(object sender, EventArgs e)
    {
        if (cboHocVien.SelectedValue == null || cboLopHoc.SelectedValue == null || cboUuDai.SelectedValue == null)
        {
            MessageBox.Show("Vui lòng chọn đầy đủ học viên, lớp học và ưu đãi!", "Thông báo");
            return;
        }

        int maHV = Convert.ToInt32(cboHocVien.SelectedValue);
        int maLop = Convert.ToInt32(cboLopHoc.SelectedValue);
        int maUuDai = Convert.ToInt32(cboUuDai.SelectedValue);
        TinhHocPhi();

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            string sqlTrung = "SELECT COUNT(*) FROM DangKyHoc WHERE MaHV = @maHV AND MaLop = @maLop";
            using (var cmd = new SqliteCommand(sqlTrung, conn))
            {
                cmd.Parameters.AddWithValue("@maHV", maHV);
                cmd.Parameters.AddWithValue("@maLop", maLop);
                long daCo = (long)cmd.ExecuteScalar();
                if (daCo > 0)
                {
                    MessageBox.Show("Học viên này đã đăng ký lớp học này rồi!", "Thông báo");
                    return;
                }
            }

            string sqlSiSo = @"
                SELECT lh.SiSoToiDa, (SELECT COUNT(*) FROM DangKyHoc WHERE MaLop = lh.MaLop) AS DaDangKy
                FROM LopHoc lh WHERE lh.MaLop = @maLop";
            using (var cmd = new SqliteCommand(sqlSiSo, conn))
            {
                cmd.Parameters.AddWithValue("@maLop", maLop);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int siSoToiDa = Convert.ToInt32(reader["SiSoToiDa"]);
                        int daDangKy = Convert.ToInt32(reader["DaDangKy"]);
                        if (daDangKy >= siSoToiDa)
                        {
                            MessageBox.Show("Lớp học đã đủ sĩ số, không thể đăng ký thêm!", "Thông báo");
                            return;
                        }
                    }
                }
            }

            string sqlInsert = @"
                INSERT INTO DangKyHoc (MaHV, MaLop, NgayDangKy, MaUuDai, TongHocPhi, SoTienGiam, HocPhiPhaiDong, DaDong, ConNo, TrangThaiDong)
                VALUES (@maHV, @maLop, @ngay, @maUuDai, @tong, @giam, @phaiDong, 0, @conNo, @trangThai)";

            using (var cmd = new SqliteCommand(sqlInsert, conn))
            {
                cmd.Parameters.AddWithValue("@maHV", maHV);
                cmd.Parameters.AddWithValue("@maLop", maLop);
                cmd.Parameters.AddWithValue("@ngay", dtpNgayDangKy.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@maUuDai", maUuDai);
                cmd.Parameters.AddWithValue("@tong", hocPhiGoc);
                cmd.Parameters.AddWithValue("@giam", soTienGiam);
                cmd.Parameters.AddWithValue("@phaiDong", phaiDong);
                cmd.Parameters.AddWithValue("@conNo", phaiDong);
                cmd.Parameters.AddWithValue("@trangThai", radDongMotLan.Checked ? "Dong 1 lan" : "Dong nhieu dot");

                cmd.ExecuteNonQuery();
            }
        }

        TaiDanhSachDangKy();
        MessageBox.Show("Đăng ký lớp học thành công!", "Thông báo");
    }
    
    //chon 1 dong duoi bang de huy dang ky
    private void dgvDangKy_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow row = dgvDangKy.Rows[e.RowIndex];
        string maDK = row.Cells["Mã ĐK"].Value.ToString().Replace("DK-", "");
        maDKDangChon = Convert.ToInt32(maDK);
    }

    //chi cho huy khi hoc vien chua dong tien
    private void btnHuyDangKy_Click(object sender, EventArgs e)
    {
        if (maDKDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn đăng ký cần hủy dưới bảng!", "Thông báo");
            return;
        }

        DialogResult hoi = MessageBox.Show("Bạn có chắc chắn muốn hủy đăng ký này?", "Xác nhận hủy",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (hoi != DialogResult.Yes) return;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            using (var cmd = new SqliteCommand("SELECT DaDong FROM DangKyHoc WHERE MaDangKy = @ma", conn))
            {
                cmd.Parameters.AddWithValue("@ma", maDKDangChon);
                double daDong = Convert.ToDouble(cmd.ExecuteScalar());
                if (daDong > 0)
                {
                    MessageBox.Show("Học viên đã đóng tiền cho đăng ký này, không thể hủy!", "Thông báo");
                    return;
                }
            }

            using (var cmd = new SqliteCommand("DELETE FROM DangKyHoc WHERE MaDangKy = @ma", conn))
            {
                cmd.Parameters.AddWithValue("@ma", maDKDangChon);
                cmd.ExecuteNonQuery();
            }
        }

        maDKDangChon = 0;
        TaiDanhSachDangKy();
        MessageBox.Show("Đã hủy đăng ký thành công!", "Thông báo");
    }
    
    private void btnTim_Click(object sender, EventArgs e)
    {
        TaiDanhSachDangKy();
    }

    //xuat ds dang ky tren bang ra file csv
    private void btnXuatExcel_Click(object sender, EventArgs e)
    {
        if (dgvDangKy.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo");
            return;
        }

        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Filter = "Excel CSV (*.csv)|*.csv";
            sfd.FileName = "DanhSachDangKyHoc.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Mã ĐK,Học viên,Lớp học,Học phí gốc,Miễn giảm,Phải nộp,Đã đóng,Còn nợ,Hình thức,Ngày ĐK");

                foreach (DataGridViewRow row in dgvDangKy.Rows)
                {
                    string dong = "";
                    for (int i = 0; i < dgvDangKy.Columns.Count; i++)
                    {
                        dong += $"\"{row.Cells[i].Value}\"";
                        if (i < dgvDangKy.Columns.Count - 1) dong += ",";
                    }
                    sb.AppendLine(dong);
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Xuất file thành công!", "Thông báo");
            }
        }
    }
    
    //mo form thu hoc phi voi dang ky dang chon
    private void btnChuyenThuTien_Click(object sender, EventArgs e)
    {
        if (maDKDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn đăng ký cần thu tiền dưới bảng!", "Thông báo");
            return;
        }

        using (var frm = new ThuHocPhi(maDKDangChon))
        {
            frm.ShowDialog(this);
        }
        TaiDanhSachDangKy();
    }
    
    //refresh lai cac o chon
    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        if (cboHocVien.Items.Count > 0) cboHocVien.SelectedIndex = 0;
        if (cboLopHoc.Items.Count > 0) cboLopHoc.SelectedIndex = 0;
        if (cboUuDai.Items.Count > 0) cboUuDai.SelectedIndex = 0;
        
        radDongMotLan.Checked = true;
        dtpNgayDangKy.Value = DateTime.Now;
        txtTimKiem.Clear();
        maDKDangChon = 0;
        TaiDanhSachDangKy();
        TinhHocPhi();
    }

    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}