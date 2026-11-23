using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class XetDuyetChungNhan : Form
{
    private int maLopDangXem = 0;

    public XetDuyetChungNhan()
    {
        InitializeComponent();
        NapDanhSachLop();
        TaiBangXetDuyet();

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

    //xet tung hoc vien da co ket qua: khong cam thi, dtb tu 5 tro len, da dong du hoc phi
    private void TaiBangXetDuyet()
    {
        if (cboLopHoc.SelectedValue == null) return;
        int maLop = Convert.ToInt32(cboLopHoc.SelectedValue);

        DataTable dt = new DataTable();
        dt.Columns.Add("Mã HV");
        dt.Columns.Add("Họ tên");
        dt.Columns.Add("ĐTB");
        dt.Columns.Add("Xếp loại");
        dt.Columns.Add("Số buổi vắng");
        dt.Columns.Add("Còn nợ");
        dt.Columns.Add("Kết quả xét");
        dt.Columns.Add("Lý do");
        dt.Columns.Add("Trạng thái");

        int soBuoiDaHoc = 0;
        int soDat = 0;
        int soDaCap = 0;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            using (var cmd = new SqliteCommand("SELECT IFNULL(MAX(BuoiSo), 0) FROM DiemDanh WHERE MaLop = @maLop", conn))
            {
                cmd.Parameters.AddWithValue("@maLop", maLop);
                soBuoiDaHoc = Convert.ToInt32(cmd.ExecuteScalar());
            }

            string sql = @"
                SELECT hv.MaHV, hv.HoTenHV, kq.DiemTrungBinh, kq.XepLoai,
                       kq.DuDieuKienCapChungNhan, kq.NgayCapChungNhan, IFNULL(dk.ConNo, 0) AS ConNo,
                       (SELECT COUNT(*) FROM DiemDanh dd
                        WHERE dd.MaLop = kq.MaLop AND dd.MaHV = kq.MaHV AND dd.TrangThai LIKE 'Vang%') AS SoBuoiVang
                FROM KetQuaHocTap kq
                JOIN HocVien hv ON kq.MaHV = hv.MaHV
                LEFT JOIN DangKyHoc dk ON dk.MaLop = kq.MaLop AND dk.MaHV = kq.MaHV
                WHERE kq.MaLop = @maLop";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@maLop", maLop);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        double dtb = Convert.ToDouble(reader["DiemTrungBinh"]);
                        double conNo = Convert.ToDouble(reader["ConNo"]);
                        int soBuoiVang = Convert.ToInt32(reader["SoBuoiVang"]);
                        string xepLoai = reader["XepLoai"].ToString();

                        string lyDo = "";
                        if (xepLoai == "Cam thi" || (soBuoiDaHoc > 0 && soBuoiVang * 2 > soBuoiDaHoc))
                            lyDo = "Bị cấm thi";
                        else if (dtb < 5)
                            lyDo = "ĐTB dưới 5";

                        if (conNo > 0)
                        {
                            if (lyDo != "") lyDo += ", ";
                            lyDo += "Còn nợ học phí";
                        }

                        string ketQua = lyDo == "" ? "Đạt" : "Không đạt";
                        if (ketQua == "Đạt") soDat++;

                        string trangThai = "Chưa cấp";
                        if (Convert.ToInt32(reader["DuDieuKienCapChungNhan"]) == 1)
                        {
                            trangThai = "Đã cấp ngày " + reader["NgayCapChungNhan"];
                            soDaCap++;
                        }

                        dt.Rows.Add(
                            "HV-" + reader["MaHV"].ToString(),
                            reader["HoTenHV"].ToString(),
                            dtb.ToString("0.0", CultureInfo.InvariantCulture),
                            xepLoai,
                            soBuoiVang + "/" + soBuoiDaHoc,
                            conNo.ToString("N0"),
                            ketQua,
                            lyDo,
                            trangThai
                        );
                    }
                }
            }
        }

        dgvXetDuyet.DataSource = dt;
        lblTongKet.Text = $"Có {dt.Rows.Count} học viên đã có điểm, {soDat} đạt điều kiện, {soDaCap} đã được cấp";
        maLopDangXem = maLop;
    }

    private void cboLopHoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        TaiBangXetDuyet();
    }

    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}