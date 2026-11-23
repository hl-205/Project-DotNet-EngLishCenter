using System.ComponentModel;

namespace TTTA;

partial class BaoCaoThongKe
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    private System.Windows.Forms.Label lblNam;
    private System.Windows.Forms.ComboBox cboNam;

    private System.Windows.Forms.GroupBox grpTongQuan;
    private System.Windows.Forms.Label lblTongHV;
    private System.Windows.Forms.Label lblLopDangMo;
    private System.Windows.Forms.Label lblDoanhThu;
    private System.Windows.Forms.Label lblCongNo;
    private System.Windows.Forms.Label lblTiLeCap;

    private System.Windows.Forms.GroupBox grpTheoThang;
    private System.Windows.Forms.DataGridView dgvTheoThang;
    private System.Windows.Forms.GroupBox grpTheoKhoa;
    private System.Windows.Forms.DataGridView dgvTheoKhoa;

    private System.Windows.Forms.Button btnLamMoi;
    private System.Windows.Forms.Button btnXuatExcel;
    private System.Windows.Forms.Button btnDong;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1180, 680);
        this.Text = "Báo cáo thống kê";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

        this.lblNam = new System.Windows.Forms.Label();
        this.cboNam = new System.Windows.Forms.ComboBox();

        this.grpTongQuan = new System.Windows.Forms.GroupBox();
        this.lblTongHV = new System.Windows.Forms.Label();
        this.lblLopDangMo = new System.Windows.Forms.Label();
        this.lblDoanhThu = new System.Windows.Forms.Label();
        this.lblCongNo = new System.Windows.Forms.Label();
        this.lblTiLeCap = new System.Windows.Forms.Label();

        this.grpTheoThang = new System.Windows.Forms.GroupBox();
        this.dgvTheoThang = new System.Windows.Forms.DataGridView();
        this.grpTheoKhoa = new System.Windows.Forms.GroupBox();
        this.dgvTheoKhoa = new System.Windows.Forms.DataGridView();

        this.btnLamMoi = new System.Windows.Forms.Button();
        this.btnXuatExcel = new System.Windows.Forms.Button();
        this.btnDong = new System.Windows.Forms.Button();

        this.lblNam.Text = "Năm báo cáo:";
        this.lblNam.Location = new System.Drawing.Point(15, 24);
        this.lblNam.AutoSize = true;

        this.cboNam.Location = new System.Drawing.Point(140, 20);
        this.cboNam.Size = new System.Drawing.Size(120, 28);
        this.cboNam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        //khung cac so lieu tong quan
        this.grpTongQuan.Text = "Tổng quan";
        this.grpTongQuan.Location = new System.Drawing.Point(15, 60);
        this.grpTongQuan.Size = new System.Drawing.Size(1150, 110);
        this.grpTongQuan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        this.lblTongHV.Text = "Tổng học viên: 0";
        this.lblTongHV.Location = new System.Drawing.Point(15, 35);
        this.lblTongHV.AutoSize = true;
        this.lblTongHV.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

        this.lblLopDangMo.Text = "Lớp đang mở: 0";
        this.lblLopDangMo.Location = new System.Drawing.Point(15, 70);
        this.lblLopDangMo.AutoSize = true;
        this.lblLopDangMo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

        this.lblDoanhThu.Text = "Doanh thu năm: 0 đ";
        this.lblDoanhThu.Location = new System.Drawing.Point(330, 35);
        this.lblDoanhThu.AutoSize = true;
        this.lblDoanhThu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblDoanhThu.ForeColor = System.Drawing.Color.DarkGreen;

        this.lblCongNo.Text = "Tổng công nợ hiện tại: 0 đ";
        this.lblCongNo.Location = new System.Drawing.Point(330, 70);
        this.lblCongNo.AutoSize = true;
        this.lblCongNo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblCongNo.ForeColor = System.Drawing.Color.DarkRed;

        this.lblTiLeCap.Text = "Tỉ lệ cấp chứng nhận: 0";
        this.lblTiLeCap.Location = new System.Drawing.Point(760, 35);
        this.lblTiLeCap.AutoSize = true;
        this.lblTiLeCap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

        this.grpTongQuan.Controls.Add(this.lblTongHV);
        this.grpTongQuan.Controls.Add(this.lblLopDangMo);
        this.grpTongQuan.Controls.Add(this.lblDoanhThu);
        this.grpTongQuan.Controls.Add(this.lblCongNo);
        this.grpTongQuan.Controls.Add(this.lblTiLeCap);

        //bang doanh thu theo thang
        this.grpTheoThang.Text = "Doanh thu theo tháng (theo năm đã chọn)";
        this.grpTheoThang.Location = new System.Drawing.Point(15, 180);
        this.grpTheoThang.Size = new System.Drawing.Size(450, 430);
        this.grpTheoThang.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.dgvTheoThang.Location = new System.Drawing.Point(15, 30);
        this.dgvTheoThang.Size = new System.Drawing.Size(420, 385);
        this.dgvTheoThang.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvTheoThang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvTheoThang.ReadOnly = true;
        this.dgvTheoThang.AllowUserToAddRows = false;
        this.dgvTheoThang.RowHeadersVisible = false;

        this.grpTheoThang.Controls.Add(this.dgvTheoThang);

        //bang thong ke theo khoa hoc
        this.grpTheoKhoa.Text = "Thống kê theo khóa học (tất cả các năm)";
        this.grpTheoKhoa.Location = new System.Drawing.Point(480, 180);
        this.grpTheoKhoa.Size = new System.Drawing.Size(685, 430);
        this.grpTheoKhoa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        this.dgvTheoKhoa.Location = new System.Drawing.Point(15, 30);
        this.dgvTheoKhoa.Size = new System.Drawing.Size(655, 385);
        this.dgvTheoKhoa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvTheoKhoa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvTheoKhoa.ReadOnly = true;
        this.dgvTheoKhoa.AllowUserToAddRows = false;
        this.dgvTheoKhoa.RowHeadersVisible = false;

        this.grpTheoKhoa.Controls.Add(this.dgvTheoKhoa);

        this.btnLamMoi.Text = "Làm mới số liệu";
        this.btnLamMoi.Location = new System.Drawing.Point(15, 625);
        this.btnLamMoi.Size = new System.Drawing.Size(170, 38);
        this.btnLamMoi.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.btnXuatExcel.Text = "Xuất báo cáo (CSV)";
        this.btnXuatExcel.Location = new System.Drawing.Point(195, 625);
        this.btnXuatExcel.Size = new System.Drawing.Size(190, 38);
        this.btnXuatExcel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnXuatExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.btnDong.Text = "Đóng cửa sổ";
        this.btnDong.Location = new System.Drawing.Point(1025, 625);
        this.btnDong.Size = new System.Drawing.Size(140, 38);
        this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        this.Controls.Add(this.lblNam);
        this.Controls.Add(this.cboNam);
        this.Controls.Add(this.grpTongQuan);
        this.Controls.Add(this.grpTheoThang);
        this.Controls.Add(this.grpTheoKhoa);
        this.Controls.Add(this.btnLamMoi);
        this.Controls.Add(this.btnXuatExcel);
        this.Controls.Add(this.btnDong);
    }

    #endregion
}