using System.ComponentModel;

namespace TTTA;

partial class BienLaiHocPhi
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;
    
    private System.Windows.Forms.GroupBox grpPhieuThu;
    private System.Windows.Forms.Label lblTimKiem;
    private System.Windows.Forms.TextBox txtTimKiem;
    private System.Windows.Forms.Button btnTim;
    private System.Windows.Forms.DataGridView dgvPhieuThu;

    private System.Windows.Forms.GroupBox grpBienLai;
    private System.Windows.Forms.TextBox txtNoiDung;

    private System.Windows.Forms.Button btnXuatBienLai;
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
        this.Text = "BienLaiHocPhi";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

        this.grpPhieuThu = new System.Windows.Forms.GroupBox();
        this.lblTimKiem = new System.Windows.Forms.Label();
        this.txtTimKiem = new System.Windows.Forms.TextBox();
        this.btnTim = new System.Windows.Forms.Button();
        this.dgvPhieuThu = new System.Windows.Forms.DataGridView();

        this.grpBienLai = new System.Windows.Forms.GroupBox();
        this.txtNoiDung = new System.Windows.Forms.TextBox();

        this.btnXuatBienLai = new System.Windows.Forms.Button();
        this.btnDong = new System.Windows.Forms.Button();

        //khung ds phieu thu da lap
        this.grpPhieuThu.Text = "Danh sách phiếu thu đã lập";
        this.grpPhieuThu.Location = new System.Drawing.Point(15, 12);
        this.grpPhieuThu.Size = new System.Drawing.Size(640, 600);
        this.grpPhieuThu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.lblTimKiem.Text = "Tìm học viên:";
        this.lblTimKiem.Location = new System.Drawing.Point(15, 32);
        this.lblTimKiem.AutoSize = true;

        this.txtTimKiem.Location = new System.Drawing.Point(140, 28);
        this.txtTimKiem.Size = new System.Drawing.Size(250, 28);

        this.btnTim.Text = "Tìm kiếm";
        this.btnTim.Location = new System.Drawing.Point(405, 24);
        this.btnTim.Size = new System.Drawing.Size(110, 35);

        this.dgvPhieuThu.Location = new System.Drawing.Point(15, 70);
        this.dgvPhieuThu.Size = new System.Drawing.Size(610, 515);
        this.dgvPhieuThu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvPhieuThu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvPhieuThu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvPhieuThu.ReadOnly = true;
        this.dgvPhieuThu.AllowUserToAddRows = false;
        this.dgvPhieuThu.RowHeadersVisible = false;

        this.grpPhieuThu.Controls.Add(this.lblTimKiem);
        this.grpPhieuThu.Controls.Add(this.txtTimKiem);
        this.grpPhieuThu.Controls.Add(this.btnTim);
        this.grpPhieuThu.Controls.Add(this.dgvPhieuThu);

        //khung hien noi dung bien lai
        this.grpBienLai.Text = "Nội dung biên lai";
        this.grpBienLai.Location = new System.Drawing.Point(670, 12);
        this.grpBienLai.Size = new System.Drawing.Size(495, 600);
        this.grpBienLai.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

        this.txtNoiDung.Location = new System.Drawing.Point(15, 30);
        this.txtNoiDung.Size = new System.Drawing.Size(465, 555);
        this.txtNoiDung.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtNoiDung.Multiline = true;
        this.txtNoiDung.ReadOnly = true;
        this.txtNoiDung.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtNoiDung.Font = new System.Drawing.Font("Consolas", 10F);
        this.txtNoiDung.Text = "Chọn một phiếu thu bên trái để xem biên lai";

        this.grpBienLai.Controls.Add(this.txtNoiDung);

        this.btnXuatBienLai.Text = "Xuất biên lai (CSV)";
        this.btnXuatBienLai.Location = new System.Drawing.Point(670, 625);
        this.btnXuatBienLai.Size = new System.Drawing.Size(190, 38);
        this.btnXuatBienLai.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnXuatBienLai.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.btnDong.Text = "Đóng cửa sổ";
        this.btnDong.Location = new System.Drawing.Point(1025, 625);
        this.btnDong.Size = new System.Drawing.Size(140, 38);
        this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        this.Controls.Add(this.grpPhieuThu);
        this.Controls.Add(this.grpBienLai);
        this.Controls.Add(this.btnXuatBienLai);
        this.Controls.Add(this.btnDong);
    }

    #endregion
}