using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using System.IO;
using System.Text;

namespace TTTA;

public partial class BienLaiHocPhi : Form
{
    private int maPTDangChon = 0;
    
    public BienLaiHocPhi()
    {
        InitializeComponent();
        TaiDanhSachPhieuThu();

        dgvPhieuThu.CellClick += dgvPhieuThu_CellClick;
        btnTim.Click += btnTim_Click;
        btnXuatBienLai.Click += btnXuatBienLai_Click;
        btnDong.Click += btnDong_Click;
        this.Shown += BienLaiHocPhi_Shown;
        this.Resize += BienLaiHocPhi_Resize;
    }
    
    //mo tu form thu hoc phi thi hien san bien lai cua phieu do
    public BienLaiHocPhi(int maPhieuThu) : this()
    {
        HienThiBienLai(maPhieuThu);
    }
    
    //load tat ca phieu thu, phieu moi nhat len dau
    private void TaiDanhSachPhieuThu()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Mã PT");
        dt.Columns.Add("Học viên");
        dt.Columns.Add("Lớp học");
        dt.Columns.Add("Đợt");
        dt.Columns.Add("Ngày thu");
        dt.Columns.Add("Số tiền");
        dt.Columns.Add("Hình thức");
        dt.Columns.Add("Người thu");

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT pt.MaPhieuThu, hv.HoTenHV, lh.TenLop, pt.DotDong, pt.NgayThu,
                       pt.SoTienThu, pt.HinhThucThanhToan, pt.NguoiThu
                FROM PhieuThuHocPhi pt
                JOIN DangKyHoc dk ON pt.MaDangKy = dk.MaDangKy
                JOIN HocVien hv ON dk.MaHV = hv.MaHV
                JOIN LopHoc lh ON dk.MaLop = lh.MaLop
                WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                sql += " AND (hv.HoTenHV LIKE @tuKhoa OR hv.SoDienThoai LIKE @tuKhoa)";
            sql += " ORDER BY pt.MaPhieuThu DESC";

            using var cmd = new SqliteCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                cmd.Parameters.AddWithValue("@tuKhoa", "%" + txtTimKiem.Text.Trim() + "%");
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    dt.Rows.Add(
                        "PT-" + reader["MaPhieuThu"].ToString(),
                        reader["HoTenHV"].ToString(),
                        reader["TenLop"].ToString(),
                        reader["DotDong"].ToString(),
                        reader["NgayThu"].ToString(),
                        Convert.ToDouble(reader["SoTienThu"]).ToString("N0"),
                        reader["HinhThucThanhToan"].ToString(),
                        reader["NguoiThu"].ToString()
                    );
                }
            }
        }

        dgvPhieuThu.DataSource = dt;
    }

    //lay thong tin phieu thu va hien noi dung bien lai
    private void HienThiBienLai(int maPT)
    {
        string sql = @"
            SELECT pt.MaPhieuThu, pt.DotDong, pt.NgayThu, pt.SoTienThu, pt.HinhThucThanhToan, pt.NguoiThu, pt.GhiChu,
                   hv.HoTenHV, hv.SoDienThoai, lh.TenLop, kh.TenKhoaHoc, dk.MaDangKy, dk.HocPhiPhaiDong,
                   (SELECT SUM(SoTienThu) FROM PhieuThuHocPhi
                    WHERE MaDangKy = pt.MaDangKy AND DotDong <= pt.DotDong) AS DaDongLuyKe
            FROM PhieuThuHocPhi pt
            JOIN DangKyHoc dk ON pt.MaDangKy = dk.MaDangKy
            JOIN HocVien hv ON dk.MaHV = hv.MaHV
            JOIN LopHoc lh ON dk.MaLop = lh.MaLop
            JOIN KhoaHoc kh ON lh.MaKhoaHoc = kh.MaKhoaHoc
            WHERE pt.MaPhieuThu = @ma";

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ma", maPT);
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return;

                    double soTien = Convert.ToDouble(reader["SoTienThu"]);
                    double phaiDong = Convert.ToDouble(reader["HocPhiPhaiDong"]);
                    double daDong = Convert.ToDouble(reader["DaDongLuyKe"]);

                    //moi dong la 1 muc "ten muc: gia tri" de xuat csv cho de
                    string noiDung = "";
                    noiDung += "Số biên lai: BL-" + reader["MaPhieuThu"] + "\r\n";
                    noiDung += "Ngày thu: " + reader["NgayThu"] + "\r\n";
                    noiDung += "Học viên: " + reader["HoTenHV"] + "\r\n";
                    noiDung += "Số điện thoại: " + reader["SoDienThoai"] + "\r\n";
                    noiDung += "Khóa học: " + reader["TenKhoaHoc"] + "\r\n";
                    noiDung += "Lớp học: " + reader["TenLop"] + "\r\n";
                    noiDung += "Mã đăng ký: DK-" + reader["MaDangKy"] + "\r\n";
                    noiDung += "Đợt đóng: " + reader["DotDong"] + "\r\n";
                    noiDung += "Số tiền thu: " + soTien.ToString("N0") + " đ" + "\r\n";
                    noiDung += "Hình thức thanh toán: " + reader["HinhThucThanhToan"] + "\r\n";
                    noiDung += "Tổng học phí phải đóng: " + phaiDong.ToString("N0") + " đ" + "\r\n";
                    noiDung += "Đã đóng tính đến phiếu này: " + daDong.ToString("N0") + " đ" + "\r\n";
                    noiDung += "Còn lại: " + (phaiDong - daDong).ToString("N0") + " đ" + "\r\n";
                    noiDung += "Người thu: " + reader["NguoiThu"] + "\r\n";
                    noiDung += "Ghi chú: " + reader["GhiChu"];

                    txtNoiDung.Text = noiDung;
                    maPTDangChon = maPT;
                }
            }
        }
    }

    private void dgvPhieuThu_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow row = dgvPhieuThu.Rows[e.RowIndex];
        string maPT = row.Cells["Mã PT"].Value.ToString().Replace("PT-", "");
        HienThiBienLai(Convert.ToInt32(maPT));
    }

    private void btnTim_Click(object sender, EventArgs e)
    {
        TaiDanhSachPhieuThu();
    }
    
    //to lai dung dong cua phieu dang xem
    private void BienLaiHocPhi_Shown(object sender, EventArgs e)
    {
        if (maPTDangChon == 0)
        {
            dgvPhieuThu.ClearSelection();
            return;
        }

        foreach (DataGridViewRow row in dgvPhieuThu.Rows)
        {
            if (row.Cells["Mã PT"].Value.ToString() == "PT-" + maPTDangChon)
            {
                dgvPhieuThu.CurrentCell = row.Cells[0];
                return;
            }
        }
    }

    //chia deu 2 khung 
    private void BienLaiHocPhi_Resize(object sender, EventArgs e)
    {
        int nuaRong = (this.ClientSize.Width - 45) / 2;
        grpPhieuThu.Width = nuaRong;
        grpBienLai.Left = grpPhieuThu.Right + 15;
        grpBienLai.Width = nuaRong;
        btnXuatBienLai.Left = grpBienLai.Left;
    }
    
    //xuat bien lai dang xem ra file csv, moi dong la 1 muc
    private void btnXuatBienLai_Click(object sender, EventArgs e)
    {
        if (maPTDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn phiếu thu cần xuất biên lai!", "Thông báo");
            return;
        }

        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Filter = "Excel CSV (*.csv)|*.csv";
            sfd.FileName = "BienLai_PT" + maPTDangChon + ".csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("BIÊN LAI THU HỌC PHÍ - TRUNG TÂM TIẾNG ANH");
                sb.AppendLine("Nội dung,Giá trị");

                foreach (string dong in txtNoiDung.Lines)
                {
                    int viTri = dong.IndexOf(": ");
                    if (viTri < 0) continue;

                    string ten = dong.Substring(0, viTri);
                    string giaTri = dong.Substring(viTri + 2);
                    sb.AppendLine($"\"{ten}\",\"{giaTri}\"");
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Xuất biên lai thành công!", "Thông báo");
            }
        }
    }
    
    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}