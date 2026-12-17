using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    partial class frmNhapThuoc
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
            this.lblMaPN = new Label();
            this.grpThongTin = new GroupBox();
            this.lblNhanVien = new Label();
            this.txtNhanVien = new TextBox();
            this.lblNgayNhap = new Label();
            this.dtpNgayNhap = new DateTimePicker();
            this.lblNhaCungCap = new Label();
            this.cb_NhaCungCap = new ComboBox();
            this.lblGhiChu = new Label();
            this.txtGhiChu = new TextBox();
            this.grpThemDong = new GroupBox();
            this.lblThuoc = new Label();
            this.cb_Thuoc = new ComboBox();
            this.lblSoLo = new Label();
            this.txtSoLo = new TextBox();
            this.lblHanSuDung = new Label();
            this.dtpHanSuDung = new DateTimePicker();
            this.lblSoLuong = new Label();
            this.nudSoLuong = new NumericUpDown();
            this.lblGiaNhap = new Label();
            this.txtGiaNhap = new TextBox();
            this.btnThemVaoPhieu = new Button();
            this.btnXoaDong = new Button();
            this.grpChiTiet = new GroupBox();
            this.dgvChiTietNhap = new DataGridView();
            this.lblTongTienNhap = new Label();
            this.btnHoanTatNhap = new Button();
            this.grpThongTin.SuspendLayout();
            this.grpThemDong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            this.grpChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietNhap)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Location = new Point(15, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "LẬP PHIẾU NHẬP KHO";
            // 
            // lblMaPN
            // 
            this.lblMaPN.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblMaPN.AutoSize = true;
            this.lblMaPN.Location = new Point(880, 16);
            this.lblMaPN.Name = "lblMaPN";
            this.lblMaPN.TabIndex = 1;
            this.lblMaPN.Text = "Mã phiếu: PN003";
            // 
            // grpThongTin
            // 
            this.grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpThongTin.Controls.Add(this.lblNhanVien);
            this.grpThongTin.Controls.Add(this.txtNhanVien);
            this.grpThongTin.Controls.Add(this.lblNgayNhap);
            this.grpThongTin.Controls.Add(this.dtpNgayNhap);
            this.grpThongTin.Controls.Add(this.lblNhaCungCap);
            this.grpThongTin.Controls.Add(this.cb_NhaCungCap);
            this.grpThongTin.Controls.Add(this.lblGhiChu);
            this.grpThongTin.Controls.Add(this.txtGhiChu);
            this.grpThongTin.Location = new Point(12, 55);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new Size(1036, 150);
            this.grpThongTin.TabIndex = 2;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin phiếu nhập";
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.Location = new Point(20, 35);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.TabIndex = 0;
            this.lblNhanVien.Text = "Nhân viên lập:";
            // 
            // txtNhanVien
            // 
            this.txtNhanVien.Location = new Point(130, 32);
            this.txtNhanVien.Name = "txtNhanVien";
            this.txtNhanVien.ReadOnly = true;
            this.txtNhanVien.Size = new Size(260, 27);
            this.txtNhanVien.TabIndex = 1;
            this.txtNhanVien.TabStop = false;
            // 
            // lblNgayNhap
            // 
            this.lblNgayNhap.AutoSize = true;
            this.lblNgayNhap.Location = new Point(430, 35);
            this.lblNgayNhap.Name = "lblNgayNhap";
            this.lblNgayNhap.TabIndex = 2;
            this.lblNgayNhap.Text = "Ngày nhập:";
            // 
            // dtpNgayNhap
            // 
            this.dtpNgayNhap.Format = DateTimePickerFormat.Short;
            this.dtpNgayNhap.Location = new Point(540, 32);
            this.dtpNgayNhap.Name = "dtpNgayNhap";
            this.dtpNgayNhap.Size = new Size(150, 27);
            this.dtpNgayNhap.TabIndex = 3;
            // 
            // lblNhaCungCap
            // 
            this.lblNhaCungCap.AutoSize = true;
            this.lblNhaCungCap.Location = new Point(20, 80);
            this.lblNhaCungCap.Name = "lblNhaCungCap";
            this.lblNhaCungCap.TabIndex = 4;
            this.lblNhaCungCap.Text = "Nhà cung cấp:";
            // 
            // cb_NhaCungCap
            // 
            this.cb_NhaCungCap.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cb_NhaCungCap.FormattingEnabled = true;
            this.cb_NhaCungCap.Location = new Point(130, 77);
            this.cb_NhaCungCap.Name = "cb_NhaCungCap";
            this.cb_NhaCungCap.Size = new Size(260, 28);
            this.cb_NhaCungCap.TabIndex = 5;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new Point(430, 80);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.TabIndex = 6;
            this.lblGhiChu.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new Point(540, 77);
            this.txtGhiChu.MaxLength = 200;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new Size(480, 27);
            this.txtGhiChu.TabIndex = 7;
            // 
            // grpThemDong
            // 
            this.grpThemDong.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpThemDong.Controls.Add(this.lblThuoc);
            this.grpThemDong.Controls.Add(this.cb_Thuoc);
            this.grpThemDong.Controls.Add(this.lblSoLo);
            this.grpThemDong.Controls.Add(this.txtSoLo);
            this.grpThemDong.Controls.Add(this.lblHanSuDung);
            this.grpThemDong.Controls.Add(this.dtpHanSuDung);
            this.grpThemDong.Controls.Add(this.lblSoLuong);
            this.grpThemDong.Controls.Add(this.nudSoLuong);
            this.grpThemDong.Controls.Add(this.lblGiaNhap);
            this.grpThemDong.Controls.Add(this.txtGiaNhap);
            this.grpThemDong.Controls.Add(this.btnThemVaoPhieu);
            this.grpThemDong.Controls.Add(this.btnXoaDong);
            this.grpThemDong.Location = new Point(12, 215);
            this.grpThemDong.Name = "grpThemDong";
            this.grpThemDong.Size = new Size(1036, 120);
            this.grpThemDong.TabIndex = 3;
            this.grpThemDong.TabStop = false;
            this.grpThemDong.Text = "Thêm dòng thuốc nhập";
            // 
            // lblThuoc
            // 
            this.lblThuoc.AutoSize = true;
            this.lblThuoc.Location = new Point(20, 33);
            this.lblThuoc.Name = "lblThuoc";
            this.lblThuoc.TabIndex = 0;
            this.lblThuoc.Text = "Thuốc:";
            // 
            // cb_Thuoc
            // 
            this.cb_Thuoc.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cb_Thuoc.FormattingEnabled = true;
            this.cb_Thuoc.Location = new Point(90, 30);
            this.cb_Thuoc.Name = "cb_Thuoc";
            this.cb_Thuoc.Size = new Size(260, 28);
            this.cb_Thuoc.TabIndex = 1;
            // 
            // lblSoLo
            // 
            this.lblSoLo.AutoSize = true;
            this.lblSoLo.Location = new Point(370, 33);
            this.lblSoLo.Name = "lblSoLo";
            this.lblSoLo.TabIndex = 2;
            this.lblSoLo.Text = "Số lô NSX:";
            // 
            // txtSoLo
            // 
            this.txtSoLo.Location = new Point(430, 30);
            this.txtSoLo.MaxLength = 50;
            this.txtSoLo.Name = "txtSoLo";
            this.txtSoLo.Size = new Size(100, 27);
            this.txtSoLo.TabIndex = 3;
            // 
            // lblHanSuDung
            // 
            this.lblHanSuDung.AutoSize = true;
            this.lblHanSuDung.Location = new Point(550, 33);
            this.lblHanSuDung.Name = "lblHanSuDung";
            this.lblHanSuDung.Size = new Size(87, 20);
            this.lblHanSuDung.TabIndex = 4;
            this.lblHanSuDung.Text = "Hạn sử dụng:";
            // 
            // dtpHanSuDung
            // 
            this.dtpHanSuDung.Format = DateTimePickerFormat.Short;
            this.dtpHanSuDung.Location = new Point(650, 30);
            this.dtpHanSuDung.Name = "dtpHanSuDung";
            this.dtpHanSuDung.Size = new Size(150, 27);
            this.dtpHanSuDung.TabIndex = 5;
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new Point(20, 75);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.TabIndex = 6;
            this.lblSoLuong.Text = "Số lượng nhập:";
            // 
            // nudSoLuong
            // 
            this.nudSoLuong.Location = new Point(120, 72);
            this.nudSoLuong.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new Size(80, 27);
            this.nudSoLuong.TabIndex = 7;
            this.nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblGiaNhap
            // 
            this.lblGiaNhap.AutoSize = true;
            this.lblGiaNhap.Location = new Point(220, 75);
            this.lblGiaNhap.Name = "lblGiaNhap";
            this.lblGiaNhap.TabIndex = 8;
            this.lblGiaNhap.Text = "Giá nhập:";
            // 
            // txtGiaNhap
            // 
            this.txtGiaNhap.Location = new Point(290, 72);
            this.txtGiaNhap.MaxLength = 20;
            this.txtGiaNhap.Name = "txtGiaNhap";
            this.txtGiaNhap.Size = new Size(120, 27);
            this.txtGiaNhap.TabIndex = 9;
            // 
            // btnThemVaoPhieu
            // 
            this.btnThemVaoPhieu.Location = new Point(440, 68);
            this.btnThemVaoPhieu.Name = "btnThemVaoPhieu";
            this.btnThemVaoPhieu.Size = new Size(135, 35);
            this.btnThemVaoPhieu.TabIndex = 10;
            this.btnThemVaoPhieu.Text = "Thêm vào phiếu";
            this.btnThemVaoPhieu.UseVisualStyleBackColor = true;
            this.btnThemVaoPhieu.Click += new System.EventHandler(this.btnThemVaoPhieu_Click);
            // 
            // btnXoaDong
            // 
            this.btnXoaDong.Location = new Point(590, 68);
            this.btnXoaDong.Name = "btnXoaDong";
            this.btnXoaDong.Size = new Size(110, 35);
            this.btnXoaDong.TabIndex = 11;
            this.btnXoaDong.Text = "Xóa dòng";
            this.btnXoaDong.UseVisualStyleBackColor = true;
            this.btnXoaDong.Click += new System.EventHandler(this.btnXoaDong_Click);
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.grpChiTiet.Controls.Add(this.dgvChiTietNhap);
            this.grpChiTiet.Location = new Point(12, 345);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new Size(1036, 275);
            this.grpChiTiet.TabIndex = 4;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Chi tiết phiếu nhập (tạm)";
            // 
            // dgvChiTietNhap
            // 
            this.dgvChiTietNhap.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvChiTietNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvChiTietNhap.Location = new Point(15, 30);
            this.dgvChiTietNhap.Name = "dgvChiTietNhap";
            this.dgvChiTietNhap.Size = new Size(1006, 230);
            this.dgvChiTietNhap.TabIndex = 0;
            this.dgvChiTietNhap.DataBindingComplete += new DataGridViewBindingCompleteEventHandler(this.dgvChiTietNhap_DataBindingComplete);
            // 
            // lblTongTienNhap
            // 
            this.lblTongTienNhap.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.lblTongTienNhap.AutoSize = true;
            this.lblTongTienNhap.Location = new Point(580, 637);
            this.lblTongTienNhap.Name = "lblTongTienNhap";
            this.lblTongTienNhap.TabIndex = 5;
            this.lblTongTienNhap.Text = "Tổng tiền nhập: 0 đ";
            // 
            // btnHoanTatNhap
            // 
            this.btnHoanTatNhap.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnHoanTatNhap.Location = new Point(880, 625);
            this.btnHoanTatNhap.Name = "btnHoanTatNhap";
            this.btnHoanTatNhap.Size = new Size(165, 40);
            this.btnHoanTatNhap.TabIndex = 6;
            this.btnHoanTatNhap.Text = "Hoàn tất nhập kho";
            this.btnHoanTatNhap.UseVisualStyleBackColor = true;
            this.btnHoanTatNhap.Click += new System.EventHandler(this.btnHoanTatNhap_Click);
            // 
            // frmNhapThuoc
            // 
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1060, 720);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblMaPN);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.grpThemDong);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.lblTongTienNhap);
            this.Controls.Add(this.btnHoanTatNhap);
            this.Name = "frmNhapThuoc";
            this.Text = "Lập phiếu nhập kho";
            this.Load += new System.EventHandler(this.frmNhapThuoc_Load);
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.grpThemDong.ResumeLayout(false);
            this.grpThemDong.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            this.grpChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietNhap)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblMaPN;
        private GroupBox grpThongTin;
        private Label lblNhanVien;
        private TextBox txtNhanVien;
        private Label lblNgayNhap;
        private DateTimePicker dtpNgayNhap;
        private Label lblNhaCungCap;
        private ComboBox cb_NhaCungCap;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private GroupBox grpThemDong;
        private Label lblThuoc;
        private ComboBox cb_Thuoc;
        private Label lblSoLo;
        private TextBox txtSoLo;
        private Label lblHanSuDung;
        private DateTimePicker dtpHanSuDung;
        private Label lblSoLuong;
        private NumericUpDown nudSoLuong;
        private Label lblGiaNhap;
        private TextBox txtGiaNhap;
        private Button btnThemVaoPhieu;
        private Button btnXoaDong;
        private GroupBox grpChiTiet;
        private DataGridView dgvChiTietNhap;
        private Label lblTongTienNhap;
        private Button btnHoanTatNhap;
    }
}
