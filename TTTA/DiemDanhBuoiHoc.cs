using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using System.IO;
using System.Text;

namespace TTTA;

public partial class DiemDanhBuoiHoc : Form
{
    public DiemDanhBuoiHoc()
    {
        InitializeComponent();
        CauHinhBangDiemDanh();
        KhoiTaoDanhSachLop();
        TaiDanhSachDiemDanh();
        
        btnTaiDanhSach.Click += btnTaiDanhSach_Click;
        btnLamMoi.Click += btnLamMoi_Click;
        btnTatCaCoMat.Click += btnTatCaCoMat_Click;
        dgvDiemDanh.CurrentCellDirtyStateChanged += dgvDiemDanh_CurrentCellDirtyStateChanged;
        dgvDiemDanh.CellValueChanged += dgvDiemDanh_CellValueChanged;
        
        btnLuuDiemDanh.Click += btnLuuDiemDanh_Click;
        btnXuatExcel.Click += btnXuatExcel_Click;
        btnDong.Click += btnDong_Click;
    }
    
    //tao cot cho bang diem danh, cho phep chon trang thai va nhap ghi chu
    private void CauHinhBangDiemDanh()
    {
        dgvDiemDanh.Columns.Clear();

        dgvDiemDanh.Columns.Add("MaHV", "Mã HV");
        dgvDiemDanh.Columns["MaHV"].ReadOnly = true;
        dgvDiemDanh.Columns["MaHV"].FillWeight = 60;

        dgvDiemDanh.Columns.Add("HoTenHV", "Họ tên học viên");
        dgvDiemDanh.Columns["HoTenHV"].ReadOnly = true;
        dgvDiemDanh.Columns["HoTenHV"].FillWeight = 140;

        dgvDiemDanh.Columns.Add("SoDienThoai", "Số điện thoại");
        dgvDiemDanh.Columns["SoDienThoai"].ReadOnly = true;
        dgvDiemDanh.Columns["SoDienThoai"].FillWeight = 100;

        DataGridViewComboBoxColumn colTrangThai = new DataGridViewComboBoxColumn();
        colTrangThai.Name = "TrangThai";
        colTrangThai.HeaderText = "Trạng thái điểm danh";
        colTrangThai.Items.AddRange("Co mat", "Vang co phep", "Vang khong phep");
        colTrangThai.FillWeight = 120;
        colTrangThai.FlatStyle = FlatStyle.Flat;
        dgvDiemDanh.Columns.Add(colTrangThai);

        dgvDiemDanh.Columns.Add("GhiChu", "Ghi chú buổi học");
        dgvDiemDanh.Columns["GhiChu"].FillWeight = 150;
    }

    //lay ds lop hoc tu sqlite
    private void KhoiTaoDanhSachLop()
    {
        DataTable dtLop = new DataTable();
        dtLop.Columns.Add("MaLop", typeof(int));
        dtLop.Columns.Add("TenLop", typeof(string));

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = "SELECT MaLop, TenLop FROM LopHoc";
            using (var cmd = new SqliteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    dtLop.Rows.Add(
                        Convert.ToInt32(reader["MaLop"]),
                        reader["TenLop"].ToString()
                    );
                }
            }
        }

        cboLopHoc.DataSource = dtLop;
        cboLopHoc.DisplayMember = "TenLop";
        cboLopHoc.ValueMember = "MaLop";
    }

    //lay ds hoc vien cua lop va trang thai diem danh theo buoi
    private void TaiDanhSachDiemDanh()
    {
        if (cboLopHoc.SelectedValue == null) return;

        int maLop = Convert.ToInt32(cboLopHoc.SelectedValue);
        int buoiSo = (int)numBuoiSo.Value;

        dgvDiemDanh.Rows.Clear();

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string sql = @"
                SELECT hv.MaHV, hv.HoTenHV, hv.SoDienThoai,
                       dd.TrangThai, dd.GhiChu, dd.NgayDiemDanh
                FROM DangKyHoc dk
                JOIN HocVien hv ON dk.MaHV = hv.MaHV
                LEFT JOIN DiemDanh dd ON dd.MaLop = dk.MaLop 
                                     AND dd.MaHV = hv.MaHV 
                                     AND dd.BuoiSo = @buoiSo
                WHERE dk.MaLop = @maLop";

            using (var cmd = new SqliteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@maLop", maLop);
                cmd.Parameters.AddWithValue("@buoiSo", buoiSo);

                using (var reader = cmd.ExecuteReader())
                {
                    bool daCoNgay = false;
                    while (reader.Read())
                    {
                        string maHV = "HV-" + reader["MaHV"].ToString();
                        string hoTen = reader["HoTenHV"].ToString();
                        string sdt = reader["SoDienThoai"].ToString();

                        string trangThai = reader["TrangThai"] != DBNull.Value
                            ? reader["TrangThai"].ToString()
                            : "Co mat";

                        string ghiChu = reader["GhiChu"] != DBNull.Value
                            ? reader["GhiChu"].ToString()
                            : "";

                        if (reader["NgayDiemDanh"] != DBNull.Value)
                        {
                            if (DateTime.TryParse(reader["NgayDiemDanh"].ToString(), out DateTime ngayDD))
                            {
                                daCoNgay = true;
                                dtpNgayDiemDanh.Value = ngayDD;
                            }
                        }

                        dgvDiemDanh.Rows.Add(maHV, hoTen, sdt, trangThai, ghiChu);
                    }
                    if (!daCoNgay) dtpNgayDiemDanh.Value = DateTime.Now;
                }
            }
        }

        CapNhatThongKe();
    }

    //dem tong si so, so hoc vien co mat va vang mat
    private void CapNhatThongKe()
    {
        int tongSiSo = dgvDiemDanh.Rows.Count;
        int coMat = 0;
        int vangMat = 0;

        foreach (DataGridViewRow row in dgvDiemDanh.Rows)
        {
            string tt = row.Cells["TrangThai"].Value?.ToString() ?? "Co mat";
            if (tt == "Co mat")
                coMat++;
            else
                vangMat++;
        }

        lblSiSo.Text = $"Tổng sĩ số lớp: {tongSiSo} học viên";
        lblCoMat.Text = $"Có mặt: {coMat}";
        lblVangMat.Text = $"Vắng học: {vangMat}";
    }
    
    //thao tac btn tai danh sach theo lop va buoi hoc da chon
    private void btnTaiDanhSach_Click(object sender, EventArgs e)
    {
        TaiDanhSachDiemDanh();
    }

    //thao tac btn lam moi de quay ve lop dau tien va buoi so 1
    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        if (cboLopHoc.Items.Count > 0)
            cboLopHoc.SelectedIndex = 0;

        numBuoiSo.Value = 1;
        dtpNgayDiemDanh.Value = DateTime.Now;
        TaiDanhSachDiemDanh();
    }
    
    //danh dau tat ca hoc vien trong bang thanh Co mat
    private void btnTatCaCoMat_Click(object sender, EventArgs e)
    {
        foreach (DataGridViewRow row in dgvDiemDanh.Rows)
        {
            row.Cells["TrangThai"].Value = "Co mat";
        }
        CapNhatThongKe();
    }

    //ghi nhan ngay khi doi gia tri combobox 
    private void dgvDiemDanh_CurrentCellDirtyStateChanged(object sender, EventArgs e)
    {
        if (dgvDiemDanh.IsCurrentCellDirty)
        {
            dgvDiemDanh.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
    }

    //auto dem lai so luong co mat / vang hoc khi sua tren bang
    private void dgvDiemDanh_CellValueChanged(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvDiemDanh.Columns[e.ColumnIndex].Name == "TrangThai")
        {
            CapNhatThongKe();
        }
    }
    
    //luu trang thai diem danh cua hoc vien xuong database
    private void btnLuuDiemDanh_Click(object sender, EventArgs e)
    {
        if (cboLopHoc.SelectedValue == null || dgvDiemDanh.Rows.Count == 0)
        {
            MessageBox.Show("Không có danh sách học viên để lưu điểm danh!", "Thông báo");
            return;
        }

        int maLop = Convert.ToInt32(cboLopHoc.SelectedValue);
        int buoiSo = (int)numBuoiSo.Value;
        string ngayDD = dtpNgayDiemDanh.Value.ToString("yyyy-MM-dd");

        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            foreach (DataGridViewRow row in dgvDiemDanh.Rows)
            {
                string maHVText = row.Cells["MaHV"].Value?.ToString() ?? "";
                int maHV = Convert.ToInt32(maHVText.Replace("HV-", ""));
                string trangThai = row.Cells["TrangThai"].Value?.ToString() ?? "Co mat";
                string ghiChu = row.Cells["GhiChu"].Value?.ToString() ?? "";

                //kiem tra xem hoc vien nay da co diem danh o buoi nay chua
                string sqlCheck = @"
                    SELECT COUNT(*) FROM DiemDanh 
                    WHERE MaLop = @maLop AND MaHV = @maHV AND BuoiSo = @buoiSo";

                long tonTai = 0;
                using (var cmdCheck = new SqliteCommand(sqlCheck, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@maLop", maLop);
                    cmdCheck.Parameters.AddWithValue("@maHV", maHV);
                    cmdCheck.Parameters.AddWithValue("@buoiSo", buoiSo);
                    tonTai = (long)cmdCheck.ExecuteScalar();
                }

                if (tonTai > 0)
                {
                    string sqlUpdate = @"
                        UPDATE DiemDanh
                        SET NgayDiemDanh = @ngay, TrangThai = @tt, GhiChu = @gc
                        WHERE MaLop = @maLop AND MaHV = @maHV AND BuoiSo = @buoiSo";

                    using (var cmdUpdate = new SqliteCommand(sqlUpdate, conn))
                    {
                        cmdUpdate.Parameters.AddWithValue("@ngay", ngayDD);
                        cmdUpdate.Parameters.AddWithValue("@tt", trangThai);
                        cmdUpdate.Parameters.AddWithValue("@gc", ghiChu);
                        cmdUpdate.Parameters.AddWithValue("@maLop", maLop);
                        cmdUpdate.Parameters.AddWithValue("@maHV", maHV);
                        cmdUpdate.Parameters.AddWithValue("@buoiSo", buoiSo);
                        cmdUpdate.ExecuteNonQuery();
                    }
                }
                else
                {
                    string sqlInsert = @"
                        INSERT INTO DiemDanh (MaLop, MaHV, NgayDiemDanh, BuoiSo, TrangThai, DaNhacNho, GhiChu)
                        VALUES (@maLop, @maHV, @ngay, @buoiSo, @tt, 0, @gc)";

                    using (var cmdInsert = new SqliteCommand(sqlInsert, conn))
                    {
                        cmdInsert.Parameters.AddWithValue("@maLop", maLop);
                        cmdInsert.Parameters.AddWithValue("@maHV", maHV);
                        cmdInsert.Parameters.AddWithValue("@ngay", ngayDD);
                        cmdInsert.Parameters.AddWithValue("@buoiSo", buoiSo);
                        cmdInsert.Parameters.AddWithValue("@tt", trangThai);
                        cmdInsert.Parameters.AddWithValue("@gc", ghiChu);
                        cmdInsert.ExecuteNonQuery();
                    }
                }
            }
        }

        MessageBox.Show($"Đã lưu điểm danh Buổi số {buoiSo} của lớp {cboLopHoc.Text} thành công!", "Thông báo");
    }

    //xuat bang diem danh cua buoi hoc hien tai ra file csv
    private void btnXuatExcel_Click(object sender, EventArgs e)
    {
        if (dgvDiemDanh.Rows.Count == 0)
        {
            MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo");
            return;
        }

        using (SaveFileDialog sfd = new SaveFileDialog())
        {
            sfd.Filter = "Excel CSV (*.csv)|*.csv";
            sfd.FileName = $"DiemDanh_{cboLopHoc.Text}_Buoi{numBuoiSo.Value}.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"DANH SÁCH ĐIỂM DANH LỚP {cboLopHoc.Text} - BUỔI SỐ {numBuoiSo.Value}");
                sb.AppendLine($"Ngày điểm danh,\"{dtpNgayDiemDanh.Value:dd/MM/yyyy}\"");
                sb.AppendLine();
                sb.AppendLine("Mã HV,Họ tên học viên,Số điện thoại,Trạng thái điểm danh,Ghi chú buổi học");

                foreach (DataGridViewRow row in dgvDiemDanh.Rows)
                {
                    string dong = $"\"{row.Cells[0].Value}\",\"{row.Cells[1].Value}\",\"{row.Cells[2].Value}\",\"{row.Cells[3].Value}\",\"{row.Cells[4].Value}\"";
                    sb.AppendLine(dong);
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Xuất file điểm danh thành công!", "Thông báo");
            }
        }
    }

    //btn close
    private void btnDong_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}