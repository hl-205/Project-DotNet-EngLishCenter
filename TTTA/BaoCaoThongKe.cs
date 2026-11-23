using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class BaoCaoThongKe : Form
{
    public BaoCaoThongKe()
    {
        InitializeComponent();
        NapDanhSachNam();
        TaiBaoCao();

        cboNam.SelectedIndexChanged += cboNam_SelectedIndexChanged;
        btnLamMoi.Click += btnLamMoi_Click;
        btnXuatExcel.Click += btnXuatExcel_Click;
        btnDong.Click += btnDong_Click;
    }

    //lay cac nam co phieu thu, them nam hien tai neu chua co
    private void NapDanhSachNam()
    {
        cboNam.Items.Clear();
        string namNay = DateTime.Now.Year.ToString();
        cboNam.Items.Add(namNay);

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = "SELECT DISTINCT substr(NgayThu, 1, 4) AS Nam FROM PhieuThuHocPhi ORDER BY Nam DESC";
            using (var cmd = new SqliteCommand(sql, conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    string nam = r["Nam"].ToString();
                    if (nam != namNay && nam != "") cboNam.Items.Add(nam);
                }
            }
        }

        cboNam.SelectedIndex = 0;
    }

    private void TaiBaoCao()
    {
        TaiTongQuan();
        TaiDoanhThuTheoThang();
        TaiThongKeTheoKhoa();
    }

    //dung chung cho cac cau dem/tong chi tra ve 1 so
    private double LaySo(SqliteConnection conn, string sql)
    {
        using (var cmd = new SqliteCommand(sql, conn))
        {
            if (sql.Contains("@nam"))
                cmd.Parameters.AddWithValue("@nam", cboNam.Text);
            return Convert.ToDouble(cmd.ExecuteScalar());
        }
    }

    private void TaiTongQuan()
    {
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            double tongHV = LaySo(conn, "SELECT COUNT(*) FROM HocVien");
            double lopDangMo = LaySo(conn, "SELECT COUNT(*) FROM LopHoc WHERE TrangThai <> 'Da ket thuc'");
            double doanhThuNam = LaySo(conn, "SELECT IFNULL(SUM(SoTienThu), 0) FROM PhieuThuHocPhi WHERE substr(NgayThu, 1, 4) = @nam");
            double tongNo = LaySo(conn, "SELECT IFNULL(SUM(ConNo), 0) FROM DangKyHoc");
            double soCoDiem = LaySo(conn, "SELECT COUNT(*) FROM KetQuaHocTap");
            double soDaCap = LaySo(conn, "SELECT COUNT(*) FROM KetQuaHocTap WHERE DuDieuKienCapChungNhan = 1");

            lblTongHV.Text = "Tổng học viên: " + tongHV;
            lblLopDangMo.Text = "Lớp đang mở: " + lopDangMo;
            lblDoanhThu.Text = "Doanh thu năm " + cboNam.Text + ": " + doanhThuNam.ToString("N0") + " đ";
            lblCongNo.Text = "Tổng công nợ hiện tại: " + tongNo.ToString("N0") + " đ";

            if (soCoDiem > 0)
                lblTiLeCap.Text = "Tỉ lệ cấp chứng nhận: " + soDaCap + "/" + soCoDiem + " (" + Math.Round(soDaCap * 100 / soCoDiem, 1) + "%)";
            else
                lblTiLeCap.Text = "Tỉ lệ cấp chứng nhận: chưa có kết quả";
        }
    }

    //du 12 thang, thang nao khong co phieu thu thi bang 0
    private void TaiDoanhThuTheoThang()
    {
        int[] soPhieu = new int[13];
        double[] doanhThu = new double[13];

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT substr(NgayThu, 6, 2) AS Thang, COUNT(*) AS SoPhieu, SUM(SoTienThu) AS DoanhThu
                FROM PhieuThuHocPhi
                WHERE substr(NgayThu, 1, 4) = @nam
                GROUP BY Thang";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nam", cboNam.Text);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int thang = Convert.ToInt32(reader["Thang"]);
                        soPhieu[thang] = Convert.ToInt32(reader["SoPhieu"]);
                        doanhThu[thang] = Convert.ToDouble(reader["DoanhThu"]);
                    }
                }
            }
        }

        DataTable dt = new DataTable();
        dt.Columns.Add("Tháng");
        dt.Columns.Add("Số phiếu thu");
        dt.Columns.Add("Doanh thu");

        int tongPhieu = 0;
        double tongTien = 0;
        for (int i = 1; i <= 12; i++)
        {
            dt.Rows.Add("Tháng " + i, soPhieu[i], doanhThu[i].ToString("N0"));
            tongPhieu += soPhieu[i];
            tongTien += doanhThu[i];
        }
        dt.Rows.Add("Cả năm", tongPhieu, tongTien.ToString("N0"));

        dgvTheoThang.DataSource = dt;
    }

    //tinh tren tat ca dang ky, khong loc theo nam
    private void TaiThongKeTheoKhoa()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Khóa học");
        dt.Columns.Add("Số lớp");
        dt.Columns.Add("Lượt đăng ký");
        dt.Columns.Add("Đã thu");
        dt.Columns.Add("Còn nợ");

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT kh.TenKhoaHoc,
                       COUNT(DISTINCT lh.MaLop) AS SoLop,
                       COUNT(dk.MaDangKy) AS SoDangKy,
                       IFNULL(SUM(dk.DaDong), 0) AS DaThu,
                       IFNULL(SUM(dk.ConNo), 0) AS ConNo
                FROM KhoaHoc kh
                LEFT JOIN LopHoc lh ON lh.MaKhoaHoc = kh.MaKhoaHoc
                LEFT JOIN DangKyHoc dk ON dk.MaLop = lh.MaLop
                GROUP BY kh.MaKhoaHoc, kh.TenKhoaHoc";

            using (var cmd = new SqliteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    dt.Rows.Add(
                        reader["TenKhoaHoc"].ToString(),
                        reader["SoLop"].ToString(),
                        reader["SoDangKy"].ToString(),
                        Convert.ToDouble(reader["DaThu"]).ToString("N0"),
                        Convert.ToDouble(reader["ConNo"]).ToString("N0")
                    );
                }
            }
        }

        dgvTheoKhoa.DataSource = dt;
    }

    private void cboNam_SelectedIndexChanged(object sender, EventArgs e)
    {
        TaiBaoCao();
    }

    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        TaiBaoCao();
    }

    //ghi ca 3 phan cua bao cao vao 1 file csv
    private void btnXuatExcel_Click(object sender, EventArgs e)
    {
        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Filter = "Excel CSV (*.csv)|*.csv";
            sfd.FileName = "BaoCaoThongKe_" + cboNam.Text + ".csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("BÁO CÁO THỐNG KÊ NĂM " + cboNam.Text);
                sb.AppendLine($"\"{lblTongHV.Text}\"");
                sb.AppendLine($"\"{lblLopDangMo.Text}\"");
                sb.AppendLine($"\"{lblDoanhThu.Text}\"");
                sb.AppendLine($"\"{lblCongNo.Text}\"");
                sb.AppendLine($"\"{lblTiLeCap.Text}\"");
                sb.AppendLine();

                sb.AppendLine("DOANH THU THEO THÁNG");
                sb.AppendLine("Tháng,Số phiếu thu,Doanh thu");
                foreach (DataGridViewRow row in dgvTheoThang.Rows)
                {
                    sb.AppendLine($"\"{row.Cells[0].Value}\",\"{row.Cells[1].Value}\",\"{row.Cells[2].Value}\"");
                }
                sb.AppendLine();

                sb.AppendLine("THỐNG KÊ THEO KHÓA HỌC");
                sb.AppendLine("Khóa học,Số lớp,Lượt đăng ký,Đã thu,Còn nợ");
                foreach (DataGridViewRow row in dgvTheoKhoa.Rows)
                {
                    sb.AppendLine($"\"{row.Cells[0].Value}\",\"{row.Cells[1].Value}\",\"{row.Cells[2].Value}\",\"{row.Cells[3].Value}\",\"{row.Cells[4].Value}\"");
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Xuất báo cáo thành công!", "Thông báo");
            }
        }
    }

    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}