using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class ChinhSachUuDai : Form
{
    private int maUuDaiDangChon = 0;
    
    public ChinhSachUuDai()
    {
        InitializeComponent();
        KhoiTaoDoiTuong();
        TaiDanhSachUuDai();

        dgvUuDai.CellClick += dgvUuDai_CellClick;
        
        btnThem.Click += btnThem_Click;
        
        btnSua.Click += btnSua_Click;
        btnXoa.Click += btnXoa_Click;
        
        btnLamMoi.Click += btnLamMoi_Click;
        btnTim.Click += btnTim_Click;
        btnXuatExcel.Click += btnXuatExcel_Click;
        btnDong.Click += btnDong_Click;
    }
    
    //khoi tao ds doi tuong ap dung uu dai
    private void KhoiTaoDoiTuong()
    {
        cboDoiTuong.Items.Clear();
        cboDoiTuong.Items.Add("Tất cả học viên");
        cboDoiTuong.Items.Add("Học viên cũ");
        cboDoiTuong.Items.Add("Học viên mới");
        cboDoiTuong.Items.Add("Đăng ký theo nhóm");
        cboDoiTuong.SelectedIndex = 0;
    }

    //tai ds chinh sach uu dai tu database
    private void TaiDanhSachUuDai()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Mã ưu đãi");
        dt.Columns.Add("Tên chương trình ưu đãi");
        dt.Columns.Add("Mức giảm (%)");
        dt.Columns.Add("Ghi chú / Điều kiện");
        dt.Columns.Add("Trạng thái");

        int tong = 0;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = "SELECT MaUuDai, TenUuDai, PhanTramGiam, GhiChu, TrangThai FROM ChinhSachUuDai WHERE 1=1";

            if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                sql += " AND (TenUuDai LIKE @tuKhoa OR GhiChu LIKE @tuKhoa)";
            }

            using (var cmd = new SqliteCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                {
                    cmd.Parameters.AddWithValue("@tuKhoa", "%" + txtTimKiem.Text.Trim() + "%");
                }

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tong++;
                        dt.Rows.Add(
                            "UD-" + reader["MaUuDai"].ToString(),
                            reader["TenUuDai"].ToString(),
                            reader["PhanTramGiam"].ToString(),
                            reader["GhiChu"].ToString(),
                            Convert.ToInt32(reader["TrangThai"]) == 1 ? "Đang áp dụng" : "Ngừng áp dụng"
                        );
                    }
                }
            }
        }

        dgvUuDai.DataSource = dt;
        lblTongUuDai.Text = $"Tổng: {tong} chính sách";
    }

    //xuat thong tin len cac o phia tren khi chon 1 dong trong table
    private void dgvUuDai_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvUuDai.CurrentRow == null) return;

        DataGridViewRow row = dgvUuDai.CurrentRow;
        string maText = row.Cells["Mã ưu đãi"].Value?.ToString() ?? "";
        if (string.IsNullOrEmpty(maText)) return;

        maUuDaiDangChon = Convert.ToInt32(maText.Replace("UD-", ""));
        txtTenUuDai.Text = row.Cells["Tên chương trình ưu đãi"].Value?.ToString() ?? "";

        if (decimal.TryParse(row.Cells["Mức giảm (%)"].Value?.ToString(), out decimal mucGiam))
        {
            numPhanTramGiam.Value = mucGiam;
        }

        txtDieuKien.Text = row.Cells["Ghi chú / Điều kiện"].Value?.ToString() ?? "";
        chkDangApDung.Checked = row.Cells["Trạng thái"].Value?.ToString() == "Đang áp dụng";
    }
    
    //them uu dai moi
    private void btnThem_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTenUuDai.Text))
        {
            MessageBox.Show("Vui lòng nhập tên chương trình ưu đãi!", "Thông báo");
            return;
        }

        string ghiChu = string.IsNullOrWhiteSpace(txtDieuKien.Text)
            ? cboDoiTuong.Text
            : txtDieuKien.Text.Trim();

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                INSERT INTO ChinhSachUuDai (TenUuDai, PhanTramGiam, GhiChu, TrangThai)
                VALUES (@ten, @phanTram, @ghiChu, @trangThai)";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ten", txtTenUuDai.Text.Trim());
                cmd.Parameters.AddWithValue("@phanTram", (double)numPhanTramGiam.Value);
                cmd.Parameters.AddWithValue("@ghiChu", ghiChu);
                cmd.Parameters.AddWithValue("@trangThai", chkDangApDung.Checked ? 1 : 0);

                cmd.ExecuteNonQuery();
            }
        }

        TaiDanhSachUuDai();
        MessageBox.Show("Thêm chính sách ưu đãi mới thành công!", "Thông báo");
    }
    
    //cap nhat chinh sach uu dai dang chon
    private void btnSua_Click(object sender, EventArgs e)
    {
        if (maUuDaiDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn một chính sách ưu đãi dưới bảng để cập nhật!", "Thông báo");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtTenUuDai.Text))
        {
            MessageBox.Show("Tên chương trình ưu đãi không được để trống!", "Thông báo");
            return;
        }

        string ghiChu = string.IsNullOrWhiteSpace(txtDieuKien.Text)
            ? cboDoiTuong.Text
            : txtDieuKien.Text.Trim();

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                UPDATE ChinhSachUuDai
                SET TenUuDai = @ten, PhanTramGiam = @phanTram, GhiChu = @ghiChu, TrangThai = @trangThai
                WHERE MaUuDai = @ma";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ten", txtTenUuDai.Text.Trim());
                cmd.Parameters.AddWithValue("@phanTram", (double)numPhanTramGiam.Value);
                cmd.Parameters.AddWithValue("@ghiChu", ghiChu);
                cmd.Parameters.AddWithValue("@trangThai", chkDangApDung.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("@ma", maUuDaiDangChon);

                cmd.ExecuteNonQuery();
            }
        }

        TaiDanhSachUuDai();
        MessageBox.Show("Đã cập nhật chính sách ưu đãi thành công!", "Thông báo");
    }

    //xoa chinh sach uu dai (neu da ap dung trong DangKyHoc thi khong dc xoa)
    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (maUuDaiDangChon == 0)
        {
            MessageBox.Show("Vui lòng chọn chính sách ưu đãi cần xóa dưới bảng!", "Thông báo");
            return;
        }

        DialogResult xacNhan = MessageBox.Show("Bạn có chắc muốn xóa chính sách ưu đãi này?", "Xác nhận xóa",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (xacNhan != DialogResult.Yes) return;

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            //kiem tra xem ma uu dai da duoc su dung khi dang ky hoc chua
            string sqlCheck = "SELECT COUNT(*) FROM DangKyHoc WHERE MaUuDai = @ma";
            using (var cmdCheck = new SqliteCommand(sqlCheck, conn))
            {
                cmdCheck.Parameters.AddWithValue("@ma", maUuDaiDangChon);
                long dangSuDung = (long)cmdCheck.ExecuteScalar();
                if (dangSuDung > 0)
                {
                    MessageBox.Show("Chính sách ưu đãi này đã được áp dụng cho học viên đăng ký, không thể xóa!", "Cảnh báo");
                    return;
                }
            }

            string sqlDel = "DELETE FROM ChinhSachUuDai WHERE MaUuDai = @ma";
            using (var cmdDel = new SqliteCommand(sqlDel, conn))
            {
                cmdDel.Parameters.AddWithValue("@ma", maUuDaiDangChon);
                cmdDel.ExecuteNonQuery();
            }
        }

        maUuDaiDangChon = 0;
        txtTenUuDai.Clear();
        txtDieuKien.Clear();
        TaiDanhSachUuDai();
        MessageBox.Show("Đã xóa chính sách ưu đãi thành công!", "Thông báo");
    }
    
    //refresh o nhap
    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        maUuDaiDangChon = 0;
        txtTenUuDai.Clear();
        txtDieuKien.Clear();
        txtTimKiem.Clear();
        numPhanTramGiam.Value = 10;
        cboDoiTuong.SelectedIndex = 0;
        chkDangApDung.Checked = true;

        TaiDanhSachUuDai();
    }

    //thao tac btn tim kiem theo ten hoac dieu kien uu dai
    private void btnTim_Click(object sender, EventArgs e)
    {
        TaiDanhSachUuDai();
    }

    private void btnXuatExcel_Click(object sender, EventArgs e)
    {
        if (dgvUuDai.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu ưu đãi để xuất!", "Thông báo");
            return;
        }

        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Filter = "Excel CSV (*.csv)|*.csv";
            sfd.FileName = "DanhSachChinhSachUuDai.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Mã ưu đãi,Tên chương trình ưu đãi,Mức giảm (%),Ghi chú / Điều kiện, Trạng thái");

                foreach (DataGridViewRow row in dgvUuDai.Rows)
                {
                    string dong = $"\"{row.Cells[0].Value}\",\"{row.Cells[1].Value}\",\"{row.Cells[2].Value}\",\"{row.Cells[3].Value}\",\"{row.Cells[4].Value}\"";;
                    sb.AppendLine(dong);
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Đã xuất danh sách chính sách ưu đãi ra file Excel thành công!", "Thông báo");
            }
        }
    }

    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}