using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using System.IO;
using System.Text;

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
        
        btnDanhDauDaNhac.Click += btnDanhDauDaNhac_Click;
        btnXuatPhieuCanhBao.Click += btnXuatPhieuCanhBao_Click;
        btnXuatExcel.Click += btnXuatExcel_Click;
        btnDong.Click += btnDong_Click;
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
    
    //danh dau hoc vien da duoc nhac nho vang hoc tren database
    private void btnDanhDauDaNhac_Click(object sender, EventArgs e)
    {
        if (dgvCanhBaoVang.CurrentRow == null) return;

        string maHVText = dgvCanhBaoVang.CurrentRow.Cells["Mã HV"].Value?.ToString() ?? "";
        int maHV = Convert.ToInt32(maHVText.Replace("HV-", ""));
        string tenHV = dgvCanhBaoVang.CurrentRow.Cells["Tên học viên"].Value?.ToString() ?? "";
        string tenLop = dgvCanhBaoVang.CurrentRow.Cells["Lớp học"].Value?.ToString() ?? "";
        string trangThai = dgvCanhBaoVang.CurrentRow.Cells["Nhắc nhở"].Value?.ToString() ?? "";

        if (trangThai == "Đã nhắc nhở")
        {
            MessageBox.Show($"Học viên {tenHV} (Lớp {tenLop}) đã được đánh dấu nhắc nhở từ trước!", "Thông báo");
            return;
        }

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                UPDATE DiemDanh
                SET DaNhacNho = 1
                WHERE MaHV = @maHV 
                  AND TrangThai <> 'Co mat'
                  AND MaLop = (SELECT MaLop FROM LopHoc WHERE TenLop = @tenLop LIMIT 1)";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@maHV", maHV);
                cmd.Parameters.AddWithValue("@tenLop", tenLop);
                cmd.ExecuteNonQuery();
            }
        }

        TaiDanhSachCanhBao();
        MessageBox.Show($"Đã cập nhật trạng thái 'Đã nhắc nhở' cho học viên {tenHV}!", "Thông báo");
    }

    //xuat phieu canh bao vang hoc cho hoc vien dang chon ra file csv
    private void btnXuatPhieuCanhBao_Click(object sender, EventArgs e)
    {
        if (dgvCanhBaoVang.CurrentRow == null) return;

        string maHV = dgvCanhBaoVang.CurrentRow.Cells["Mã HV"].Value?.ToString() ?? "";
        string tenHV = dgvCanhBaoVang.CurrentRow.Cells["Tên học viên"].Value?.ToString() ?? "";
        string sdt = dgvCanhBaoVang.CurrentRow.Cells["Số điện thoại"].Value?.ToString() ?? "";
        string lop = dgvCanhBaoVang.CurrentRow.Cells["Lớp học"].Value?.ToString() ?? "";
        string coPhep = dgvCanhBaoVang.CurrentRow.Cells["Có phép"].Value?.ToString() ?? "0";
        string khongPhep = dgvCanhBaoVang.CurrentRow.Cells["Không phép"].Value?.ToString() ?? "0";
        string tongVang = dgvCanhBaoVang.CurrentRow.Cells["Tổng vắng"].Value?.ToString() ?? "0";

        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Filter = "Excel CSV (*.csv)|*.csv";
            sfd.FileName = $"PhieuCanhBaoVang_{maHV}.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("PHIẾU CẢNH BÁO HỌC VIÊN VẮNG HỌC");
                sb.AppendLine($"Ngày lập phiếu,\"{DateTime.Now:dd/MM/yyyy HH:mm}\"");
                sb.AppendLine();
                sb.AppendLine("Mã HV,Tên học viên,Số điện thoại,Lớp theo học,Vắng có phép,Vắng không phép,Tổng số buổi vắng");
                sb.AppendLine($"\"{maHV}\",\"{tenHV}\",\"{sdt}\",\"{lop}\",\"{coPhep}\",\"{khongPhep}\",\"{tongVang}\"");

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show($"Đã xuất phiếu cảnh báo vắng học của học viên {tenHV} thành công!", "Thông báo");
            }
        }
    }

    //xuat toan bo ds canh bao vang hoc file csv
    private void btnXuatExcel_Click(object sender, EventArgs e)
    {
        if (dgvCanhBaoVang.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo");
            return;
        }

        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Filter = "Excel CSV (*.csv)|*.csv";
            sfd.FileName = "DanhSachCanhBaoVang.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Mã HV,Tên học viên,Số điện thoại,Lớp học,Vắng có phép,Vắng không phép,Tổng vắng,Trạng thái nhắc nhở");

                foreach (DataGridViewRow row in dgvCanhBaoVang.Rows)
                {
                    string dong = $"\"{row.Cells[0].Value}\",\"{row.Cells[1].Value}\",\"{row.Cells[2].Value}\",\"{row.Cells[3].Value}\",\"{row.Cells[4].Value}\",\"{row.Cells[5].Value}\",\"{row.Cells[6].Value}\",\"{row.Cells[7].Value}\"";
                    sb.AppendLine(dong);
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Xuất danh sách cảnh báo vắng học thành công!", "Thông báo");
            }
        }
    }

    //close windowform
    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}