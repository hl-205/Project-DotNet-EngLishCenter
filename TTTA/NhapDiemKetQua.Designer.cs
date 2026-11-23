using System.ComponentModel;

namespace TTTA;

partial class NhapDiemKetQua
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    private System.Windows.Forms.Label lblLopHoc;
    private System.Windows.Forms.ComboBox cboLopHoc;
    private System.Windows.Forms.Label lblSoHV;
    private System.Windows.Forms.Label lblHuongDan;
    private System.Windows.Forms.DataGridView dgvDiem;

    private System.Windows.Forms.Button btnTinhDiem;
    private System.Windows.Forms.Button btnLuuDiem;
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
        this.Text = "Nhập điểm và đánh giá kết quả học tập";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

        this.lblLopHoc = new System.Windows.Forms.Label();
        this.cboLopHoc = new System.Windows.Forms.ComboBox();
        this.lblSoHV = new System.Windows.Forms.Label();
        this.lblHuongDan = new System.Windows.Forms.Label();
        this.dgvDiem = new System.Windows.Forms.DataGridView();

        this.btnTinhDiem = new System.Windows.Forms.Button();
        this.btnLuuDiem = new System.Windows.Forms.Button();
        this.btnDong = new System.Windows.Forms.Button();

        this.lblLopHoc.Text = "Chọn lớp:";
        this.lblLopHoc.Location = new System.Drawing.Point(15, 24);
        this.lblLopHoc.AutoSize = true;

        this.cboLopHoc.Location = new System.Drawing.Point(110, 20);
        this.cboLopHoc.Size = new System.Drawing.Size(350, 28);
        this.cboLopHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.lblSoHV.Text = "Lớp có 0 học viên";
        this.lblSoHV.Location = new System.Drawing.Point(480, 24);
        this.lblSoHV.AutoSize = true;
        this.lblSoHV.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.lblHuongDan.Text = "Nhập điểm giữa kỳ, cuối kỳ (từ 0 đến 10) trực tiếp vào bảng. ĐTB = 40% giữa kỳ + 60% cuối kỳ. Vắng quá 50% số buổi hoặc có điểm 0 thì cấm thi";
        this.lblHuongDan.Location = new System.Drawing.Point(15, 60);
        this.lblHuongDan.AutoSize = true;
        this.lblHuongDan.ForeColor = System.Drawing.Color.DimGray;

        //bang diem, 2 cot diem cho phep go truc tiep
        this.dgvDiem.Location = new System.Drawing.Point(15, 90);
        this.dgvDiem.Size = new System.Drawing.Size(1150, 520);
        this.dgvDiem.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvDiem.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvDiem.AllowUserToAddRows = false;
        this.dgvDiem.AllowUserToDeleteRows = false;
        this.dgvDiem.RowHeadersVisible = false;

        this.btnTinhDiem.Text = "Tính ĐTB và xếp loại";
        this.btnTinhDiem.Location = new System.Drawing.Point(15, 625);
        this.btnTinhDiem.Size = new System.Drawing.Size(200, 38);
        this.btnTinhDiem.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.btnLuuDiem.Text = "Lưu kết quả";
        this.btnLuuDiem.Location = new System.Drawing.Point(225, 625);
        this.btnLuuDiem.Size = new System.Drawing.Size(170, 38);
        this.btnLuuDiem.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnLuuDiem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.btnDong.Text = "Đóng cửa sổ";
        this.btnDong.Location = new System.Drawing.Point(1025, 625);
        this.btnDong.Size = new System.Drawing.Size(140, 38);
        this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        this.Controls.Add(this.lblLopHoc);
        this.Controls.Add(this.cboLopHoc);
        this.Controls.Add(this.lblSoHV);
        this.Controls.Add(this.lblHuongDan);
        this.Controls.Add(this.dgvDiem);
        this.Controls.Add(this.btnTinhDiem);
        this.Controls.Add(this.btnLuuDiem);
        this.Controls.Add(this.btnDong);
    }

    #endregion
}
