using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class CanhBaoVangHoc : Form
{
    public CanhBaoVangHoc()
    {
        InitializeComponent();
        KhoiTaoBoLoc();
        TaiDanhSachCanhBao();
        
        btnLoc.Click += btnLoc_Click;
        btnBoLoc.Click += btnBoLoc_Click;
    }
    
    //them ds lop hoc va trang thai nhac nho
    private void KhoiTaoBoLoc()
    {
        cboLopHoc.Items.Clear();
        cboLopHoc.Items.Add("Tất cả lớp học");

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = "SELECT TenLop FROM LopHoc";
            using (var cmd = new SqliteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    cboLopHoc.Items.Add(reader["TenLop"].ToString());
                }
            }
        }
        cboLopHoc.SelectedIndex = 0;

        cboTrangThaiNhac.Items.Clear();
        cboTrangThaiNhac.Items.Add("Tất cả trạng thái");
        cboTrangThaiNhac.Items.Add("Chưa nhắc nhở");
        cboTrangThaiNhac.Items.Add("Đã nhắc nhở");
        cboTrangThaiNhac.SelectedIndex = 0;
    }

    //thong ke so buoi vang cua hoc vien tu bang DiemDanh
    private void TaiDanhSachCanhBao()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Mã HV");
        dt.Columns.Add("Tên học viên");
        dt.Columns.Add("Số điện thoại");
        dt.Columns.Add("Lớp học");
        dt.Columns.Add("Có phép");
        dt.Columns.Add("Không phép");
        dt.Columns.Add("Tổng vắng");
        dt.Columns.Add("Nhắc nhở");

        int tongCanhBao = 0;
        int chuaNhac = 0;
        int daNhac = 0;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT hv.MaHV, hv.HoTenHV, hv.SoDienThoai, lh.TenLop,
                       SUM(CASE WHEN dd.TrangThai = 'Vang co phep' THEN 1 ELSE 0 END) AS VangCoPhep,
                       SUM(CASE WHEN dd.TrangThai = 'Vang khong phep' THEN 1 ELSE 0 END) AS VangKhongPhep,
                       COUNT(dd.MaDiemDanh) AS TongBuoiVang,
                       MIN(dd.DaNhacNho) AS TrangThaiNhac
                FROM DiemDanh dd
                JOIN HocVien hv ON dd.MaHV = hv.MaHV
                JOIN LopHoc lh ON dd.MaLop = lh.MaLop
                WHERE dd.TrangThai <> 'Co mat'";

            //loc theo lop hoc
            if (cboLopHoc.SelectedIndex > 0)
            {
                sql += " AND lh.TenLop = @tenLop";
            }

            sql += @"
                GROUP BY hv.MaHV, hv.HoTenHV, hv.SoDienThoai, lh.TenLop
                HAVING COUNT(dd.MaDiemDanh) >= @soBuoiVang";

            //loc theo trang thai da nhac nho hay chua
            if (cboTrangThaiNhac.SelectedIndex == 1)
            {
                sql += " AND MIN(dd.DaNhacNho) = 0";
            }
            else if (cboTrangThaiNhac.SelectedIndex == 2)
            {
                sql += " AND MIN(dd.DaNhacNho) = 1";
            }

            using (var cmd = new SqliteCommand(sql, conn))
            {
                if (cboLopHoc.SelectedIndex > 0)
                {
                    cmd.Parameters.AddWithValue("@tenLop", cboLopHoc.Text);
                }
                cmd.Parameters.AddWithValue("@soBuoiVang", (int)numSoBuoiVang.Value);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int coPhep = Convert.ToInt32(reader["VangCoPhep"]);
                        int khongPhep = Convert.ToInt32(reader["VangKhongPhep"]);
                        int tongVang = Convert.ToInt32(reader["TongBuoiVang"]);
                        int trangThaiNhac = Convert.ToInt32(reader["TrangThaiNhac"]);

                        string textNhac = trangThaiNhac == 1 ? "Đã nhắc nhở" : "Chưa nhắc nhở";

                        tongCanhBao++;
                        if (trangThaiNhac == 1)
                            daNhac++;
                        else
                            chuaNhac++;

                        dt.Rows.Add(
                            "HV-" + reader["MaHV"].ToString(),
                            reader["HoTenHV"].ToString(),
                            reader["SoDienThoai"].ToString(),
                            reader["TenLop"].ToString(),
                            coPhep,
                            khongPhep,
                            tongVang,
                            textNhac
                        );
                    }
                }
            }
        }

        dgvCanhBaoVang.DataSource = dt;

        lblTongCanhBao.Text = $"Tổng số học viên trong diện cảnh báo: {tongCanhBao}";
        lblChuaNhac.Text = $"Chưa nhắc nhở: {chuaNhac}";
        lblDaNhac.Text = $"Đã nhắc nhở: {daNhac}";
    }
    
    //thao tac btn loc ds theo dieu kien da chon
    private void btnLoc_Click(object sender, EventArgs e)
    {
        TaiDanhSachCanhBao();
    }

    //thao tac btn bo loc de dua ve mac dinh ban dau
    private void btnBoLoc_Click(object sender, EventArgs e)
    {
        cboLopHoc.SelectedIndex = 0;
        numSoBuoiVang.Value = 1;
        cboTrangThaiNhac.SelectedIndex = 0;
        TaiDanhSachCanhBao();
    }
}