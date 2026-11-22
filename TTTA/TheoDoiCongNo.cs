using System;
using System.Data;
using System.IO;
using System.Text;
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
            
            //gan event cac btn chuc nang
            btnLapPhieuThu.Click += btnLapPhieuThu_Click;
            btnInThongBao.Click += btnInThongBao_Click;
            btnXuatExcel.Click += btnXuatExcel_Click;
            btnDong.Click += btnDong_Click;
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
            cboTinhTrang.Items.Add("Tất cả hồ sơ");
            cboTinhTrang.Items.Add("Còn nợ học phí");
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
                if (cboTinhTrang.SelectedIndex == 1)
                    sql += " AND dk.ConNo > 0";
                else if (cboTinhTrang.SelectedIndex == 2)
                    sql += " AND dk.ConNo = 0";

                //loc theo lop hoc
                if (cboLopHoc.SelectedIndex > 0)
                    sql += " AND lh.TenLop = @tenLop";
                
                //tim theo ten hoc hoac adt
                if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                {
                    sql += " AND (hv.HoTenHV LIKE @tuKhoa OR hv.SoDienThoai LIKE @tuKhoa)";
                }

                using var cmd = new SqliteCommand(sql, conn);
                
                if (cboLopHoc.SelectedIndex > 0)
                    cmd.Parameters.AddWithValue("@tenLop", cboLopHoc.Text);
                if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                    cmd.Parameters.AddWithValue("@tuKhoa", "%" + txtTimKiem.Text.Trim() + "%");
                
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
        
        //btn lap phieu thu
        private void btnLapPhieuThu_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachCongNo.CurrentRow == null) return;

            string tenHV = dgvDanhSachCongNo.CurrentRow.Cells["Tên học viên"].Value.ToString();
            string conNo = dgvDanhSachCongNo.CurrentRow.Cells["Còn nợ"].Value.ToString();

            if (conNo == "0")
            {
                MessageBox.Show($"Học viên {tenHV} đã đóng đủ học phí, không cần lập thêm phiếu thu!", "Thông báo");
                return;
            }
            
            int maDK = Convert.ToInt32(dgvDanhSachCongNo.CurrentRow.Cells["Mã ĐK"].Value.ToString().Replace("DK-", ""));
            using (var frm = new ThuHocPhi(maDK))
            {
                frm.ShowDialog(this);
            }
            TaiDanhSachCongNo();
        }

        //btn in thong bao nhac no, xuat ra file .csv
        private void btnInThongBao_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachCongNo.CurrentRow == null) return;

            string maDK = dgvDanhSachCongNo.CurrentRow.Cells["Mã ĐK"].Value.ToString();
            string tenHV = dgvDanhSachCongNo.CurrentRow.Cells["Tên học viên"].Value.ToString();
            string sdt = dgvDanhSachCongNo.CurrentRow.Cells["Số điện thoại"].Value.ToString();
            string lop = dgvDanhSachCongNo.CurrentRow.Cells["Tên lớp học"].Value.ToString();
            string phaiDong = dgvDanhSachCongNo.CurrentRow.Cells["Tổng phải đóng"].Value.ToString();
            string daDong = dgvDanhSachCongNo.CurrentRow.Cells["Đã đóng"].Value.ToString();
            string conNo = dgvDanhSachCongNo.CurrentRow.Cells["Còn nợ"].Value.ToString();

            if (conNo == "0")
            {
                MessageBox.Show("Học viên này đã hoàn tất học phí, không có công nợ để in thông báo!", "Thông báo");
                return;
            }

            // string noiDung = $"--- PHIẾU BÁO CÔNG NỢ HỌC PHÍ ---\n\n" +
            //                  $"Mã hồ sơ: {maDK}\n" +
            //                  $"Họ tên học viên: {tenHV}\n" +
            //                  $"Lớp theo học: {lop}\n" +
            //                  $"Số tiền còn nợ: {conNo} VNĐ\n\n" +
            //                  $"Đề nghị học viên hoàn tất học phí đúng hạn quy định.";
            //
            // MessageBox.Show(noiDung, "Xem trước bản in thông báo nợ");
            
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel CSV (*.csv)|*.csv";
                sfd.FileName = $"ThongBaoNo_{maDK}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("PHIẾU THÔNG BÁO CÔNG NỢ HỌC PHÍ");
                    sb.AppendLine($"Ngày in thông báo,\"{DateTime.Now:dd/MM/yyyy HH:mm}\"");
                    sb.AppendLine();
                    sb.AppendLine("Mã ĐK,Họ tên học viên,Số điện thoại,Lớp theo học,Tổng phải đóng,Đã đóng,Số tiền còn nợ");
                    sb.AppendLine($"\"{maDK}\",\"{tenHV}\",\"{sdt}\",\"{lop}\",\"{phaiDong}\",\"{daDong}\",\"{conNo}\"");

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show($"Đã xuất phiếu thông báo nợ của học viên {tenHV} ra file Excel (.csv) thành công!", "Thông báo");
                }
            }
        }

        //xuat danh sach tren bang ra file csv mo bang excel
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachCongNo.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel CSV (*.csv)|*.csv";
                sfd.FileName = "DanhSachCongNo.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("Mã ĐK,Tên học viên,Số điện thoại,Tên lớp học,Tổng phải đóng,Đã đóng,Còn nợ,Trạng thái");

                    foreach (DataGridViewRow row in dgvDanhSachCongNo.Rows)
                    {
                        string dong = $"\"{row.Cells[0].Value}\",\"{row.Cells[1].Value}\",\"{row.Cells[2].Value}\",\"{row.Cells[3].Value}\",\"{row.Cells[4].Value}\",\"{row.Cells[5].Value}\",\"{row.Cells[6].Value}\",\"{row.Cells[7].Value}\"";
                        sb.AppendLine(dong);
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Xuất file thành công!", "Thông báo");
                }
            }
        }

        //dong cua so hien tai
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
