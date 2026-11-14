using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace TTTA;

public partial class QuanLyLopHoc : Form
{
    private int maLopDangChon = 0;
    
    public QuanLyLopHoc()
    {
        InitializeComponent();
        NapDanhMucComboBox();
    }
    
    //lay du lieu khoa hoc, phong hoc, giao vien va ca hoc 
    private void NapDanhMucComboBox()
    {
        using (var conn = DatabaseHelper.GetConnection())
        {
            conn.Open();

            //them ds khoa hoc
            DataTable dtKhoa = new DataTable();
            dtKhoa.Columns.Add("MaKhoaHoc", typeof(int));
            dtKhoa.Columns.Add("TenKhoaHoc", typeof(string));
            using (var cmd = new SqliteCommand("SELECT MaKhoaHoc, TenKhoaHoc FROM KhoaHoc", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dtKhoa.Rows.Add(Convert.ToInt32(r["MaKhoaHoc"]), r["TenKhoaHoc"].ToString());
                }
            }
            cboKhoaHoc.DataSource = dtKhoa;
            cboKhoaHoc.DisplayMember = "TenKhoaHoc";
            cboKhoaHoc.ValueMember = "MaKhoaHoc";

            //them ds phong hoc
            DataTable dtPhong = new DataTable();
            dtPhong.Columns.Add("MaPhong", typeof(int));
            dtPhong.Columns.Add("TenPhong", typeof(string));
            using (var cmd = new SqliteCommand("SELECT MaPhong, TenPhong FROM PhongHoc", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dtPhong.Rows.Add(Convert.ToInt32(r["MaPhong"]), r["TenPhong"].ToString());
                }
            }
            cboPhongHoc.DataSource = dtPhong;
            cboPhongHoc.DisplayMember = "TenPhong";
            cboPhongHoc.ValueMember = "MaPhong";

            //them ds giang vien
            DataTable dtGV = new DataTable();
            dtGV.Columns.Add("MaGV", typeof(int));
            dtGV.Columns.Add("HoTenGV", typeof(string));
            using (var cmd = new SqliteCommand("SELECT MaGV, HoTenGV FROM GiaoVien", conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    dtGV.Rows.Add(Convert.ToInt32(r["MaGV"]), r["HoTenGV"].ToString());
                }
            }
            cboGiaoVien.DataSource = dtGV;
            cboGiaoVien.DisplayMember = "HoTenGV";
            cboGiaoVien.ValueMember = "MaGV";
        }

        //them thu, ca hoc va trang thai
        cboThuHoc.Items.Clear();
        cboThuHoc.Items.Add("T2-T4-T6");
        cboThuHoc.Items.Add("T3-T5-T7");
        cboThuHoc.Items.Add("T7-CN");
        cboThuHoc.SelectedIndex = 0;

        cboCaHoc.Items.Clear();
        cboCaHoc.Items.Add("Ca 1 (18:00-19:30)");
        cboCaHoc.Items.Add("Ca 2 (19:30-21:00)");
        cboCaHoc.Items.Add("Ca sang (08:30-10:00)");
        cboCaHoc.SelectedIndex = 0;

        cboTrangThai.Items.Clear();
        cboTrangThai.Items.Add("Dang mo");
        cboTrangThai.Items.Add("Dang hoc");
        cboTrangThai.Items.Add("Da ket thuc");
        cboTrangThai.SelectedIndex = 0;
    }
}