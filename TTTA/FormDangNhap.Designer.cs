using System.ComponentModel;

namespace TTTA;

partial class FormDangNhap
{
    private IContainer components = null;

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblTieuDe;
    private System.Windows.Forms.Label lblPhuDe;
    private System.Windows.Forms.Label lblDuongKe;
    private System.Windows.Forms.GroupBox grpThongTin;
    private System.Windows.Forms.Label lblTenDangNhap;
    private System.Windows.Forms.TextBox txtTenDangNhap;
    private System.Windows.Forms.Label lblMatKhau;
    private System.Windows.Forms.TextBox txtMatKhau;
    private System.Windows.Forms.Label lblVaiTro;
    private System.Windows.Forms.ComboBox cboVaiTro;
    private System.Windows.Forms.CheckBox chkGhiNho;
    private System.Windows.Forms.Button btnDangNhap;
    private System.Windows.Forms.Button btnThoat;
    private System.Windows.Forms.Panel pnlStatus;
    private System.Windows.Forms.Label lblMayChu;
    private System.Windows.Forms.Label lblCSDL;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();

        this.pnlHeader = new System.Windows.Forms.Panel();
        this.picLogo = new System.Windows.Forms.PictureBox();
        this.lblTieuDe = new System.Windows.Forms.Label();
        this.lblPhuDe = new System.Windows.Forms.Label();
        this.lblDuongKe = new System.Windows.Forms.Label();
        this.grpThongTin = new System.Windows.Forms.GroupBox();
        this.lblTenDangNhap = new System.Windows.Forms.Label();
        this.txtTenDangNhap = new System.Windows.Forms.TextBox();
        this.lblMatKhau = new System.Windows.Forms.Label();
        this.txtMatKhau = new System.Windows.Forms.TextBox();
        this.lblVaiTro = new System.Windows.Forms.Label();
        this.cboVaiTro = new System.Windows.Forms.ComboBox();
        this.chkGhiNho = new System.Windows.Forms.CheckBox();
        this.btnDangNhap = new System.Windows.Forms.Button();
        this.btnThoat = new System.Windows.Forms.Button();
        this.pnlStatus = new System.Windows.Forms.Panel();
        this.lblMayChu = new System.Windows.Forms.Label();
        this.lblCSDL = new System.Windows.Forms.Label();

        this.pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        this.grpThongTin.SuspendLayout();
        this.pnlStatus.SuspendLayout();
        this.SuspendLayout();

        // pnlHeader
        this.pnlHeader.Location = new System.Drawing.Point(0, 0);
        this.pnlHeader.Size = new System.Drawing.Size(520, 78);
        this.pnlHeader.Controls.Add(this.picLogo);
        this.pnlHeader.Controls.Add(this.lblTieuDe);
        this.pnlHeader.Controls.Add(this.lblPhuDe);

        // picLogo
        this.picLogo.Location = new System.Drawing.Point(18, 14);
        this.picLogo.Size = new System.Drawing.Size(48, 48);
        this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
        this.picLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.picLogo.BackColor = System.Drawing.Color.White;

        // lblTieuDe
        this.lblTieuDe.Text = "ĐĂNG NHẬP HỆ THỐNG";
        this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
        this.lblTieuDe.Location = new System.Drawing.Point(78, 14);
        this.lblTieuDe.AutoSize = true;

        // lblPhuDe
        this.lblPhuDe.Text = "Phần mềm Quản lý Trung tâm Ngoại ngữ PolyEnglish (v2.4.0)";
        this.lblPhuDe.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
        this.lblPhuDe.Location = new System.Drawing.Point(80, 44);
        this.lblPhuDe.AutoSize = true;

        // lblDuongKe
        this.lblDuongKe.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
        this.lblDuongKe.Location = new System.Drawing.Point(12, 82);
        this.lblDuongKe.Size = new System.Drawing.Size(496, 2);

        // grpThongTin
        this.grpThongTin.Text = "Thông tin đăng nhập";
        this.grpThongTin.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.grpThongTin.Location = new System.Drawing.Point(18, 95);
        this.grpThongTin.Size = new System.Drawing.Size(484, 168);
        this.grpThongTin.Controls.Add(this.lblTenDangNhap);
        this.grpThongTin.Controls.Add(this.txtTenDangNhap);
        this.grpThongTin.Controls.Add(this.lblMatKhau);
        this.grpThongTin.Controls.Add(this.txtMatKhau);
        this.grpThongTin.Controls.Add(this.lblVaiTro);
        this.grpThongTin.Controls.Add(this.cboVaiTro);
        this.grpThongTin.Controls.Add(this.chkGhiNho);

        // lblTenDangNhap
        this.lblTenDangNhap.Text = "Tên đăng nhập:";
        this.lblTenDangNhap.Location = new System.Drawing.Point(18, 32);
        this.lblTenDangNhap.Size = new System.Drawing.Size(110, 23);
        this.lblTenDangNhap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        // txtTenDangNhap
        this.txtTenDangNhap.Location = new System.Drawing.Point(135, 30);
        this.txtTenDangNhap.Size = new System.Drawing.Size(320, 25);

        // lblMatKhau
        this.lblMatKhau.Text = "Mật khẩu:";
        this.lblMatKhau.Location = new System.Drawing.Point(18, 68);
        this.lblMatKhau.Size = new System.Drawing.Size(110, 23);
        this.lblMatKhau.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        // txtMatKhau
        this.txtMatKhau.Location = new System.Drawing.Point(135, 66);
        this.txtMatKhau.Size = new System.Drawing.Size(320, 25);
        this.txtMatKhau.UseSystemPasswordChar = true;

        // lblVaiTro
        this.lblVaiTro.Text = "Vai trò:";
        this.lblVaiTro.Location = new System.Drawing.Point(18, 104);
        this.lblVaiTro.Size = new System.Drawing.Size(110, 23);
        this.lblVaiTro.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        // cboVaiTro
        this.cboVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboVaiTro.Location = new System.Drawing.Point(135, 102);
        this.cboVaiTro.Size = new System.Drawing.Size(320, 25);

        // chkGhiNho
        this.chkGhiNho.Text = "Ghi nhớ mật khẩu";
        this.chkGhiNho.Location = new System.Drawing.Point(135, 136);
        this.chkGhiNho.AutoSize = true;
        this.chkGhiNho.Checked = true;

        // btnDangNhap
        this.btnDangNhap.Text = "&Đăng nhập";
        this.btnDangNhap.Location = new System.Drawing.Point(292, 278);
        this.btnDangNhap.Size = new System.Drawing.Size(100, 30);

        // btnThoat
        this.btnThoat.Text = "Thoá&t";
        this.btnThoat.Location = new System.Drawing.Point(402, 278);
        this.btnThoat.Size = new System.Drawing.Size(100, 30);

        // pnlStatus
        this.pnlStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlStatus.Location = new System.Drawing.Point(0, 325);
        this.pnlStatus.Size = new System.Drawing.Size(520, 28);
        this.pnlStatus.BackColor = System.Drawing.SystemColors.Control;
        this.pnlStatus.Controls.Add(this.lblMayChu);
        this.pnlStatus.Controls.Add(this.lblCSDL);

        // lblMayChu
        this.lblMayChu.Text = "●  Máy chủ: SQL Server (127.0.0.1:1433)";
        this.lblMayChu.ForeColor = System.Drawing.Color.FromArgb(0, 128, 0);
        this.lblMayChu.Location = new System.Drawing.Point(8, 4);
        this.lblMayChu.AutoSize = true;
        this.lblMayChu.Font = new System.Drawing.Font("Segoe UI", 8.5F);

        // lblCSDL
        this.lblCSDL.Text = "CSDL: QL_TrungTamNgoaiNgu";
        this.lblCSDL.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
        this.lblCSDL.Location = new System.Drawing.Point(320, 4);
        this.lblCSDL.AutoSize = true;
        this.lblCSDL.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblCSDL.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;

        // FormDangNhap
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(520, 353);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.lblDuongKe);
        this.Controls.Add(this.grpThongTin);
        this.Controls.Add(this.btnDangNhap);
        this.Controls.Add(this.btnThoat);
        this.Controls.Add(this.pnlStatus);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "FrmDangNhap - Đăng nhập hệ thống";
        this.AcceptButton = this.btnDangNhap;
        this.CancelButton = this.btnThoat;
        this.Font = new System.Drawing.Font("Segoe UI", 9F);

        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        this.grpThongTin.ResumeLayout(false);
        this.grpThongTin.PerformLayout();
        this.pnlStatus.ResumeLayout(false);
        this.pnlStatus.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion
}
