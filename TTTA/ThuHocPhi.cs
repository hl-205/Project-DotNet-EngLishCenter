using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class ThuHocPhi : Form
{
    private int maDKDangChon = 0;
    private double conNoDangChon = 0;
    
    public ThuHocPhi()
    {
        InitializeComponent();
        KhoiTaoMacDinh();
        TaiDanhSachHoSo();

        dgvHoSo.CellClick += dgvHoSo_CellClick;
        btnTim.Click += btnTim_Click;
        btnXacNhan.Click += btnXacNhan_Click;
        btnLamMoi.Click += btnLamMoi_Click;
        btnInBienLai.Click += btnInBienLai_Click;
        btnDong.Click += btnDong_Click;
        
        this.Shown += ThuHocPhi_Shown;
    }
    
    //mo tu form cong no hoac form dang ky thi chon san ho so
    public ThuHocPhi(int maDangKy) : this()
    {
        HienThiHoSo(maDangKy);
    }
    
    private void KhoiTaoMacDinh()
    {
        cboHinhThuc.Items.Clear();
        cboHinhThuc.Items.Add("Tien mat");
        cboHinhThuc.Items.Add("Chuyen khoan");
        cboHinhThuc.Items.Add("Quet the");
        cboHinhThuc.SelectedIndex = 0;

        txtNguoiThu.Text = DatabaseHelper.NguoiDangNhap;
        dtpNgayThu.Value = DateTime.Now;
    }

    //chi lay cac ho so con no hoc phi
    private void TaiDanhSachHoSo()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Mã ĐK");
        dt.Columns.Add("Học viên");
        dt.Columns.Add("Số điện thoại");
        dt.Columns.Add("Lớp học");
        dt.Columns.Add("Phải đóng");
        dt.Columns.Add("Đã đóng");
        dt.Columns.Add("Còn nợ");
        dt.Columns.Add("Hình thức");

        int dem = 0;
        double tongNo = 0;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT dk.MaDangKy, hv.HoTenHV, hv.SoDienThoai, lh.TenLop,
                       dk.HocPhiPhaiDong, dk.DaDong, dk.ConNo, dk.TrangThaiDong
                FROM DangKyHoc dk
                JOIN HocVien hv ON dk.MaHV = hv.MaHV
                JOIN LopHoc lh ON dk.MaLop = lh.MaLop
                WHERE dk.ConNo > 0";

            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                sql += " AND (hv.HoTenHV LIKE @tuKhoa OR hv.SoDienThoai LIKE @tuKhoa)";

            using var cmd = new SqliteCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                cmd.Parameters.AddWithValue("@tuKhoa", "%" + txtTimKiem.Text.Trim() + "%");
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    dem++;
                    double conNo = Convert.ToDouble(reader["ConNo"]);
                    tongNo += conNo;

                    dt.Rows.Add(
                        "DK-" + reader["MaDangKy"].ToString(),
                        reader["HoTenHV"].ToString(),
                        reader["SoDienThoai"].ToString(),
                        reader["TenLop"].ToString(),
                        Convert.ToDouble(reader["HocPhiPhaiDong"]).ToString("N0"),
                        Convert.ToDouble(reader["DaDong"]).ToString("N0"),
                        conNo.ToString("N0"),
                        reader["TrangThaiDong"].ToString()
                    );
                }
            }
        }

        dgvHoSo.DataSource = dt;
        lblTongNo.Text = $"Còn {dem} hồ sơ nợ, tổng nợ: {tongNo:N0} đ";
        ToSangDongDangChon();
    }
    
    //tro lai dung dong cua ho so dang xem
    private void ToSangDongDangChon()
    {
        if (maDKDangChon == 0)
        {
            dgvHoSo.ClearSelection();
            return;
        }

        foreach (DataGridViewRow row in dgvHoSo.Rows)
        {
            if (row.Cells["Mã ĐK"].Value.ToString() == "DK-" + maDKDangChon)
            {
                dgvHoSo.CurrentCell = row.Cells[0];
                return;
            }
        }
        dgvHoSo.ClearSelection();
    }

    private void ThuHocPhi_Shown(object sender, EventArgs e)
    {
        ToSangDongDangChon();
    }

    //lay thong tin ho so dang chon len cac o ben duoi
    private void HienThiHoSo(int maDK)
    {
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT hv.HoTenHV, lh.TenLop, dk.ConNo
                FROM DangKyHoc dk
                JOIN HocVien hv ON dk.MaHV = hv.MaHV
                JOIN LopHoc lh ON dk.MaLop = lh.MaLop
                WHERE dk.MaDangKy = @ma";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ma", maDK);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        maDKDangChon = maDK;
                        conNoDangChon = Convert.ToDouble(reader["ConNo"]);

                        txtHocVien.Text = reader["HoTenHV"].ToString() + " - " + reader["TenLop"].ToString();
                        txtConNo.Text = conNoDangChon.ToString("N0") + " đ";
                        numSoTien.Value = (decimal)conNoDangChon;
                    }
                }
            }
        }
        TaiLichSuPhieuThu(maDK);
    }
    
    //load cac phieu thu da lap cua ho so, dot tiep theo = so phieu + 1
    private void TaiLichSuPhieuThu(int maDK)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Mã PT");
        dt.Columns.Add("Đợt");
        dt.Columns.Add("Ngày thu");
        dt.Columns.Add("Số tiền");
        dt.Columns.Add("Hình thức");
        dt.Columns.Add("Người thu");
        dt.Columns.Add("Ghi chú");

        int soPhieu = 0;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = "SELECT * FROM PhieuThuHocPhi WHERE MaDangKy = @ma ORDER BY DotDong";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ma", maDK);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        soPhieu++;
                        dt.Rows.Add(
                            "PT-" + reader["MaPhieuThu"].ToString(),
                            reader["DotDong"].ToString(),
                            reader["NgayThu"].ToString(),
                            Convert.ToDouble(reader["SoTienThu"]).ToString("N0"),
                            reader["HinhThucThanhToan"].ToString(),
                            reader["NguoiThu"].ToString(),
                            reader["GhiChu"].ToString()
                        );
                    }
                }
            }
        }

        dgvLichSu.DataSource = dt;
        txtDotDong.Text = (soPhieu + 1).ToString();
    }

    private void dgvHoSo_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow row = dgvHoSo.Rows[e.RowIndex];
        string maDK = row.Cells["Mã ĐK"].Value.ToString().Replace("DK-", "");
        HienThiHoSo(Convert.ToInt32(maDK));
    }

    private void btnTim_Click(object sender, EventArgs e)
    {
        TaiDanhSachHoSo();
    }
    
        //thanh toan gia lap: bam xac nhan la thu tien thanh cong
    private void btnXacNhan_Click(object sender, EventArgs e)
    {
        if (maDKDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn hồ sơ cần thu tiền ở bảng phía trên!", "Thông báo");
            return;
        }

        double soTien = Convert.ToDouble(numSoTien.Value);
        if (soTien <= 0)
        {
            MessageBox.Show("Số tiền thu phải lớn hơn 0!", "Thông báo");
            return;
        }
        if (soTien > conNoDangChon)
        {
            MessageBox.Show("Số tiền thu không được lớn hơn số tiền còn nợ!", "Thông báo");
            return;
        }
        if (string.IsNullOrWhiteSpace(txtNguoiThu.Text))
        {
            MessageBox.Show("Vui lòng nhập người thu!", "Thông báo");
            return;
        }

        DialogResult hoi = MessageBox.Show($"Xác nhận thu {soTien:N0} đ của học viên {txtHocVien.Text}?", "Xác nhận thu tiền",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (hoi != DialogResult.Yes) return;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            string sqlPhieu = @"
                INSERT INTO PhieuThuHocPhi (MaDangKy, DotDong, NgayThu, SoTienThu, HinhThucThanhToan, NguoiThu, GhiChu)
                VALUES (@ma, @dot, @ngay, @soTien, @hinhThuc, @nguoiThu, @ghiChu)";
            using (var cmd = new SqliteCommand(sqlPhieu, conn))
            {
                cmd.Parameters.AddWithValue("@ma", maDKDangChon);
                cmd.Parameters.AddWithValue("@dot", Convert.ToInt32(txtDotDong.Text));
                cmd.Parameters.AddWithValue("@ngay", dtpNgayThu.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@soTien", soTien);
                cmd.Parameters.AddWithValue("@hinhThuc", cboHinhThuc.Text);
                cmd.Parameters.AddWithValue("@nguoiThu", txtNguoiThu.Text.Trim());
                cmd.Parameters.AddWithValue("@ghiChu", txtGhiChu.Text.Trim());
                cmd.ExecuteNonQuery();
            }

            //cong vao da dong, tru vao con no
            string sqlCapNhat = "UPDATE DangKyHoc SET DaDong = DaDong + @soTien, ConNo = ConNo - @soTien WHERE MaDangKy = @ma";
            using (var cmd = new SqliteCommand(sqlCapNhat, conn))
            {
                cmd.Parameters.AddWithValue("@soTien", soTien);
                cmd.Parameters.AddWithValue("@ma", maDKDangChon);
                cmd.ExecuteNonQuery();
            }

            //dong du thi chuyen sang hoan tat
            string sqlHoanTat = "UPDATE DangKyHoc SET TrangThaiDong = 'Hoan tat' WHERE MaDangKy = @ma AND ConNo <= 0";
            using (var cmd = new SqliteCommand(sqlHoanTat, conn))
            {
                cmd.Parameters.AddWithValue("@ma", maDKDangChon);
                cmd.ExecuteNonQuery();
            }
        }

        MessageBox.Show("Thanh toán thành công!", "Thông báo");

        txtGhiChu.Clear();
        TaiDanhSachHoSo();
        HienThiHoSo(maDKDangChon);
    }
    
    //in bien lai cua phieu dang chon o bang lich su
    private void btnInBienLai_Click(object sender, EventArgs e)
    {
        if (dgvLichSu.CurrentRow == null)
        {
            MessageBox.Show("Vui lòng chọn phiếu thu ở bảng lịch sử bên phải!", "Thông báo");
            return;
        }

        string maPT = dgvLichSu.CurrentRow.Cells["Mã PT"].Value.ToString().Replace("PT-", "");
        using (var frm = new BienLaiHocPhi(Convert.ToInt32(maPT)))
        {
            frm.ShowDialog(this);
        }
    }

    //refresh lai cac o nhap
    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        maDKDangChon = 0;
        conNoDangChon = 0;

        txtHocVien.Clear();
        txtConNo.Clear();
        txtDotDong.Clear();
        txtGhiChu.Clear();
        txtTimKiem.Clear();
        numSoTien.Value = 0;
        cboHinhThuc.SelectedIndex = 0;
        dtpNgayThu.Value = DateTime.Now;
        dgvLichSu.DataSource = null;

        TaiDanhSachHoSo();
    }

    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}