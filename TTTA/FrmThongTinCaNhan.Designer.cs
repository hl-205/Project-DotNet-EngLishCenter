namespace TTTA;

partial class FrmThongTinCaNhan
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label lblTieuDe;
    private System.Windows.Forms.Label lblDuongKe;
    private System.Windows.Forms.GroupBox grpChiTiet;
    private System.Windows.Forms.Label lblTenDangNhap;
    private System.Windows.Forms.TextBox txtTenDangNhap;
    private System.Windows.Forms.Label lblHoTen;
    private System.Windows.Forms.TextBox txtHoTen;
    private System.Windows.Forms.Label lblVaiTro;
    private System.Windows.Forms.TextBox txtVaiTro;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Label lblTachMatKhau;
    private System.Windows.Forms.Label lblMatKhauCu;
    private System.Windows.Forms.TextBox txtMatKhauCu;
    private System.Windows.Forms.Label lblMatKhauMoi;
    private System.Windows.Forms.TextBox txtMatKhauMoi;
    private System.Windows.Forms.Label lblNhapLaiMK;
    private System.Windows.Forms.TextBox txtNhapLaiMK;
    private System.Windows.Forms.Button btnLuu;
    private System.Windows.Forms.Button btnDong;
    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel lblTrangThai;
    private System.Windows.Forms.ToolStripStatusLabel lblEncoding;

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

        this.lblTieuDe = new System.Windows.Forms.Label();
        this.lblDuongKe = new System.Windows.Forms.Label();
        this.grpChiTiet = new System.Windows.Forms.GroupBox();
        this.lblTenDangNhap = new System.Windows.Forms.Label();
        this.txtTenDangNhap = new System.Windows.Forms.TextBox();
        this.lblHoTen = new System.Windows.Forms.Label();
        this.txtHoTen = new System.Windows.Forms.TextBox();
        this.lblVaiTro = new System.Windows.Forms.Label();
        this.txtVaiTro = new System.Windows.Forms.TextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.lblTachMatKhau = new System.Windows.Forms.Label();
        this.lblMatKhauCu = new System.Windows.Forms.Label();
        this.txtMatKhauCu = new System.Windows.Forms.TextBox();
        this.lblMatKhauMoi = new System.Windows.Forms.Label();
        this.txtMatKhauMoi = new System.Windows.Forms.TextBox();
        this.lblNhapLaiMK = new System.Windows.Forms.Label();
        this.txtNhapLaiMK = new System.Windows.Forms.TextBox();
        this.btnLuu = new System.Windows.Forms.Button();
        this.btnDong = new System.Windows.Forms.Button();
        this.statusStrip = new System.Windows.Forms.StatusStrip();
        this.lblTrangThai = new System.Windows.Forms.ToolStripStatusLabel();
        this.lblEncoding = new System.Windows.Forms.ToolStripStatusLabel();

        this.grpChiTiet.SuspendLayout();
        this.statusStrip.SuspendLayout();
        this.SuspendLayout();

        // lblTieuDe
        this.lblTieuDe.Text = "THÔNG TIN CÁ NHÂN VÀ BẢO MẬT";
        this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(0, 102, 204);
        this.lblTieuDe.AutoSize = true;
        this.lblTieuDe.Location = new System.Drawing.Point(78, 18);

        // lblDuongKe
        this.lblDuongKe.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
        this.lblDuongKe.Location = new System.Drawing.Point(18, 52);
        this.lblDuongKe.Size = new System.Drawing.Size(504, 2);

        // grpChiTiet
        this.grpChiTiet.Text = "Thông tin chi tiết";
        this.grpChiTiet.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.grpChiTiet.Location = new System.Drawing.Point(18, 66);
        this.grpChiTiet.Size = new System.Drawing.Size(504, 318);
        this.grpChiTiet.Controls.Add(this.lblTenDangNhap);
        this.grpChiTiet.Controls.Add(this.txtTenDangNhap);
        this.grpChiTiet.Controls.Add(this.lblHoTen);
        this.grpChiTiet.Controls.Add(this.txtHoTen);
        this.grpChiTiet.Controls.Add(this.lblVaiTro);
        this.grpChiTiet.Controls.Add(this.txtVaiTro);
        this.grpChiTiet.Controls.Add(this.lblEmail);
        this.grpChiTiet.Controls.Add(this.txtEmail);
        this.grpChiTiet.Controls.Add(this.lblTachMatKhau);
        this.grpChiTiet.Controls.Add(this.lblMatKhauCu);
        this.grpChiTiet.Controls.Add(this.txtMatKhauCu);
        this.grpChiTiet.Controls.Add(this.lblMatKhauMoi);
        this.grpChiTiet.Controls.Add(this.txtMatKhauMoi);
        this.grpChiTiet.Controls.Add(this.lblNhapLaiMK);
        this.grpChiTiet.Controls.Add(this.txtNhapLaiMK);

        // lblTenDangNhap
        this.lblTenDangNhap.Text = "Tên đăng nhập:";
        this.lblTenDangNhap.Location = new System.Drawing.Point(22, 36);
        this.lblTenDangNhap.Size = new System.Drawing.Size(130, 23);
        this.lblTenDangNhap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 9.5F);

        // txtTenDangNhap
        this.txtTenDangNhap.Location = new System.Drawing.Point(160, 34);
        this.txtTenDangNhap.Size = new System.Drawing.Size(310, 25);
        this.txtTenDangNhap.ReadOnly = true;
        this.txtTenDangNhap.BackColor = System.Drawing.Color.FromArgb(235, 235, 235);
        this.txtTenDangNhap.TabStop = false;

        // lblHoTen
        this.lblHoTen.Text = "Họ và tên:";
        this.lblHoTen.Location = new System.Drawing.Point(22, 72);
        this.lblHoTen.Size = new System.Drawing.Size(130, 23);
        this.lblHoTen.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.lblHoTen.Font = new System.Drawing.Font("Segoe UI", 9.5F);

        // txtHoTen
        this.txtHoTen.Location = new System.Drawing.Point(160, 70);
        this.txtHoTen.Size = new System.Drawing.Size(310, 25);

        // lblVaiTro
        this.lblVaiTro.Text = "Vai trò hệ thống:";
        this.lblVaiTro.Location = new System.Drawing.Point(22, 108);
        this.lblVaiTro.Size = new System.Drawing.Size(130, 23);
        this.lblVaiTro.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.lblVaiTro.Font = new System.Drawing.Font("Segoe UI", 9.5F);

        // txtVaiTro
        this.txtVaiTro.Location = new System.Drawing.Point(160, 106);
        this.txtVaiTro.Size = new System.Drawing.Size(310, 25);
        this.txtVaiTro.ReadOnly = true;
        this.txtVaiTro.BackColor = System.Drawing.Color.FromArgb(235, 235, 235);
        this.txtVaiTro.TabStop = false;

        // lblEmail
        this.lblEmail.Text = "Email liên hệ:";
        this.lblEmail.Location = new System.Drawing.Point(22, 144);
        this.lblEmail.Size = new System.Drawing.Size(130, 23);
        this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);

        // txtEmail
        this.txtEmail.Location = new System.Drawing.Point(160, 142);
        this.txtEmail.Size = new System.Drawing.Size(310, 25);

        // lblTachMatKhau
        this.lblTachMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
        this.lblTachMatKhau.Location = new System.Drawing.Point(22, 182);
        this.lblTachMatKhau.Size = new System.Drawing.Size(448, 2);

        // lblMatKhauCu
        this.lblMatKhauCu.Text = "Mật khẩu cũ:";
        this.lblMatKhauCu.Location = new System.Drawing.Point(22, 200);
        this.lblMatKhauCu.Size = new System.Drawing.Size(130, 23);
        this.lblMatKhauCu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.lblMatKhauCu.Font = new System.Drawing.Font("Segoe UI", 9.5F);

        // txtMatKhauCu
        this.txtMatKhauCu.Location = new System.Drawing.Point(160, 198);
        this.txtMatKhauCu.Size = new System.Drawing.Size(310, 25);
        this.txtMatKhauCu.UseSystemPasswordChar = true;

        // lblMatKhauMoi
        this.lblMatKhauMoi.Text = "Mật khẩu mới:";
        this.lblMatKhauMoi.Location = new System.Drawing.Point(22, 236);
        this.lblMatKhauMoi.Size = new System.Drawing.Size(130, 23);
        this.lblMatKhauMoi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.lblMatKhauMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);

        // txtMatKhauMoi
        this.txtMatKhauMoi.Location = new System.Drawing.Point(160, 234);
        this.txtMatKhauMoi.Size = new System.Drawing.Size(310, 25);
        this.txtMatKhauMoi.UseSystemPasswordChar = true;

        // lblNhapLaiMK
        this.lblNhapLaiMK.Text = "Nhập lại MK mới:";
        this.lblNhapLaiMK.Location = new System.Drawing.Point(22, 272);
        this.lblNhapLaiMK.Size = new System.Drawing.Size(130, 23);
        this.lblNhapLaiMK.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.lblNhapLaiMK.Font = new System.Drawing.Font("Segoe UI", 9.5F);

        // txtNhapLaiMK
        this.txtNhapLaiMK.Location = new System.Drawing.Point(160, 270);
        this.txtNhapLaiMK.Size = new System.Drawing.Size(310, 25);
        this.txtNhapLaiMK.UseSystemPasswordChar = true;

        // btnLuu
        this.btnLuu.Text = "Lưu thay đổi";
        this.btnLuu.Location = new System.Drawing.Point(292, 398);
        this.btnLuu.Size = new System.Drawing.Size(110, 32);
        this.btnLuu.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
        this.btnLuu.ForeColor = System.Drawing.Color.White;
        this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnLuu.FlatAppearance.BorderSize = 0;
        this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnLuu.UseVisualStyleBackColor = false;

        // btnDong
        this.btnDong.Text = "Đóng";
        this.btnDong.Location = new System.Drawing.Point(412, 398);
        this.btnDong.Size = new System.Drawing.Size(110, 32);
        this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDong.Cursor = System.Windows.Forms.Cursors.Hand;

        // statusStrip
        this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblTrangThai, this.lblEncoding
        });
        this.statusStrip.SizingGrip = false;
        this.statusStrip.Font = new System.Drawing.Font("Segoe UI", 8.5F);

        this.lblTrangThai.Text = "Sẵn sàng nhập dữ liệu";
        this.lblTrangThai.Spring = true;
        this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this.lblEncoding.Text = "UTF-8 / SQL Auth";
        this.lblEncoding.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);

        // Form
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(540, 465);
        this.Controls.Add(this.lblTieuDe);
        this.Controls.Add(this.lblDuongKe);
        this.Controls.Add(this.grpChiTiet);
        this.Controls.Add(this.btnLuu);
        this.Controls.Add(this.btnDong);
        this.Controls.Add(this.statusStrip);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "FrmThongTinCaNhan - Thông tin tài khoản người dùng";
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.AcceptButton = this.btnLuu;
        this.CancelButton = this.btnDong;
        this.BackColor = System.Drawing.Color.White;

        this.grpChiTiet.ResumeLayout(false);
        this.grpChiTiet.PerformLayout();
        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}
