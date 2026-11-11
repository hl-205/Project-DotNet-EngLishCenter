using System.ComponentModel;

namespace TTTA;

partial class CanhBaoVangHoc
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;
    
    private System.Windows.Forms.GroupBox grpBoLoc;
    private System.Windows.Forms.Label lblLop;
    private System.Windows.Forms.ComboBox cboLopHoc;
    private System.Windows.Forms.Label lblTuBuoi;
    private System.Windows.Forms.NumericUpDown numSoBuoiVang;
    private System.Windows.Forms.Label lblTrangThaiNhac;
    private System.Windows.Forms.ComboBox cboTrangThaiNhac;
    private System.Windows.Forms.Button btnLoc;
    private System.Windows.Forms.Button btnBoLoc;
    
    private System.Windows.Forms.Label lblTongCanhBao;
    private System.Windows.Forms.Label lblChuaNhac;
    private System.Windows.Forms.Label lblDaNhac;
    private System.Windows.Forms.DataGridView dgvCanhBaoVang;
    private System.Windows.Forms.Button btnDanhDauDaNhac;
    private System.Windows.Forms.Button btnXuatPhieuCanhBao;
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
        this.ClientSize = new System.Drawing.Size(800, 450);
        this.Text = "CanhBaoVangHoc";
        
        this.grpBoLoc = new System.Windows.Forms.GroupBox();
        this.lblLop = new System.Windows.Forms.Label();
        this.cboLopHoc = new System.Windows.Forms.ComboBox();
        this.lblTuBuoi = new System.Windows.Forms.Label();
        this.numSoBuoiVang = new System.Windows.Forms.NumericUpDown();
        this.lblTrangThaiNhac = new System.Windows.Forms.Label();
        this.cboTrangThaiNhac = new System.Windows.Forms.ComboBox();
        this.btnLoc = new System.Windows.Forms.Button();
        this.btnBoLoc = new System.Windows.Forms.Button();

        //khung bo loc phia tren
        this.grpBoLoc.Text = "Bộ lọc cảnh báo học viên vắng học";
        this.grpBoLoc.Location = new System.Drawing.Point(15, 15);
        this.grpBoLoc.Size = new System.Drawing.Size(1150, 85);
        this.grpBoLoc.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        //chon lop hoc
        this.lblLop.Text = "Lớp học:";
        this.lblLop.Location = new System.Drawing.Point(15, 36);
        this.lblLop.AutoSize = true;
        this.cboLopHoc.Location = new System.Drawing.Point(105, 32);
        this.cboLopHoc.Size = new System.Drawing.Size(220, 28);
        this.cboLopHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        //so buoi vang toi thieu de loc canh bao
        this.lblTuBuoi.Text = "Vắng từ (buổi):";
        this.lblTuBuoi.Location = new System.Drawing.Point(345, 36);
        this.lblTuBuoi.AutoSize = true;
        this.numSoBuoiVang.Location = new System.Drawing.Point(500, 32);
        this.numSoBuoiVang.Size = new System.Drawing.Size(65, 28);
        this.numSoBuoiVang.Minimum = 1;
        this.numSoBuoiVang.Maximum = 50;
        this.numSoBuoiVang.Value = 1;

        //loc theo trang thai da nhac nho hay chua
        this.lblTrangThaiNhac.Text = "Trạng thái:";
        this.lblTrangThaiNhac.Location = new System.Drawing.Point(590, 36);
        this.lblTrangThaiNhac.AutoSize = true;
        this.cboTrangThaiNhac.Location = new System.Drawing.Point(705, 32);
        this.cboTrangThaiNhac.Size = new System.Drawing.Size(185, 28);
        this.cboTrangThaiNhac.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        //btn loc ds va bo loc
        this.btnLoc.Text = "Lọc DS";
        this.btnLoc.Location = new System.Drawing.Point(910, 30);
        this.btnLoc.Size = new System.Drawing.Size(110, 34);

        this.btnBoLoc.Text = "Bỏ lọc";
        this.btnBoLoc.Location = new System.Drawing.Point(1035, 30);
        this.btnBoLoc.Size = new System.Drawing.Size(95, 34);

        this.grpBoLoc.Controls.Add(this.lblLop);
        this.grpBoLoc.Controls.Add(this.cboLopHoc);
        this.grpBoLoc.Controls.Add(this.lblTuBuoi);
        this.grpBoLoc.Controls.Add(this.numSoBuoiVang);
        this.grpBoLoc.Controls.Add(this.lblTrangThaiNhac);
        this.grpBoLoc.Controls.Add(this.cboTrangThaiNhac);
        this.grpBoLoc.Controls.Add(this.btnLoc);
        this.grpBoLoc.Controls.Add(this.btnBoLoc);

        //thiet lap cua so windowform
        this.ClientSize = new System.Drawing.Size(1180, 640);
        this.Controls.Add(this.grpBoLoc);
        this.Text = "Cảnh báo và nhắc nhở học viên vắng học";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        
        //cac nhan thong ke so luong hoc vien vang hoc can nhac nho
        this.lblTongCanhBao = new System.Windows.Forms.Label();
        this.lblTongCanhBao.Text = "Tổng số học viên trong diện cảnh báo: 0";
        this.lblTongCanhBao.Location = new System.Drawing.Point(20, 115);
        this.lblTongCanhBao.AutoSize = true;
        this.lblTongCanhBao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

        this.lblChuaNhac = new System.Windows.Forms.Label();
        this.lblChuaNhac.Text = "Chưa nhắc nhở: 0";
        this.lblChuaNhac.Location = new System.Drawing.Point(450, 115);
        this.lblChuaNhac.AutoSize = true;
        this.lblChuaNhac.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

        this.lblDaNhac = new System.Windows.Forms.Label();
        this.lblDaNhac.Text = "Đã nhắc nhở: 0";
        this.lblDaNhac.Location = new System.Drawing.Point(780, 115);
        this.lblDaNhac.AutoSize = true;
        this.lblDaNhac.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

        //bang ds hoc vien vang hoc
        this.dgvCanhBaoVang = new System.Windows.Forms.DataGridView();
        this.dgvCanhBaoVang.Location = new System.Drawing.Point(15, 150);
        this.dgvCanhBaoVang.Size = new System.Drawing.Size(1150, 420);
        this.dgvCanhBaoVang.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvCanhBaoVang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvCanhBaoVang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvCanhBaoVang.ReadOnly = true;
        this.dgvCanhBaoVang.AllowUserToAddRows = false;
        this.dgvCanhBaoVang.RowHeadersVisible = false;
        this.dgvCanhBaoVang.ColumnHeadersHeight = 35;

        //btn chuc nang phia duoi
        this.btnDanhDauDaNhac = new System.Windows.Forms.Button();
        this.btnDanhDauDaNhac.Text = "Đánh dấu đã nhắc nhở";
        this.btnDanhDauDaNhac.Location = new System.Drawing.Point(15, 585);
        this.btnDanhDauDaNhac.Size = new System.Drawing.Size(210, 38);
        this.btnDanhDauDaNhac.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.btnXuatPhieuCanhBao = new System.Windows.Forms.Button();
        this.btnXuatPhieuCanhBao.Text = "Xuất phiếu cảnh báo";
        this.btnXuatPhieuCanhBao.Location = new System.Drawing.Point(240, 585);
        this.btnXuatPhieuCanhBao.Size = new System.Drawing.Size(190, 38);
        this.btnXuatPhieuCanhBao.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.btnXuatExcel = new System.Windows.Forms.Button();
        this.btnXuatExcel.Text = "Xuất Excel";
        this.btnXuatExcel.Location = new System.Drawing.Point(445, 585);
        this.btnXuatExcel.Size = new System.Drawing.Size(140, 38);
        this.btnXuatExcel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.btnDong = new System.Windows.Forms.Button();
        this.btnDong.Text = "Đóng cửa sổ";
        this.btnDong.Location = new System.Drawing.Point(1025, 585);
        this.btnDong.Size = new System.Drawing.Size(140, 38);
        this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        this.Controls.Add(this.lblTongCanhBao);
        this.Controls.Add(this.lblChuaNhac);
        this.Controls.Add(this.lblDaNhac);
        this.Controls.Add(this.dgvCanhBaoVang);
        this.Controls.Add(this.btnDanhDauDaNhac);
        this.Controls.Add(this.btnXuatPhieuCanhBao);
        this.Controls.Add(this.btnXuatExcel);
        this.Controls.Add(this.btnDong);
    }

    #endregion
}