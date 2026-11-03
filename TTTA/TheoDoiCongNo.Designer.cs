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
        this.grpBoLoc.Size = new System.Drawing.Size(910, 75);

        //chon lop hoc
        this.lblLop.Text = "Lớp học:";
        this.lblLop.Location = new System.Drawing.Point(15, 32);
        this.lblLop.AutoSize = true;
        this.cboLopHoc.Location = new System.Drawing.Point(75, 28);
        this.cboLopHoc.Size = new System.Drawing.Size(160, 25);
        this.cboLopHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        //o tim kiem ten hoac sdt
        this.lblTim.Text = "Tìm tên/SĐT:";
        this.lblTim.Location = new System.Drawing.Point(250, 32);
        this.lblTim.AutoSize = true;
        this.txtTimKiem.Location = new System.Drawing.Point(340, 28);
        this.txtTimKiem.Size = new System.Drawing.Size(150, 25);

        //chon tinh trang no
        this.lblTinhTrang.Text = "Tình trạng:";
        this.lblTinhTrang.Location = new System.Drawing.Point(505, 32);
        this.lblTinhTrang.AutoSize = true;
        this.cboTinhTrang.Location = new System.Drawing.Point(575, 28);
        this.cboTinhTrang.Size = new System.Drawing.Size(120, 25);
        this.cboTinhTrang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        //nut loc va bo loc
        this.btnLoc.Text = "Lọc danh sách";
        this.btnLoc.Location = new System.Drawing.Point(710, 26);
        this.btnLoc.Size = new System.Drawing.Size(95, 30);

        this.btnBoLoc.Text = "Bỏ lọc";
        this.btnBoLoc.Location = new System.Drawing.Point(815, 26);
        this.btnBoLoc.Size = new System.Drawing.Size(80, 30);

        this.grpBoLoc.Controls.Add(this.lblLop);
        this.grpBoLoc.Controls.Add(this.cboLopHoc);
        this.grpBoLoc.Controls.Add(this.lblTim);
        this.grpBoLoc.Controls.Add(this.txtTimKiem);
        this.grpBoLoc.Controls.Add(this.lblTinhTrang);
        this.grpBoLoc.Controls.Add(this.cboTinhTrang);
        this.grpBoLoc.Controls.Add(this.btnLoc);
        this.grpBoLoc.Controls.Add(this.btnBoLoc);

        //thiet lap cua so form
        this.ClientSize = new System.Drawing.Size(940, 560);
        this.Controls.Add(this.grpBoLoc);
        this.Text = "Theo dõi và đôn đốc công nợ học phí";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
    }

    #endregion
}