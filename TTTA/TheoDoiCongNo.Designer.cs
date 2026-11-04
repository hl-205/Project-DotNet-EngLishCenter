using System.ComponentModel;

namespace TTTA;

partial class TheoDoiCongNo
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;
    
    //khai bao cac control cho phan bo loc cong no
    private System.Windows.Forms.GroupBox grpBoLoc;
    private System.Windows.Forms.Label lblLop;
    private System.Windows.Forms.ComboBox cboLopHoc;
    private System.Windows.Forms.Label lblTim;
    private System.Windows.Forms.TextBox txtTimKiem;
    private System.Windows.Forms.Label lblTinhTrang;
    private System.Windows.Forms.ComboBox cboTinhTrang;
    private System.Windows.Forms.Button btnLoc;
    private System.Windows.Forms.Button btnBoLoc;
    private System.Windows.Forms.Button btnXuatExcel;
    private System.Windows.Forms.Label lblTongDuThu;
    private System.Windows.Forms.Label lblTongDaThu;
    private System.Windows.Forms.Label lblTongConNo;
    private System.Windows.Forms.DataGridView dgvDanhSachCongNo;
    private System.Windows.Forms.Button btnLapPhieuThu;
    private System.Windows.Forms.Button btnInThongBao;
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
        this.ClientSize = new System.Drawing.Size(800, 450);
        this.Text = "TheoDoiCongNo";
        
        this.grpBoLoc = new System.Windows.Forms.GroupBox();
        this.lblLop = new System.Windows.Forms.Label();
        this.cboLopHoc = new System.Windows.Forms.ComboBox();
        this.lblTim = new System.Windows.Forms.Label();
        this.txtTimKiem = new System.Windows.Forms.TextBox();
        this.lblTinhTrang = new System.Windows.Forms.Label();
        this.cboTinhTrang = new System.Windows.Forms.ComboBox();
        this.btnLoc = new System.Windows.Forms.Button();
        this.btnBoLoc = new System.Windows.Forms.Button();
        
        //khung bo loc phia tren
        this.grpBoLoc.Text = "Bộ lọc dữ liệu công nợ";
        this.grpBoLoc.Location = new System.Drawing.Point(15, 15);
        this.grpBoLoc.Size = new System.Drawing.Size(1150, 85);
        this.grpBoLoc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        //chon lop hoc
        this.lblLop.Text = "Lớp học:";
        this.lblLop.Location = new System.Drawing.Point(15, 36);
        this.lblLop.AutoSize = true;
        this.cboLopHoc.Location = new System.Drawing.Point(95, 32);
        this.cboLopHoc.Size = new System.Drawing.Size(190, 28);
        this.cboLopHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        //o tim kiem ten hoac sdt
        this.lblTim.Text = "Tìm tên/SĐT:";
        this.lblTim.Location = new System.Drawing.Point(305, 36);
        this.lblTim.AutoSize = true;
        this.txtTimKiem.Location = new System.Drawing.Point(425, 32);
        this.txtTimKiem.Size = new System.Drawing.Size(190, 28);

        //chon tinh trang no
        this.lblTinhTrang.Text = "Tình trạng:";
        this.lblTinhTrang.Location = new System.Drawing.Point(635, 36);
        this.lblTinhTrang.AutoSize = true;
        this.cboTinhTrang.Location = new System.Drawing.Point(735, 32);
        this.cboTinhTrang.Size = new System.Drawing.Size(160, 28);
        this.cboTinhTrang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        //nut loc va bo loc
        this.btnLoc.Text = "Lọc DS";
        this.btnLoc.Location = new System.Drawing.Point(915, 30);
        this.btnLoc.Size = new System.Drawing.Size(125, 34);

        this.btnBoLoc.Text = "Bỏ lọc";
        this.btnBoLoc.Location = new System.Drawing.Point(1050, 30);
        this.btnBoLoc.Size = new System.Drawing.Size(85, 34);

        this.grpBoLoc.Controls.Add(this.lblLop);
        this.grpBoLoc.Controls.Add(this.cboLopHoc);
        this.grpBoLoc.Controls.Add(this.lblTim);
        this.grpBoLoc.Controls.Add(this.txtTimKiem);
        this.grpBoLoc.Controls.Add(this.lblTinhTrang);
        this.grpBoLoc.Controls.Add(this.cboTinhTrang);
        this.grpBoLoc.Controls.Add(this.btnLoc);
        this.grpBoLoc.Controls.Add(this.btnBoLoc);

        //thiet lap cua so form
        this.ClientSize = new System.Drawing.Size(1180, 640);
        this.Controls.Add(this.grpBoLoc);
        this.Text = "Theo dõi và đôn đốc công nợ học phí";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        
        //nut xuat excel
        this.btnXuatExcel = new System.Windows.Forms.Button();
        this.btnXuatExcel.Text = "Xuất Excel";
        this.btnXuatExcel.Location = new System.Drawing.Point(425, 585);
        this.btnXuatExcel.Size = new System.Drawing.Size(140, 38);
        // this.grpBoLoc.Controls.Add(this.btnXuatExcel);
        this.btnXuatExcel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        //hien thi tong tien du thu, da thu va con no
        this.lblTongDuThu = new System.Windows.Forms.Label();
        this.lblTongDuThu.Text = "Tổng học phí dự thu: 0 đ";
        this.lblTongDuThu.Location = new System.Drawing.Point(20, 115);
        this.lblTongDuThu.AutoSize = true;
        this.lblTongDuThu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

        this.lblTongDaThu = new System.Windows.Forms.Label();
        this.lblTongDaThu.Text = "Tổng tiền đã thu: 0 đ";
        this.lblTongDaThu.Location = new System.Drawing.Point(420, 115);
        this.lblTongDaThu.AutoSize = true;
        this.lblTongDaThu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

        this.lblTongConNo = new System.Windows.Forms.Label();
        this.lblTongConNo.Text = "Tổng công nợ còn lại: 0 đ";
        this.lblTongConNo.Location = new System.Drawing.Point(800, 115);
        this.lblTongConNo.AutoSize = true;
        this.lblTongConNo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

        // bang danh sach hoc vien con cong no
        this.dgvDanhSachCongNo = new System.Windows.Forms.DataGridView();
        this.dgvDanhSachCongNo.Location = new System.Drawing.Point(15, 150);
        this.dgvDanhSachCongNo.Size = new System.Drawing.Size(1150, 420);
        this.dgvDanhSachCongNo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvDanhSachCongNo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvDanhSachCongNo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvDanhSachCongNo.ReadOnly = true;
        this.dgvDanhSachCongNo.AllowUserToAddRows = false;
        this.dgvDanhSachCongNo.RowHeadersVisible = false;
        this.dgvDanhSachCongNo.ColumnHeadersHeight = 35;

        //cac btn chuc nang o duoi
        this.btnLapPhieuThu = new System.Windows.Forms.Button();
        this.btnLapPhieuThu.Text = "Lập phiếu thu tiếp theo";
        this.btnLapPhieuThu.Location = new System.Drawing.Point(15, 585);
        this.btnLapPhieuThu.Size = new System.Drawing.Size(210, 38);
        this.btnLapPhieuThu.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.btnInThongBao = new System.Windows.Forms.Button();
        this.btnInThongBao.Text = "In thông báo nợ";
        this.btnInThongBao.Location = new System.Drawing.Point(240, 585);
        this.btnInThongBao.Size = new System.Drawing.Size(170, 38);
        this.btnInThongBao.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.btnDong = new System.Windows.Forms.Button();
        this.btnDong.Text = "Đóng cửa sổ";
        this.btnDong.Location = new System.Drawing.Point(1025, 585);
        this.btnDong.Size = new System.Drawing.Size(140, 38);
        this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        this.Controls.Add(this.lblTongDuThu);
        this.Controls.Add(this.lblTongDaThu);
        this.Controls.Add(this.lblTongConNo);
        this.Controls.Add(this.dgvDanhSachCongNo);
        this.Controls.Add(this.btnLapPhieuThu);
        this.Controls.Add(this.btnInThongBao);
        this.Controls.Add(this.btnDong);
        this.Controls.Add(this.btnXuatExcel);
    }

    #endregion
}