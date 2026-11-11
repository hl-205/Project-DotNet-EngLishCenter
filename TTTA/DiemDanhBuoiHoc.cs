using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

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
}