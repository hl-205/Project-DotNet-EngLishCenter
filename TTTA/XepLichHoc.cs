using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using System.Drawing;

namespace TTTA;

public partial class XepLichHoc : Form
{
    private int maLopDangChon = 0;
    
    public XepLichHoc()
    {
        InitializeComponent();
        NapDanhMucComboBox();
        TaiDanhSachLopHoc();

        dgvLopHoc.CellClick += dgvLopHoc_CellClick;
        btnLamMoi.Click += btnLamMoi_Click;
        btnDong.Click += btnDong_Click;
        btnKiemTra.Click += btnKiemTra_Click;
        btnLuuLich.Click += btnLuuLich_Click;
    }
    
    //lich va ca hoc giong ben form quan ly lop hoc
    private void NapDanhMucComboBox()
    {
        cboThuHoc.Items.Clear();
        cboThuHoc.Items.Add("T2-T4-T6");
        cboThuHoc.Items.Add("T3-T5-T7");
        cboThuHoc.Items.Add("T7-CN");

        cboCaHoc.Items.Clear();
        cboCaHoc.Items.Add("Ca 1 (18:00-19:30)");
        cboCaHoc.Items.Add("Ca 2 (19:30-21:00)");
        cboCaHoc.Items.Add("Ca sang (08:30-10:00)");

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            DataTable dtPhong = new DataTable();
            dtPhong.Columns.Add("MaPhong", typeof(int));
            dtPhong.Columns.Add("HienThi", typeof(string));
            using (var cmd = new SqliteCommand("SELECT MaPhong, TenPhong, SucChua FROM PhongHoc", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dtPhong.Rows.Add(Convert.ToInt32(r["MaPhong"]), r["TenPhong"] + " (" + r["SucChua"] + " chỗ)");
                }
            }
            cboPhongHoc.DataSource = dtPhong;
            cboPhongHoc.DisplayMember = "HienThi";
            cboPhongHoc.ValueMember = "MaPhong";

            DataTable dtGV = new DataTable();
            dtGV.Columns.Add("MaGV", typeof(int));
            dtGV.Columns.Add("HienThi", typeof(string));
            using (var cmd = new SqliteCommand("SELECT MaGV, HoTenGV, ChuyenMon FROM GiaoVien", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dtGV.Rows.Add(Convert.ToInt32(r["MaGV"]), r["HoTenGV"] + " - " + r["ChuyenMon"]);
                }
            }
            cboGiaoVien.DataSource = dtGV;
            cboGiaoVien.DisplayMember = "HienThi";
            cboGiaoVien.ValueMember = "MaGV";
        }
    }

    //chi lay cac lop chua ket thuc
    private void TaiDanhSachLopHoc()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Mã lớp");
        dt.Columns.Add("Tên lớp");
        dt.Columns.Add("Khóa học");
        dt.Columns.Add("Lịch học");
        dt.Columns.Add("Ca học");
        dt.Columns.Add("Phòng");
        dt.Columns.Add("Giáo viên");
        dt.Columns.Add("Sĩ số tối đa");
        dt.Columns.Add("Trạng thái");

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT lh.MaLop, lh.TenLop, kh.TenKhoaHoc, lh.ThuHoc, lh.CaHoc,
                       ph.TenPhong, gv.HoTenGV, lh.SiSoToiDa, lh.TrangThai
                FROM LopHoc lh
                JOIN KhoaHoc kh ON lh.MaKhoaHoc = kh.MaKhoaHoc
                JOIN PhongHoc ph ON lh.MaPhong = ph.MaPhong
                JOIN GiaoVien gv ON lh.MaGV = gv.MaGV
                WHERE lh.TrangThai <> 'Da ket thuc'";

            using (var cmd = new SqliteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    dt.Rows.Add(
                        "LH-" + reader["MaLop"].ToString(),
                        reader["TenLop"].ToString(),
                        reader["TenKhoaHoc"].ToString(),
                        reader["ThuHoc"].ToString(),
                        reader["CaHoc"].ToString(),
                        reader["TenPhong"].ToString(),
                        reader["HoTenGV"].ToString(),
                        reader["SiSoToiDa"].ToString(),
                        reader["TrangThai"].ToString()
                    );
                }
            }
        }

        dgvLopHoc.DataSource = dt;
    }

    //chon lop thi dua lich hien tai len cac o de sua
    private void dgvLopHoc_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        string maLop = dgvLopHoc.Rows[e.RowIndex].Cells["Mã lớp"].Value.ToString().Replace("LH-", "");
        maLopDangChon = Convert.ToInt32(maLop);

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            using (var cmd = new SqliteCommand("SELECT * FROM LopHoc WHERE MaLop = @ma", conn))
            {
                cmd.Parameters.AddWithValue("@ma", maLopDangChon);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtTenLop.Text = reader["TenLop"].ToString();
                        cboThuHoc.Text = reader["ThuHoc"].ToString();
                        cboCaHoc.Text = reader["CaHoc"].ToString();
                        cboPhongHoc.SelectedValue = Convert.ToInt32(reader["MaPhong"]);
                        cboGiaoVien.SelectedValue = Convert.ToInt32(reader["MaGV"]);
                    }
                }
            }
        }

        dgvXungDot.DataSource = null;
        lblKetQua.Text = "Chưa kiểm tra xung đột";
        lblKetQua.ForeColor = Color.Black;
    }
    
        //2 lich bi trung khi co it nhat 1 ngay giong nhau, vd T3-T5-T7 va T7-CN cung hoc T7
    private bool TrungNgayHoc(string lich1, string lich2)
    {
        string[] ngay1 = lich1.Split('-');
        string[] ngay2 = lich2.Split('-');

        foreach (string a in ngay1)
        {
            foreach (string b in ngay2)
            {
                if (a == b) return true;
            }
        }
        return false;
    }

    //so lich moi voi cac lop khac cung ca, tra ve so xung dot tim thay
    private int KiemTraXungDot()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Lớp bị trùng");
        dt.Columns.Add("Lịch học");
        dt.Columns.Add("Ca học");
        dt.Columns.Add("Lý do");

        string thuHoc = cboThuHoc.Text;
        string caHoc = cboCaHoc.Text;
        int maPhong = Convert.ToInt32(cboPhongHoc.SelectedValue);
        int maGV = Convert.ToInt32(cboGiaoVien.SelectedValue);

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            string sql = @"
                SELECT lh.TenLop, lh.ThuHoc, lh.CaHoc, lh.MaPhong, lh.MaGV, ph.TenPhong, gv.HoTenGV
                FROM LopHoc lh
                JOIN PhongHoc ph ON lh.MaPhong = ph.MaPhong
                JOIN GiaoVien gv ON lh.MaGV = gv.MaGV
                WHERE lh.MaLop <> @maLop AND lh.CaHoc = @ca AND lh.TrangThai <> 'Da ket thuc'";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@maLop", maLopDangChon);
                cmd.Parameters.AddWithValue("@ca", caHoc);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (!TrungNgayHoc(thuHoc, reader["ThuHoc"].ToString())) continue;

                        string lyDo = "";
                        if (Convert.ToInt32(reader["MaPhong"]) == maPhong)
                            lyDo = "Trùng phòng " + reader["TenPhong"];
                        if (Convert.ToInt32(reader["MaGV"]) == maGV)
                        {
                            if (lyDo != "") lyDo += ", ";
                            lyDo += "Trùng giáo viên " + reader["HoTenGV"];
                        }

                        if (lyDo != "")
                            dt.Rows.Add(reader["TenLop"].ToString(), reader["ThuHoc"].ToString(), reader["CaHoc"].ToString(), lyDo);
                    }
                }
            }

            //phong phai du cho cho si so toi da cua lop
            string sqlSucChua = @"
                SELECT ph.TenPhong, ph.SucChua, ph.TrangThai, lh.SiSoToiDa FROM PhongHoc ph, LopHoc lh
                WHERE ph.MaPhong = @phong AND lh.MaLop = @maLop";
            using (var cmd = new SqliteCommand(sqlSucChua, conn))
            {
                cmd.Parameters.AddWithValue("@phong", maPhong);
                cmd.Parameters.AddWithValue("@maLop", maLopDangChon);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        if (Convert.ToInt32(reader["SucChua"]) < Convert.ToInt32(reader["SiSoToiDa"]))
                        {
                            dt.Rows.Add(txtTenLop.Text, thuHoc, caHoc,
                                "Phòng " + reader["TenPhong"] + " chỉ chứa " + reader["SucChua"] + " người, lớp tối đa " + reader["SiSoToiDa"] + " học viên");
                        }

                        //phong dang sua chua thi khong xep lop vao duoc
                        if (reader["TrangThai"].ToString() != "Hoat dong")
                        {
                            dt.Rows.Add(txtTenLop.Text, thuHoc, caHoc, "Phòng " + reader["TenPhong"] + " đang sửa chữa");
                        }
                    }
                }
            }
            
            
            //check giao vien phai dung chuyen mon voi khoa hoc
            string sqlChuyenMon = @"
                SELECT gv.HoTenGV, gv.ChuyenMon, kh.TenKhoaHoc FROM GiaoVien gv, LopHoc lh
                JOIN KhoaHoc kh ON lh.MaKhoaHoc = kh.MaKhoaHoc
                WHERE gv.MaGV = @gv AND lh.MaLop = @maLop";
            using (var cmd = new SqliteCommand(sqlChuyenMon, conn))
            {
                cmd.Parameters.AddWithValue("@gv", maGV);
                cmd.Parameters.AddWithValue("@maLop", maLopDangChon);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string chuyenMon = reader["ChuyenMon"].ToString();
                        string tenKhoa = reader["TenKhoaHoc"].ToString();
                        if (!tenKhoa.ToUpper().Contains(chuyenMon.ToUpper()))
                        {
                            dt.Rows.Add(txtTenLop.Text, thuHoc, caHoc,
                                "Giáo viên " + reader["HoTenGV"] + " chuyên môn " + chuyenMon + ", không phù hợp khóa " + tenKhoa);
                        }
                    }
                }
            }
        }

        dgvXungDot.DataSource = dt;
        if (dt.Rows.Count == 0)
        {
            lblKetQua.Text = "Không có xung đột, có thể lưu lịch học";
            lblKetQua.ForeColor = Color.Green;
        }
        else
        {
            lblKetQua.Text = $"Phát hiện {dt.Rows.Count} xung đột, cần chọn lại lịch!";
            lblKetQua.ForeColor = Color.Red;
        }

        return dt.Rows.Count;
    }

    private bool KiemTraDauVao()
    {
        if (maLopDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn lớp cần xếp lịch ở bảng phía trên!", "Thông báo");
            return false;
        }
        if (cboThuHoc.SelectedIndex < 0 || cboCaHoc.SelectedIndex < 0)
        {
            MessageBox.Show("Vui lòng chọn lịch học và ca học!", "Thông báo");
            return false;
        }
        return true;
    }

    private void btnKiemTra_Click(object sender, EventArgs e)
    {
        if (!KiemTraDauVao()) return;
        KiemTraXungDot();
    }
    
    //luu lich moi, con xung dot thi khong cho luu
    private void btnLuuLich_Click(object sender, EventArgs e)
    {
        if (!KiemTraDauVao()) return;

        if (KiemTraXungDot() > 0)
        {
            MessageBox.Show("Lịch học mới bị xung đột, vui lòng xem bảng kết quả và chọn lại!", "Cảnh báo");
            return;
        }

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = "UPDATE LopHoc SET ThuHoc = @thu, CaHoc = @ca, MaPhong = @phong, MaGV = @gv WHERE MaLop = @maLop";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@thu", cboThuHoc.Text);
                cmd.Parameters.AddWithValue("@ca", cboCaHoc.Text);
                cmd.Parameters.AddWithValue("@phong", Convert.ToInt32(cboPhongHoc.SelectedValue));
                cmd.Parameters.AddWithValue("@gv", Convert.ToInt32(cboGiaoVien.SelectedValue));
                cmd.Parameters.AddWithValue("@maLop", maLopDangChon);
                cmd.ExecuteNonQuery();
            }
        }

        TaiDanhSachLopHoc();
        MessageBox.Show("Đã lưu lịch học mới cho lớp " + txtTenLop.Text + "!", "Thông báo");
    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        maLopDangChon = 0;
        txtTenLop.Clear();
        cboThuHoc.SelectedIndex = -1;
        cboCaHoc.SelectedIndex = -1;
        dgvXungDot.DataSource = null;
        lblKetQua.Text = "Chưa kiểm tra xung đột";
        lblKetQua.ForeColor = Color.Black;
        TaiDanhSachLopHoc();
    }

    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}