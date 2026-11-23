using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class NhapDiemKetQua : Form
{
    public NhapDiemKetQua()
    {
        InitializeComponent();
        dgvDiem.DataBindingComplete += dgvDiem_DataBindingComplete;
        NapDanhSachLop();
        TaiBangDiem();

        cboLopHoc.SelectedIndexChanged += cboLopHoc_SelectedIndexChanged;
        btnDong.Click += btnDong_Click;
    }

    private void NapDanhSachLop()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("MaLop", typeof(int));
        dt.Columns.Add("HienThi", typeof(string));

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            using (var cmd = new SqliteCommand("SELECT MaLop, TenLop, TrangThai FROM LopHoc", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dt.Rows.Add(Convert.ToInt32(r["MaLop"]), r["TenLop"] + " (" + r["TrangThai"] + ")");
                }
            }
        }

        cboLopHoc.DataSource = dt;
        cboLopHoc.DisplayMember = "HienThi";
        cboLopHoc.ValueMember = "MaLop";
    }

    //diem luu dang so thuc, hien len bang dang 7.5 cho de nhap lai
    private string HienDiem(object giaTri)
    {
        if (giaTri == DBNull.Value) return "";
        return Convert.ToDouble(giaTri).ToString("0.0", CultureInfo.InvariantCulture);
    }

    //load hoc vien da dang ky lop kem diem da nhap truoc do (neu co)
    private void TaiBangDiem()
    {
        if (cboLopHoc.SelectedValue == null) return;
        int maLop = Convert.ToInt32(cboLopHoc.SelectedValue);

        DataTable dt = new DataTable();
        dt.Columns.Add("Mã HV");
        dt.Columns.Add("Họ tên");
        dt.Columns.Add("Số buổi vắng");
        dt.Columns.Add("Điểm GK");
        dt.Columns.Add("Điểm CK");
        dt.Columns.Add("ĐTB");
        dt.Columns.Add("Xếp loại");

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT hv.MaHV, hv.HoTenHV,
                       (SELECT COUNT(*) FROM DiemDanh dd
                        WHERE dd.MaLop = dk.MaLop AND dd.MaHV = dk.MaHV AND dd.TrangThai LIKE 'Vang%') AS SoBuoiVang,
                       kq.DiemGiuaKy, kq.DiemCuoiKy, kq.DiemTrungBinh, kq.XepLoai
                FROM DangKyHoc dk
                JOIN HocVien hv ON dk.MaHV = hv.MaHV
                LEFT JOIN KetQuaHocTap kq ON kq.MaLop = dk.MaLop AND kq.MaHV = dk.MaHV
                WHERE dk.MaLop = @maLop";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@maLop", maLop);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dt.Rows.Add(
                            "HV-" + reader["MaHV"].ToString(),
                            reader["HoTenHV"].ToString(),
                            reader["SoBuoiVang"].ToString(),
                            HienDiem(reader["DiemGiuaKy"]),
                            HienDiem(reader["DiemCuoiKy"]),
                            HienDiem(reader["DiemTrungBinh"]),
                            reader["XepLoai"].ToString()
                        );
                    }
                }
            }
        }

        dgvDiem.DataSource = dt;
        lblSoHV.Text = $"Lớp có {dt.Rows.Count} học viên";
    }

    //chi cho sua 2 cot diem, cac cot con lai chi xem
    private void dgvDiem_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (!dgvDiem.Columns.Contains("Điểm GK")) return;

        foreach (DataGridViewColumn col in dgvDiem.Columns)
        {
            col.ReadOnly = true;
        }
        dgvDiem.Columns["Điểm GK"].ReadOnly = false;
        dgvDiem.Columns["Điểm CK"].ReadOnly = false;
    }

    private void cboLopHoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        TaiBangDiem();
    }

    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}