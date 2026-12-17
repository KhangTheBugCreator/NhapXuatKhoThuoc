using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    partial class frmBanThuoc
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
            this.splitContainer1 = new SplitContainer();
            this.lblTimKiem = new Label();
            this.txtTimKiem = new TextBox();
            this.lblLocCheDo = new Label();
            this.cb_LocCheDo = new ComboBox();
            this.dgvThuocKhaDung = new DataGridView();
            this.lblSoLuongMua = new Label();
            this.nudSoLuongMua = new NumericUpDown();
            this.btnThemVaoGio = new Button();
            this.dgvGioHang = new DataGridView();
            this.lblPhuongThuc = new Label();
            this.cb_PhuongThuc = new ComboBox();
            this.btnXoaDongGio = new Button();
            this.lblTongTien = new Label();
            this.btnThanhToan = new Button();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThuocKhaDung)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongMua)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Location = new Point(15, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "BÁN THUỐC";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.splitContainer1.FixedPanel = FixedPanel.Panel1;
            this.splitContainer1.Location = new Point(12, 50);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = Orientation.Vertical;
            this.splitContainer1.Panel1.Controls.Add(this.lblTimKiem);
            this.splitContainer1.Panel1.Controls.Add(this.txtTimKiem);
            this.splitContainer1.Panel1.Controls.Add(this.lblLocCheDo);
            this.splitContainer1.Panel1.Controls.Add(this.cb_LocCheDo);
            this.splitContainer1.Panel1.Controls.Add(this.dgvThuocKhaDung);
            this.splitContainer1.Panel1.Controls.Add(this.lblSoLuongMua);
            this.splitContainer1.Panel1.Controls.Add(this.nudSoLuongMua);
            this.splitContainer1.Panel1.Controls.Add(this.btnThemVaoGio);
            this.splitContainer1.Panel2.Controls.Add(this.dgvGioHang);
            this.splitContainer1.Panel2.Controls.Add(this.lblPhuongThuc);
            this.splitContainer1.Panel2.Controls.Add(this.cb_PhuongThuc);
            this.splitContainer1.Panel2.Controls.Add(this.btnXoaDongGio);
            this.splitContainer1.Panel2.Controls.Add(this.lblTongTien);
            this.splitContainer1.Panel2.Controls.Add(this.btnThanhToan);
            this.splitContainer1.Panel1MinSize = 300;
            this.splitContainer1.Panel2MinSize = 300;
            this.splitContainer1.Size = new Size(1036, 655);
            this.splitContainer1.SplitterDistance = 466;
            this.splitContainer1.TabIndex = 1;
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new Point(10, 15);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm theo tên/hoạt chất:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new Point(180, 12);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new Size(276, 27);
            this.txtTimKiem.TabIndex = 1;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // lblLocCheDo
            // 
            this.lblLocCheDo.AutoSize = true;
            this.lblLocCheDo.Location = new Point(10, 55);
            this.lblLocCheDo.Name = "lblLocCheDo";
            this.lblLocCheDo.TabIndex = 2;
            this.lblLocCheDo.Text = "Chế độ:";
            // 
            // cb_LocCheDo
            // 
            this.cb_LocCheDo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cb_LocCheDo.FormattingEnabled = true;
            this.cb_LocCheDo.Items.AddRange(new object[] {
            "Tất cả",
            "Bảo hiểm y tế",
            "Dịch vụ"});
            this.cb_LocCheDo.Location = new Point(90, 52);
            this.cb_LocCheDo.Name = "cb_LocCheDo";
            this.cb_LocCheDo.Size = new Size(200, 28);
            this.cb_LocCheDo.TabIndex = 3;
            this.cb_LocCheDo.SelectedIndexChanged += new System.EventHandler(this.cb_LocCheDo_SelectedIndexChanged);
            // 
            // dgvThuocKhaDung
            // 
            this.dgvThuocKhaDung.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvThuocKhaDung.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvThuocKhaDung.Location = new Point(10, 95);
            this.dgvThuocKhaDung.Name = "dgvThuocKhaDung";
            this.dgvThuocKhaDung.Size = new Size(446, 455);
            this.dgvThuocKhaDung.TabIndex = 4;
            this.dgvThuocKhaDung.DataBindingComplete += new DataGridViewBindingCompleteEventHandler(this.dgvThuocKhaDung_DataBindingComplete);
            // 
            // lblSoLuongMua
            // 
            this.lblSoLuongMua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblSoLuongMua.AutoSize = true;
            this.lblSoLuongMua.Location = new Point(10, 570);
            this.lblSoLuongMua.Name = "lblSoLuongMua";
            this.lblSoLuongMua.TabIndex = 5;
            this.lblSoLuongMua.Text = "Số lượng mua:";
            // 
            // nudSoLuongMua
            // 
            this.nudSoLuongMua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.nudSoLuongMua.Location = new Point(120, 567);
            this.nudSoLuongMua.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudSoLuongMua.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSoLuongMua.Name = "nudSoLuongMua";
            this.nudSoLuongMua.Size = new Size(80, 27);
            this.nudSoLuongMua.TabIndex = 6;
            this.nudSoLuongMua.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnThemVaoGio
            // 
            this.btnThemVaoGio.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnThemVaoGio.Location = new Point(250, 563);
            this.btnThemVaoGio.Name = "btnThemVaoGio";
            this.btnThemVaoGio.Size = new Size(135, 35);
            this.btnThemVaoGio.TabIndex = 7;
            this.btnThemVaoGio.Text = "Thêm vào giỏ";
            this.btnThemVaoGio.UseVisualStyleBackColor = true;
            this.btnThemVaoGio.Click += new System.EventHandler(this.btnThemVaoGio_Click);
            // 
            // dgvGioHang
            // 
            this.dgvGioHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvGioHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvGioHang.Location = new Point(10, 10);
            this.dgvGioHang.Name = "dgvGioHang";
            this.dgvGioHang.Size = new Size(546, 440);
            this.dgvGioHang.TabIndex = 0;
            this.dgvGioHang.DataBindingComplete += new DataGridViewBindingCompleteEventHandler(this.dgvGioHang_DataBindingComplete);
            // 
            // lblPhuongThuc
            // 
            this.lblPhuongThuc.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblPhuongThuc.AutoSize = true;
            this.lblPhuongThuc.Location = new Point(10, 465);
            this.lblPhuongThuc.Name = "lblPhuongThuc";
            this.lblPhuongThuc.TabIndex = 1;
            this.lblPhuongThuc.Text = "Phương thức thanh toán:";
            // 
            // cb_PhuongThuc
            // 
            this.cb_PhuongThuc.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.cb_PhuongThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cb_PhuongThuc.FormattingEnabled = true;
            this.cb_PhuongThuc.Items.AddRange(new object[] {
            "Tiền mặt",
            "Chuyển khoản"});
            this.cb_PhuongThuc.Location = new Point(200, 462);
            this.cb_PhuongThuc.Name = "cb_PhuongThuc";
            this.cb_PhuongThuc.Size = new Size(160, 28);
            this.cb_PhuongThuc.TabIndex = 2;
            // 
            // btnXoaDongGio
            // 
            this.btnXoaDongGio.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnXoaDongGio.Location = new Point(380, 458);
            this.btnXoaDongGio.Name = "btnXoaDongGio";
            this.btnXoaDongGio.Size = new Size(110, 35);
            this.btnXoaDongGio.TabIndex = 3;
            this.btnXoaDongGio.Text = "Xóa dòng";
            this.btnXoaDongGio.UseVisualStyleBackColor = true;
            this.btnXoaDongGio.Click += new System.EventHandler(this.btnXoaDongGio_Click);
            // 
            // lblTongTien
            // 
            this.lblTongTien.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Location = new Point(10, 515);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.TabIndex = 4;
            this.lblTongTien.Text = "Tổng tiền: 0 đ";
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnThanhToan.Location = new Point(380, 512);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new Size(175, 40);
            this.btnThanhToan.TabIndex = 5;
            this.btnThanhToan.Text = "Thanh toán & Xuất hóa đơn";
            this.btnThanhToan.UseVisualStyleBackColor = true;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // frmBanThuoc
            // 
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1060, 720);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.splitContainer1);
            this.Name = "frmBanThuoc";
            this.Text = "Bán thuốc";
            this.Load += new System.EventHandler(this.frmBanThuoc_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            this.splitContainer1.EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThuocKhaDung)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuongMua)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private SplitContainer splitContainer1;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Label lblLocCheDo;
        private ComboBox cb_LocCheDo;
        private DataGridView dgvThuocKhaDung;
        private Label lblSoLuongMua;
        private NumericUpDown nudSoLuongMua;
        private Button btnThemVaoGio;
        private DataGridView dgvGioHang;
        private Label lblPhuongThuc;
        private ComboBox cb_PhuongThuc;
        private Button btnXoaDongGio;
        private Label lblTongTien;
        private Button btnThanhToan;
    }
}
