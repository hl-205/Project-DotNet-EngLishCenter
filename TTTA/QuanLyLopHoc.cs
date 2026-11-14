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
}