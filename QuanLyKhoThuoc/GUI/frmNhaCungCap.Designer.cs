using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    partial class frmNhaCungCap
    {
        private System.ComponentModel.IContainer components = null;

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
            this.lblTieuDe = new Label();
            this.grpThongTin = new GroupBox();
            this.lblMaNCC = new Label();
            this.txtMaNCC = new TextBox();
            this.lblTenNCC = new Label();
            this.txtTenNCC = new TextBox();
            this.lblDienThoai = new Label();
            this.txtDienThoai = new TextBox();
            this.lblDiaChi = new Label();
            this.txtDiaChi = new TextBox();
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();
            this.btnLamMoi = new Button();
            this.grpDanhSach = new GroupBox();
            this.lblTimKiem = new Label();
            this.txtTimKiem = new TextBox();
            this.dgvNhaCungCap = new DataGridView();
            this.grpThongTin.SuspendLayout();
            this.grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhaCungCap)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Location = new Point(15, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ NHÀ CUNG CẤP";
            // 
            // grpThongTin
            // 
            this.grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpThongTin.Controls.Add(this.lblMaNCC);
            this.grpThongTin.Controls.Add(this.txtMaNCC);
            this.grpThongTin.Controls.Add(this.lblTenNCC);
            this.grpThongTin.Controls.Add(this.txtTenNCC);
            this.grpThongTin.Controls.Add(this.lblDienThoai);
            this.grpThongTin.Controls.Add(this.txtDienThoai);
            this.grpThongTin.Controls.Add(this.lblDiaChi);
            this.grpThongTin.Controls.Add(this.txtDiaChi);
            this.grpThongTin.Controls.Add(this.btnThem);
            this.grpThongTin.Controls.Add(this.btnSua);
            this.grpThongTin.Controls.Add(this.btnXoa);
            this.grpThongTin.Controls.Add(this.btnLamMoi);
            this.grpThongTin.Location = new Point(12, 55);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new Size(1036, 180);
            this.grpThongTin.TabIndex = 1;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin nhà cung cấp";
            // 
            // lblMaNCC
            // 
            this.lblMaNCC.AutoSize = true;
            this.lblMaNCC.Location = new Point(20, 35);
            this.lblMaNCC.Name = "lblMaNCC";
            this.lblMaNCC.TabIndex = 0;
            this.lblMaNCC.Text = "Mã NCC:";
            // 
            // txtMaNCC
            // 
            this.txtMaNCC.Location = new Point(130, 32);
            this.txtMaNCC.MaxLength = 20;
            this.txtMaNCC.Name = "txtMaNCC";
            this.txtMaNCC.Size = new Size(280, 27);
            this.txtMaNCC.TabIndex = 1;
            // 
            // lblTenNCC
            // 
            this.lblTenNCC.AutoSize = true;
            this.lblTenNCC.Location = new Point(20, 75);
            this.lblTenNCC.Name = "lblTenNCC";
            this.lblTenNCC.TabIndex = 2;
            this.lblTenNCC.Text = "Tên nhà cung cấp:";
            // 
            // txtTenNCC
            // 
            this.txtTenNCC.Location = new Point(130, 72);
            this.txtTenNCC.MaxLength = 150;
            this.txtTenNCC.Name = "txtTenNCC";
            this.txtTenNCC.Size = new Size(280, 27);
            this.txtTenNCC.TabIndex = 3;
            // 
            // lblDienThoai
            // 
            this.lblDienThoai.AutoSize = true;
            this.lblDienThoai.Location = new Point(600, 35);
            this.lblDienThoai.Name = "lblDienThoai";
            this.lblDienThoai.TabIndex = 4;
            this.lblDienThoai.Text = "Điện thoại:";
            // 
            // txtDienThoai
            // 
            this.txtDienThoai.Location = new Point(710, 32);
            this.txtDienThoai.MaxLength = 20;
            this.txtDienThoai.Name = "txtDienThoai";
            this.txtDienThoai.Size = new Size(280, 27);
            this.txtDienThoai.TabIndex = 5;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Location = new Point(600, 75);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.TabIndex = 6;
            this.lblDiaChi.Text = "Địa chỉ:";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new Point(710, 72);
            this.txtDiaChi.MaxLength = 200;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new Size(280, 27);
            this.txtDiaChi.TabIndex = 7;
            // 
            // btnThem
            // 
            this.btnThem.Location = new Point(130, 125);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new Size(110, 35);
            this.btnThem.TabIndex = 8;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new Point(250, 125);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new Size(110, 35);
            this.btnSua.TabIndex = 9;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new Point(370, 125);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new Size(110, 35);
            this.btnXoa.TabIndex = 10;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new Point(490, 125);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new Size(110, 35);
            this.btnLamMoi.TabIndex = 11;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // grpDanhSach
            // 
            this.grpDanhSach.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.grpDanhSach.Controls.Add(this.lblTimKiem);
            this.grpDanhSach.Controls.Add(this.txtTimKiem);
            this.grpDanhSach.Controls.Add(this.dgvNhaCungCap);
            this.grpDanhSach.Location = new Point(12, 245);
            this.grpDanhSach.Name = "grpDanhSach";
            this.grpDanhSach.Size = new Size(1036, 445);
            this.grpDanhSach.TabIndex = 2;
            this.grpDanhSach.TabStop = false;
            this.grpDanhSach.Text = "Danh sách nhà cung cấp";
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new Point(20, 35);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new Point(130, 32);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new Size(400, 27);
            this.txtTimKiem.TabIndex = 1;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // dgvNhaCungCap
            // 
            this.dgvNhaCungCap.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvNhaCungCap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvNhaCungCap.Location = new Point(15, 75);
            this.dgvNhaCungCap.Name = "dgvNhaCungCap";
            this.dgvNhaCungCap.Size = new Size(1006, 355);
            this.dgvNhaCungCap.TabIndex = 2;
            this.dgvNhaCungCap.CellClick += new DataGridViewCellEventHandler(this.dgvNhaCungCap_CellClick);
            this.dgvNhaCungCap.DataBindingComplete += new DataGridViewBindingCompleteEventHandler(this.dgvNhaCungCap_DataBindingComplete);
            // 
            // frmNhaCungCap
            // 
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1060, 700);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.grpDanhSach);
            this.Name = "frmNhaCungCap";
            this.Text = "Quản lý nhà cung cấp";
            this.Load += new System.EventHandler(this.frmNhaCungCap_Load);
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.grpDanhSach.ResumeLayout(false);
            this.grpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhaCungCap)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label lblMaNCC;
        private TextBox txtMaNCC;
        private Label lblTenNCC;
        private TextBox txtTenNCC;
        private Label lblDienThoai;
        private TextBox txtDienThoai;
        private Label lblDiaChi;
        private TextBox txtDiaChi;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private GroupBox grpDanhSach;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private DataGridView dgvNhaCungCap;
    }
}
