using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class DangKyLopHoc : Form
{
    public DangKyLopHoc()
    {
        InitializeComponent();
        NapDanhMucComboBox();
        TaiDanhSachDangKy();

        btnLamMoi.Click += btnLamMoi_Click;
        btnDong.Click += btnDong_Click;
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
                ORDER BY dk.MaDangKy DESC";

            using (var cmd = new SqliteCommand(sql, conn))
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

    //refresh lai cac o chon
    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        if (cboHocVien.Items.Count > 0) cboHocVien.SelectedIndex = 0;
        if (cboLopHoc.Items.Count > 0) cboLopHoc.SelectedIndex = 0;
        if (cboUuDai.Items.Count > 0) cboUuDai.SelectedIndex = 0;

        radDongMotLan.Checked = true;
        dtpNgayDangKy.Value = DateTime.Now;
        TaiDanhSachDangKy();
    }

    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}