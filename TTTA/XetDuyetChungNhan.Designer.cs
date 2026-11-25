using System.ComponentModel;

namespace TTTA;

partial class XetDuyetChungNhan
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    private System.Windows.Forms.Label lblLopHoc;
    private System.Windows.Forms.ComboBox cboLopHoc;
    private System.Windows.Forms.Label lblTongKet;
    private System.Windows.Forms.Label lblDieuKien;
    private System.Windows.Forms.DataGridView dgvXetDuyet;

    private System.Windows.Forms.Button btnDuyet;
    private System.Windows.Forms.Button btnHuyDuyet;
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
        this.Text = "Xét duyệt điều kiện cấp chứng nhận";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

        this.lblLopHoc = new System.Windows.Forms.Label();
        this.cboLopHoc = new System.Windows.Forms.ComboBox();
        this.lblTongKet = new System.Windows.Forms.Label();
        this.lblDieuKien = new System.Windows.Forms.Label();
        this.dgvXetDuyet = new System.Windows.Forms.DataGridView();

        this.btnDuyet = new System.Windows.Forms.Button();
        this.btnHuyDuyet = new System.Windows.Forms.Button();
        this.btnDong = new System.Windows.Forms.Button();

        this.lblLopHoc.Text = "Chọn lớp:";
        this.lblLopHoc.Location = new System.Drawing.Point(15, 24);
        this.lblLopHoc.AutoSize = true;

        this.cboLopHoc.Location = new System.Drawing.Point(110, 20);
        this.cboLopHoc.Size = new System.Drawing.Size(350, 28);
        this.cboLopHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        this.lblTongKet.Text = "Có 0 học viên đã có điểm";
        this.lblTongKet.Location = new System.Drawing.Point(480, 24);
        this.lblTongKet.AutoSize = true;
        this.lblTongKet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.lblDieuKien.Text = "Điều kiện cấp chứng nhận: lớp đã kết thúc, không bị cấm thi, ĐTB từ 5 trở lên và đã đóng đủ học phí";
        this.lblDieuKien.Location = new System.Drawing.Point(15, 60);
        this.lblDieuKien.AutoSize = true;
        this.lblDieuKien.ForeColor = System.Drawing.Color.DimGray;

        this.dgvXetDuyet.Location = new System.Drawing.Point(15, 90);
        this.dgvXetDuyet.Size = new System.Drawing.Size(1150, 520);
        this.dgvXetDuyet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.dgvXetDuyet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvXetDuyet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvXetDuyet.ReadOnly = true;
        this.dgvXetDuyet.AllowUserToAddRows = false;
        this.dgvXetDuyet.RowHeadersVisible = false;

        this.btnDuyet.Text = "Duyệt cấp chứng nhận";
        this.btnDuyet.Location = new System.Drawing.Point(15, 625);
        this.btnDuyet.Size = new System.Drawing.Size(220, 38);
        this.btnDuyet.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        this.btnDuyet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

        this.btnHuyDuyet.Text = "Hủy duyệt";
        this.btnHuyDuyet.Location = new System.Drawing.Point(245, 625);
        this.btnHuyDuyet.Size = new System.Drawing.Size(130, 38);
        this.btnHuyDuyet.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;

        this.btnDong.Text = "Đóng cửa sổ";
        this.btnDong.Location = new System.Drawing.Point(1025, 625);
        this.btnDong.Size = new System.Drawing.Size(140, 38);
        this.btnDong.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;

        this.Controls.Add(this.lblLopHoc);
        this.Controls.Add(this.cboLopHoc);
        this.Controls.Add(this.lblTongKet);
        this.Controls.Add(this.lblDieuKien);
        this.Controls.Add(this.dgvXetDuyet);
        this.Controls.Add(this.btnDuyet);
        this.Controls.Add(this.btnHuyDuyet);
        this.Controls.Add(this.btnDong);
    }

    #endregion
}