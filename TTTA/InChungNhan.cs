using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class InChungNhan : Form
{
    private int maKQDangChon = 0;

    public InChungNhan()
    {
        InitializeComponent();
        NapDanhSachLop();
        TaiDanhSachDaCap();

        dgvDaCap.CellClick += dgvDaCap_CellClick;
        btnTim.Click += btnTim_Click;
        btnXuatChungNhan.Click += btnXuatChungNhan_Click;
        btnDong.Click += btnDong_Click;
        this.Shown += InChungNhan_Shown;
        this.Resize += InChungNhan_Resize;
    }

    //dong dau la tat ca lop, ma lop = 0
    private void NapDanhSachLop()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("MaLop", typeof(int));
        dt.Columns.Add("TenLop", typeof(string));
        dt.Rows.Add(0, "Tất cả lớp");

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            using (var cmd = new SqliteCommand("SELECT MaLop, TenLop FROM LopHoc", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dt.Rows.Add(Convert.ToInt32(r["MaLop"]), r["TenLop"].ToString());
                }
            }
        }

        cboLopHoc.DataSource = dt;
        cboLopHoc.DisplayMember = "TenLop";
        cboLopHoc.ValueMember = "MaLop";
    }

    //chi lay hoc vien da duoc duyet cap chung nhan
    private void TaiDanhSachDaCap()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Số CN");
        dt.Columns.Add("Học viên");
        dt.Columns.Add("Lớp học");
        dt.Columns.Add("ĐTB");
        dt.Columns.Add("Xếp loại");
        dt.Columns.Add("Ngày cấp");

        int maLop = Convert.ToInt32(cboLopHoc.SelectedValue);

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT kq.MaKetQua, hv.HoTenHV, lh.TenLop, kq.DiemTrungBinh, kq.XepLoai, kq.NgayCapChungNhan
                FROM KetQuaHocTap kq
                JOIN HocVien hv ON kq.MaHV = hv.MaHV
                JOIN LopHoc lh ON kq.MaLop = lh.MaLop
                WHERE kq.DuDieuKienCapChungNhan = 1";

            if (maLop > 0)
                sql += " AND kq.MaLop = @maLop";
            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                sql += " AND hv.HoTenHV LIKE @tuKhoa";
            sql += " ORDER BY kq.NgayCapChungNhan DESC";

            using var cmd = new SqliteCommand(sql, conn);
            if (maLop > 0)
                cmd.Parameters.AddWithValue("@maLop", maLop);
            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                cmd.Parameters.AddWithValue("@tuKhoa", "%" + txtTimKiem.Text.Trim() + "%");
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    dt.Rows.Add(
                        "CN-" + Convert.ToInt32(reader["MaKetQua"]).ToString("D4"),
                        reader["HoTenHV"].ToString(),
                        reader["TenLop"].ToString(),
                        Convert.ToDouble(reader["DiemTrungBinh"]).ToString("0.0", CultureInfo.InvariantCulture),
                        reader["XepLoai"].ToString(),
                        reader["NgayCapChungNhan"].ToString()
                    );
                }
            }
        }

        dgvDaCap.DataSource = dt;
        lblTong.Text = $"Có {dt.Rows.Count} chứng nhận";
    }

    //moi dong la 1 muc "ten muc: gia tri" de xuat csv giong ben bien lai
    private void HienThiChungNhan(int maKQ)
    {
        string sql = @"
            SELECT kq.MaKetQua, kq.DiemGiuaKy, kq.DiemCuoiKy, kq.DiemTrungBinh, kq.XepLoai, kq.NgayCapChungNhan,
                   hv.HoTenHV, hv.NgaySinh, lh.TenLop, kh.TenKhoaHoc, kh.SoBuoiHoc
            FROM KetQuaHocTap kq
            JOIN HocVien hv ON kq.MaHV = hv.MaHV
            JOIN LopHoc lh ON kq.MaLop = lh.MaLop
            JOIN KhoaHoc kh ON lh.MaKhoaHoc = kh.MaKhoaHoc
            WHERE kq.MaKetQua = @ma";

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ma", maKQ);
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return;

                    string noiDung = "";
                    noiDung += "TRUNG TÂM TIẾNG ANH" + "\r\n";
                    noiDung += "GIẤY CHỨNG NHẬN HOÀN THÀNH KHÓA HỌC" + "\r\n";
                    noiDung += "\r\n";
                    noiDung += "Số chứng nhận: CN-" + Convert.ToInt32(reader["MaKetQua"]).ToString("D4") + "\r\n";
                    noiDung += "Chứng nhận học viên: " + reader["HoTenHV"] + "\r\n";
                    noiDung += "Ngày sinh: " + reader["NgaySinh"] + "\r\n";
                    noiDung += "Đã hoàn thành khóa học: " + reader["TenKhoaHoc"] + "\r\n";
                    noiDung += "Lớp: " + reader["TenLop"] + "\r\n";
                    noiDung += "Số buổi học: " + reader["SoBuoiHoc"] + "\r\n";
                    noiDung += "Điểm giữa kỳ: " + Convert.ToDouble(reader["DiemGiuaKy"]).ToString("0.0", CultureInfo.InvariantCulture) + "\r\n";
                    noiDung += "Điểm cuối kỳ: " + Convert.ToDouble(reader["DiemCuoiKy"]).ToString("0.0", CultureInfo.InvariantCulture) + "\r\n";
                    noiDung += "Điểm trung bình: " + Convert.ToDouble(reader["DiemTrungBinh"]).ToString("0.0", CultureInfo.InvariantCulture) + "\r\n";
                    noiDung += "Xếp loại: " + reader["XepLoai"] + "\r\n";
                    noiDung += "Ngày cấp: " + reader["NgayCapChungNhan"];

                    txtNoiDung.Text = noiDung;
                    maKQDangChon = maKQ;
                }
            }
        }
    }

    private void dgvDaCap_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        string soCN = dgvDaCap.Rows[e.RowIndex].Cells["Số CN"].Value.ToString().Replace("CN-", "");
        HienThiChungNhan(Convert.ToInt32(soCN));
    }

    private void btnTim_Click(object sender, EventArgs e)
    {
        TaiDanhSachDaCap();
    }

    //xuat chung nhan dang xem ra file csv
    private void btnXuatChungNhan_Click(object sender, EventArgs e)
    {
        if (maKQDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn chứng nhận cần xuất ở bảng bên trái!", "Thông báo");
            return;
        }

        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Filter = "Excel CSV (*.csv)|*.csv";
            sfd.FileName = "ChungNhan_CN" + maKQDangChon.ToString("D4") + ".csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("GIẤY CHỨNG NHẬN HOÀN THÀNH KHÓA HỌC - TRUNG TÂM TIẾNG ANH");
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
                MessageBox.Show("Xuất chứng nhận thành công!", "Thông báo");
            }
        }
    }

    //mo form chua chon gi thi khong to dong nao
    private void InChungNhan_Shown(object sender, EventArgs e)
    {
        dgvDaCap.ClearSelection();
    }

    //phong to form thi chia deu 2 khung trai phai
    private void InChungNhan_Resize(object sender, EventArgs e)
    {
        int nuaRong = (this.ClientSize.Width - 45) / 2;
        grpDanhSach.Width = nuaRong;
        grpChungNhan.Left = grpDanhSach.Right + 15;
        grpChungNhan.Width = nuaRong;
        btnXuatChungNhan.Left = grpChungNhan.Left;
    }

    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}