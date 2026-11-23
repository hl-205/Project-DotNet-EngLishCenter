using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class NhapDiemKetQua : Form
{
    private int soBuoiDaHoc = 0;
    private int maLopDangXem = 0;
    private bool chuaLuu = false;
    
    public NhapDiemKetQua()
    {
        InitializeComponent();
        dgvDiem.DataBindingComplete += dgvDiem_DataBindingComplete;
        NapDanhSachLop();
        TaiBangDiem();

        cboLopHoc.SelectedIndexChanged += cboLopHoc_SelectedIndexChanged;
        btnDong.Click += btnDong_Click;
        btnTinhDiem.Click += btnTinhDiem_Click;
        btnLuuDiem.Click += btnLuuDiem_Click;
        dgvDiem.CellEndEdit += dgvDiem_CellEndEdit;
        this.FormClosing += NhapDiemKetQua_FormClosing;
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
            
            //so buoi lop da hoc = buoi lon nhat da diem danh
            using (var cmd = new SqliteCommand("SELECT IFNULL(MAX(BuoiSo), 0) FROM DiemDanh WHERE MaLop = @maLop", conn))
            {
                cmd.Parameters.AddWithValue("@maLop", maLop);
                soBuoiDaHoc = Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        //vang qua nua so buoi thi hien cam thi, khong hien diem
        foreach (DataRow dong in dt.Rows)
        {
            int soBuoiVang = Convert.ToInt32(dong["Số buổi vắng"]);
            if (soBuoiDaHoc > 0 && soBuoiVang * 2 > soBuoiDaHoc)
            {
                dong["Điểm GK"] = "";
                dong["Điểm CK"] = "";
                dong["ĐTB"] = "0.0";
                dong["Xếp loại"] = "Cam thi";
            }
        }
        
        dgvDiem.DataSource = dt;
        lblSoHV.Text = $"Lớp có {dt.Rows.Count} học viên, đã học {soBuoiDaHoc} buổi";
        maLopDangXem = maLop;
        chuaLuu = false;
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
        //doi lop ma lop cu con diem chua luu thi hoi co luu khong
        if (chuaLuu)
        {
            DialogResult hoi = MessageBox.Show("Điểm của lớp trước chưa được lưu, bạn có muốn lưu lại không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi == DialogResult.Yes) btnLuuDiem_Click(sender, e);
        }
        TaiBangDiem();
    }
    
    //go xong 1 o diem thi tu tinh lai luon
    private void dgvDiem_CellEndEdit(object sender, DataGridViewCellEventArgs e)
    {
        chuaLuu = true;
        TinhDiemCaLop();
    }

    //dong form ma con diem chua luu thi hoi lai
    private void NhapDiemKetQua_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (!chuaLuu) return;

        DialogResult hoi = MessageBox.Show("Có điểm vừa nhập chưa được lưu, bạn có chắc muốn đóng?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (hoi != DialogResult.Yes) e.Cancel = true;
    }

    //cho phep go 7,5 hoac 7.5 deu duoc, diem phai tu 0 den 10
    private bool DocDiem(string chuoi, out double diem)
    {
        chuoi = chuoi.Replace(",", ".");
        if (!double.TryParse(chuoi, NumberStyles.Float, CultureInfo.InvariantCulture, out diem)) return false;
        return diem >= 0 && diem <= 10;
    }

    private string XepLoai(double dtb)
    {
        if (dtb >= 9) return "Xuat sac";
        if (dtb >= 7.5) return "Gioi";
        if (dtb >= 6.5) return "Kha";
        if (dtb >= 5) return "Trung binh";
        return "Yeu";
    }

    //tinh dtb tung dong, xet cam thi, dong nao chua nhap du 2 diem thi bo qua
    private bool TinhDiemCaLop()
    {
        dgvDiem.EndEdit();

        foreach (DataGridViewRow row in dgvDiem.Rows)
        {
            string gk = Convert.ToString(row.Cells["Điểm GK"].Value).Trim();
            string ck = Convert.ToString(row.Cells["Điểm CK"].Value).Trim();

            int soBuoiVang = Convert.ToInt32(row.Cells["Số buổi vắng"].Value);

            //vang qua nua so buoi da hoc thi cam thi, khong can nhap diem
            if (soBuoiDaHoc > 0 && soBuoiVang * 2 > soBuoiDaHoc)
            {
                row.Cells["ĐTB"].Value = "0.0";
                row.Cells["Xếp loại"].Value = "Cam thi";
                row.Cells["Điểm GK"].Value = "";
                row.Cells["Điểm CK"].Value = "";
                continue;
            }

            double diemGK = -1, diemCK = -1;
            if ((gk != "" && !DocDiem(gk, out diemGK)) || (ck != "" && !DocDiem(ck, out diemCK)))
            {
                MessageBox.Show("Điểm của học viên " + row.Cells["Họ tên"].Value + " không hợp lệ (phải là số từ 0 đến 10)!", "Thông báo");
                return false;
            }

            //bi 0 diem giua ky hoac cuoi ky cung tinh la cam thi
            if (diemGK == 0 || diemCK == 0)
            {
                row.Cells["ĐTB"].Value = "0.0";
                row.Cells["Xếp loại"].Value = "Cam thi";
                continue;
            }

            if (gk == "" || ck == "")
            {
                row.Cells["ĐTB"].Value = "";
                row.Cells["Xếp loại"].Value = "";
                continue;
            }

            double dtb = Math.Round(diemGK * 0.4 + diemCK * 0.6, 1);
            row.Cells["ĐTB"].Value = dtb.ToString("0.0", CultureInfo.InvariantCulture);
            row.Cells["Xếp loại"].Value = XepLoai(dtb);
        }
        return true;
    }

    private void btnTinhDiem_Click(object sender, EventArgs e)
    {
        if (dgvDiem.Rows.Count == 0)
        {
            MessageBox.Show("Lớp này chưa có học viên nào!", "Thông báo");
            return;
        }

        if (TinhDiemCaLop())
            MessageBox.Show("Đã tính xong điểm trung bình và xếp loại, nhớ bấm Lưu kết quả!", "Thông báo");
    }
    
    //luu diem tung hoc vien, da co ket qua thi cap nhat, chua co thi them moi
    private void btnLuuDiem_Click(object sender, EventArgs e)
    {
        if (dgvDiem.Rows.Count == 0)
        {
            MessageBox.Show("Lớp này chưa có học viên nào!", "Thông báo");
            return;
        }
        if (!TinhDiemCaLop()) return;

        int maLop = maLopDangXem;
        int soHV = 0;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            foreach (DataGridViewRow row in dgvDiem.Rows)
            {
                string dtb = Convert.ToString(row.Cells["ĐTB"].Value);
                if (dtb == "") continue;

                int maHV = Convert.ToInt32(row.Cells["Mã HV"].Value.ToString().Replace("HV-", ""));
                double diemGK, diemCK, diemTB;
                DocDiem(Convert.ToString(row.Cells["Điểm GK"].Value), out diemGK);
                DocDiem(Convert.ToString(row.Cells["Điểm CK"].Value), out diemCK);
                DocDiem(dtb, out diemTB);
                string xepLoai = Convert.ToString(row.Cells["Xếp loại"].Value);

                long daCo = 0;
                using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM KetQuaHocTap WHERE MaLop = @maLop AND MaHV = @maHV", conn))
                {
                    cmd.Parameters.AddWithValue("@maLop", maLop);
                    cmd.Parameters.AddWithValue("@maHV", maHV);
                    daCo = (long)cmd.ExecuteScalar();
                }

                string sql;
                if (daCo > 0)
                {
                    sql = @"UPDATE KetQuaHocTap SET DiemGiuaKy = @gk, DiemCuoiKy = @ck, DiemTrungBinh = @tb, XepLoai = @xepLoai
                            WHERE MaLop = @maLop AND MaHV = @maHV";
                }
                else
                {
                    sql = @"INSERT INTO KetQuaHocTap (MaLop, MaHV, DiemGiuaKy, DiemCuoiKy, DiemTrungBinh, XepLoai, DuDieuKienCapChungNhan, NgayCapChungNhan)
                            VALUES (@maLop, @maHV, @gk, @ck, @tb, @xepLoai, 0, '')";
                }

                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@maLop", maLop);
                    cmd.Parameters.AddWithValue("@maHV", maHV);
                    cmd.Parameters.AddWithValue("@gk", diemGK);
                    cmd.Parameters.AddWithValue("@ck", diemCK);
                    cmd.Parameters.AddWithValue("@tb", diemTB);
                    cmd.Parameters.AddWithValue("@xepLoai", xepLoai);
                    cmd.ExecuteNonQuery();
                }
                soHV++;
            }
        }

        TaiBangDiem();
        MessageBox.Show($"Đã lưu kết quả học tập của {soHV} học viên!", "Thông báo");
    }
    
    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}