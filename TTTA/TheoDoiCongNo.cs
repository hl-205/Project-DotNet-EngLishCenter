using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA;

    public partial class TheoDoiCongNo : Form
    {
        public TheoDoiCongNo()
        {
            InitializeComponent();
            KhoiTaoBoLoc();
            TaiDanhSachCongNo();
            
            //gan event cho btn loc va bo loc
            btnLoc.Click += btnLoc_Click;
            btnBoLoc.Click += btnBoLoc_Click;
        }
        
        //lay danh sach lop hoc, tinh trang vao combobox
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

            cboTinhTrang.Items.Clear();
            cboTinhTrang.Items.Add("Còn nợ học phí");
            cboTinhTrang.Items.Add("Tất cả hồ sơ");
            cboTinhTrang.Items.Add("Đã đóng đủ");
            cboTinhTrang.SelectedIndex = 0;
        }
        
        //lay du lieu tu sqlite do vao bang datagridview
        private void TaiDanhSachCongNo()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Mã ĐK");
            dt.Columns.Add("Tên học viên"); 
            dt.Columns.Add("Số điện thoại");
            dt.Columns.Add("Tên lớp học");
            dt.Columns.Add("Tổng phải đóng");
            dt.Columns.Add("Đã đóng");
            dt.Columns.Add("Còn nợ");
            dt.Columns.Add("Trạng thái");

            double tongDuThu = 0;
            double tongDaThu = 0;
            double tongConNo = 0;

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"
                    SELECT dk.MaDangKy, hv.HoTenHV, hv.SoDienThoai, lh.TenLop,
                        dk.HocPhiPhaiDong, dk.DaDong, dk.ConNo, dk.TrangThaiDong
                    FROM DangKyHoc dk
                    JOIN HocVien hv ON dk.MaHV = hv.MaHV
                    JOIN LopHoc lh ON dk.MaLop = lh.MaLop
                    WHERE 1=1";
                
                //loc theo tinh trang no
                if (cboTinhTrang.SelectedIndex == 0)
                    sql += " AND dk.ConNo > 0";
                else if (cboTinhTrang.SelectedIndex == 2)
                    sql += " AND dk.ConNo = 0";

                //loc theo lop hoc
                if (cboLopHoc.SelectedIndex > 0)
                    sql += $" AND lh.TenLop = '{cboLopHoc.Text}'";

                //tim theo ten hoc hoac adt
                if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                {
                    string tuKhoa = txtTimKiem.Text.Trim();
                    sql += $" AND (hv.HoTenHV LIKE '%{tuKhoa}%' OR hv.SoDienThoai LIKE '%{tuKhoa}%')";
                }

                using (var cmd = new SqliteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        double phaiDong = Convert.ToDouble(reader["HocPhiPhaiDong"]);
                        double daDong = Convert.ToDouble(reader["DaDong"]);
                        double conNo = Convert.ToDouble(reader["ConNo"]);

                        tongDuThu += phaiDong;
                        tongDaThu += daDong;
                        tongConNo += conNo;

                        dt.Rows.Add(
                            "DK-" + reader["MaDangKy"].ToString(),
                            reader["HoTenHV"].ToString(),
                            reader["SoDienThoai"].ToString(),
                            reader["TenLop"].ToString(),
                            phaiDong.ToString("N0"),
                            daDong.ToString("N0"),
                            conNo.ToString("N0"),
                            reader["TrangThaiDong"].ToString()
                        );
                    }
                }
            }

            dgvDanhSachCongNo.DataSource = dt;

            lblTongDuThu.Text = $"Tổng học phí dự thu: {tongDuThu:N0} đ";
            lblTongDaThu.Text = $"Tổng tiền đã thu: {tongDaThu:N0} đ";
            lblTongConNo.Text = $"Tổng công nợ còn lại: {tongConNo:N0} đ";
        }
        
        //nhan btn loc danh sach
        private void btnLoc_Click(object sender, EventArgs e)
        {
            TaiDanhSachCongNo();
        }

        //nhan btn bo loc thi dua ve mac dinh ban dau
        private void btnBoLoc_Click(object sender, EventArgs e)
        {
            cboLopHoc.SelectedIndex = 0;
            cboTinhTrang.SelectedIndex = 0;
            txtTimKiem.Clear();
            TaiDanhSachCongNo();
        }
    }
