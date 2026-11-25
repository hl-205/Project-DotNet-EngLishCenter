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
        btnDuyet.Click += btnDuyet_Click;
        btnHuyDuyet.Click += btnHuyDuyet_Click;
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

    //duyet cap cho tat ca hoc vien dat dieu kien ma chua duoc cap
    private void btnDuyet_Click(object sender, EventArgs e)
    {
        //lop phai hoc xong moi duoc cap chung nhan
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            using (var cmd = new SqliteCommand("SELECT TrangThai FROM LopHoc WHERE MaLop = @maLop", conn))
            {
                cmd.Parameters.AddWithValue("@maLop", maLopDangXem);
                if (Convert.ToString(cmd.ExecuteScalar()) != "Da ket thuc")
                {
                    MessageBox.Show("Lớp này chưa kết thúc nên chưa thể cấp chứng nhận!\nVào Quản lý lớp học đổi trạng thái lớp thành \"Da ket thuc\" trước.", "Thông báo");
                    return;
                }
            }
        }

        int soCanDuyet = 0;
        foreach (DataGridViewRow row in dgvXetDuyet.Rows)
        {
            if (row.Cells["Kết quả xét"].Value.ToString() == "Đạt" && row.Cells["Trạng thái"].Value.ToString() == "Chưa cấp")
                soCanDuyet++;
        }

        if (soCanDuyet == 0)
        {
            MessageBox.Show("Không có học viên nào mới đạt điều kiện để duyệt!", "Thông báo");
            return;
        }

        DialogResult hoi = MessageBox.Show($"Duyệt cấp chứng nhận cho {soCanDuyet} học viên đạt điều kiện?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (hoi != DialogResult.Yes) return;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            foreach (DataGridViewRow row in dgvXetDuyet.Rows)
            {
                if (row.Cells["Kết quả xét"].Value.ToString() != "Đạt") continue;
                if (row.Cells["Trạng thái"].Value.ToString() != "Chưa cấp") continue;

                int maHV = Convert.ToInt32(row.Cells["Mã HV"].Value.ToString().Replace("HV-", ""));
                string sql = @"UPDATE KetQuaHocTap SET DuDieuKienCapChungNhan = 1, NgayCapChungNhan = @ngay
                               WHERE MaLop = @maLop AND MaHV = @maHV";

                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ngay", DateTime.Now.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@maLop", maLopDangXem);
                    cmd.Parameters.AddWithValue("@maHV", maHV);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        TaiBangXetDuyet();
        MessageBox.Show($"Đã duyệt cấp chứng nhận cho {soCanDuyet} học viên!", "Thông báo");
    }

    //huy duyet cua hoc vien dang chon neu duyet nham
    private void btnHuyDuyet_Click(object sender, EventArgs e)
    {
        if (dgvXetDuyet.CurrentRow == null)
        {
            MessageBox.Show("Vui lòng chọn học viên cần hủy duyệt!", "Thông báo");
            return;
        }

        DataGridViewRow row = dgvXetDuyet.CurrentRow;
        if (row.Cells["Trạng thái"].Value.ToString() == "Chưa cấp")
        {
            MessageBox.Show("Học viên này chưa được cấp chứng nhận!", "Thông báo");
            return;
        }

        DialogResult hoi = MessageBox.Show("Hủy duyệt chứng nhận của học viên " + row.Cells["Họ tên"].Value + "?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (hoi != DialogResult.Yes) return;

        int maHV = Convert.ToInt32(row.Cells["Mã HV"].Value.ToString().Replace("HV-", ""));
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"UPDATE KetQuaHocTap SET DuDieuKienCapChungNhan = 0, NgayCapChungNhan = ''
                           WHERE MaLop = @maLop AND MaHV = @maHV";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@maLop", maLopDangXem);
                cmd.Parameters.AddWithValue("@maHV", maHV);
                cmd.ExecuteNonQuery();
            }
        }

        TaiBangXetDuyet();
        MessageBox.Show("Đã hủy duyệt chứng nhận!", "Thông báo");
    }
    
    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}