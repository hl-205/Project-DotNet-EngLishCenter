using System.ComponentModel;

namespace TTTA;

partial class InChungNhan
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    private System.Windows.Forms.GroupBox grpDanhSach;
    private System.Windows.Forms.Label lblLopHoc;
    private System.Windows.Forms.ComboBox cboLopHoc;
    private System.Windows.Forms.Label lblTimKiem;
    private System.Windows.Forms.TextBox txtTimKiem;
    private System.Windows.Forms.Button btnTim;
    private System.Windows.Forms.Label lblTong;
    private System.Windows.Forms.DataGridView dgvDaCap;

    private System.Windows.Forms.GroupBox grpChungNhan;
    private System.Windows.Forms.TextBox txtNoiDung;

    private System.Windows.Forms.Button btnXuatChungNhan;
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
        this.Text = "In giấy chứng nhận hoàn thành khóa học";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

        this.grpDanhSach = new System.Windows.Forms.GroupBox();
        this.lblLopHoc = new System.Windows.Forms.Label();
        this.cboLopHoc = new System.Windows.Forms.ComboBox();
        this.lblTimKiem = new System.Windows.Forms.Label();
        this.txtTimKiem = new System.Windows.Forms.TextBox();
        this.btnTim = new System.Windows.Forms.Button();
        this.lblTong = new System.Windows.Forms.Label();
        this.dgvDaCap = new System.Windows.Forms.DataGridView();

        this.grpChungNhan = new System.Windows.Forms.GroupBox();
        this.txtNoiDung = new System.Windows.Forms.TextBox();

        this.btnXuatChungNhan = new System.Windows.Forms.Button();
        this.btnDong = new System.Windows.Forms.Button();

        //khung ds hoc vien da duoc cap
        this.grpDanhSach.Text = "Danh sách học viên đã được cấp chứng nhận";
        this.grpDanhSach.Location = new System.Drawing.Point(15, 12);
        this.grpDanhSach.Size = new System.Drawing.Size(640, 600);
        this.grpDanhSach.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.lblLopHoc.Text = "Lớp:";
        this.lblLopHoc.Location = new System.Drawing.Point(15, 32);
        this.lblLopHoc.AutoSize = true;
        this.cboLopHoc.Location = new System.Drawing.Point(140, 28);
        this.cboLopHoc.Size = new System.Drawing.Size(250, 28);
        this.cboLopHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.lblTimKiem.Text = "Tên học viên:";
        this.lblTimKiem.Location = new System.Drawing.Point(15, 70);
        this.lblTimKiem.AutoSize = true;
        this.txtTimKiem.Location = new System.Drawing.Point(140, 66);
        this.txtTimKiem.Size = new System.Drawing.Size(250, 28);

        this.btnTim.Text = "Lọc";
        this.btnTim.Location = new System.Drawing.Point(405, 62);
        this.btnTim.Size = new System.Drawing.Size(100, 35);

        this.lblTong.Text = "Có 0 chứng nhận";
        this.lblTong.Location = new System.Drawing.Point(405, 32);
        this.lblTong.AutoSize = true;
        this.lblTong.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.dgvDaCap.Location = new System.Drawing.Point(15, 110);
        this.dgvDaCap.Size = new System.Drawing.Size(610, 475);
        this.dgvDaCap.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvDaCap.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvDaCap.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvDaCap.ReadOnly = true;
        this.dgvDaCap.AllowUserToAddRows = false;
        this.dgvDaCap.RowHeadersVisible = false;

        this.grpDanhSach.Controls.Add(this.lblLopHoc);
        this.grpDanhSach.Controls.Add(this.cboLopHoc);
        this.grpDanhSach.Controls.Add(this.lblTimKiem);
        this.grpDanhSach.Controls.Add(this.txtTimKiem);
        this.grpDanhSach.Controls.Add(this.btnTim);
        this.grpDanhSach.Controls.Add(this.lblTong);
        this.grpDanhSach.Controls.Add(this.dgvDaCap);

        //khung hien noi dung chung nhan
        this.grpChungNhan.Text = "Nội dung chứng nhận";
        this.grpChungNhan.Location = new System.Drawing.Point(670, 12);
        this.grpChungNhan.Size = new System.Drawing.Size(495, 600);
        this.grpChungNhan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.txtNoiDung.Location = new System.Drawing.Point(15, 30);
        this.txtNoiDung.Size = new System.Drawing.Size(465, 555);
        this.txtNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtNoiDung.Multiline = true;
        this.txtNoiDung.ReadOnly = true;
        this.txtNoiDung.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtNoiDung.Font = new System.Drawing.Font("Consolas", 10F);
        this.txtNoiDung.Text = "Chọn một học viên bên trái để xem chứng nhận";

        this.grpChungNhan.Controls.Add(this.txtNoiDung);

        this.btnXuatChungNhan.Text = "Xuất chứng nhận (CSV)";
        this.btnXuatChungNhan.Location = new System.Drawing.Point(670, 625);
        this.btnXuatChungNhan.Size = new System.Drawing.Size(220, 38);
        this.btnXuatChungNhan.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnXuatChungNhan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.btnDong.Text = "Đóng cửa sổ";
        this.btnDong.Location = new System.Drawing.Point(1025, 625);
        this.btnDong.Size = new System.Drawing.Size(140, 38);
        this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        this.Controls.Add(this.grpDanhSach);
        this.Controls.Add(this.grpChungNhan);
        this.Controls.Add(this.btnXuatChungNhan);
        this.Controls.Add(this.btnDong);
    }

    #endregion
}