using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    partial class frmThongKe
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
            this.tabControl1 = new TabControl();
            this.tabPageLichSu = new TabPage();
            this.lblTuNgay = new Label();
            this.dtpTuNgay = new DateTimePicker();
            this.lblDenNgay = new Label();
            this.dtpDenNgay = new DateTimePicker();
            this.btnLoc = new Button();
            this.splitContainer2 = new SplitContainer();
            this.dgvHoaDon = new DataGridView();
            this.dgvChiTietHoaDon = new DataGridView();
            this.tabPageThongKe = new TabPage();
            this.lblTuNgayTK = new Label();
            this.dtpTuNgayTK = new DateTimePicker();
            this.lblDenNgayTK = new Label();
            this.dtpDenNgayTK = new DateTimePicker();
            this.btnThongKe = new Button();
            this.lblTongSoHoaDon = new Label();
            this.lblTongDoanhThu = new Label();
            this.lblTongLoiNhuan = new Label();
            this.dgvThongKeTheoNgay = new DataGridView();
            this.tabControl1.SuspendLayout();
            this.tabPageLichSu.SuspendLayout();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietHoaDon)).BeginInit();
            this.tabPageThongKe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKeTheoNgay)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Location = new Point(15, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "THỐNG KÊ & LỊCH SỬ HÓA ĐƠN";
            // 
            // tabControl1
            // 
            this.tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.tabControl1.Controls.Add(this.tabPageLichSu);
            this.tabControl1.Controls.Add(this.tabPageThongKe);
            this.tabControl1.Location = new Point(12, 50);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new Size(1036, 655);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPageLichSu
            // 
            this.tabPageLichSu.Controls.Add(this.lblTuNgay);
            this.tabPageLichSu.Controls.Add(this.dtpTuNgay);
            this.tabPageLichSu.Controls.Add(this.lblDenNgay);
            this.tabPageLichSu.Controls.Add(this.dtpDenNgay);
            this.tabPageLichSu.Controls.Add(this.btnLoc);
            this.tabPageLichSu.Controls.Add(this.splitContainer2);
            this.tabPageLichSu.Location = new Point(4, 29);
            this.tabPageLichSu.Name = "tabPageLichSu";
            this.tabPageLichSu.Size = new Size(1028, 622);
            this.tabPageLichSu.TabIndex = 0;
            this.tabPageLichSu.Text = "Lịch sử đơn hàng";
            this.tabPageLichSu.UseVisualStyleBackColor = true;
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new Point(15, 20);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Format = DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new Point(85, 17);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new Size(130, 27);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new Point(230, 20);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Format = DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new Point(300, 17);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new Size(130, 27);
            this.dtpDenNgay.TabIndex = 3;
            // 
            // btnLoc
            // 
            this.btnLoc.Location = new Point(450, 12);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new Size(100, 35);
            this.btnLoc.TabIndex = 4;
            this.btnLoc.Text = "Lọc";
            this.btnLoc.UseVisualStyleBackColor = true;
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);
            // 
            // splitContainer2
            // 
            this.splitContainer2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.splitContainer2.Location = new Point(12, 55);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.dgvHoaDon);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.dgvChiTietHoaDon);
            this.splitContainer2.Size = new Size(1012, 555);
            this.splitContainer2.SplitterDistance = 250;
            this.splitContainer2.TabIndex = 5;
            // 
            // dgvHoaDon
            // 
            this.dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvHoaDon.Dock = DockStyle.Fill;
            this.dgvHoaDon.Location = new Point(0, 0);
            this.dgvHoaDon.Name = "dgvHoaDon";
            this.dgvHoaDon.Size = new Size(1012, 250);
            this.dgvHoaDon.TabIndex = 0;
            this.dgvHoaDon.CellClick += new DataGridViewCellEventHandler(this.dgvHoaDon_CellClick);
            this.dgvHoaDon.DataBindingComplete += new DataGridViewBindingCompleteEventHandler(this.dgvHoaDon_DataBindingComplete);
            // 
            // dgvChiTietHoaDon
            // 
            this.dgvChiTietHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvChiTietHoaDon.Dock = DockStyle.Fill;
            this.dgvChiTietHoaDon.Location = new Point(0, 0);
            this.dgvChiTietHoaDon.Name = "dgvChiTietHoaDon";
            this.dgvChiTietHoaDon.Size = new Size(1012, 301);
            this.dgvChiTietHoaDon.TabIndex = 0;
            this.dgvChiTietHoaDon.DataBindingComplete += new DataGridViewBindingCompleteEventHandler(this.dgvChiTietHoaDon_DataBindingComplete);
            // 
            // tabPageThongKe
            // 
            this.tabPageThongKe.Controls.Add(this.lblTuNgayTK);
            this.tabPageThongKe.Controls.Add(this.dtpTuNgayTK);
            this.tabPageThongKe.Controls.Add(this.lblDenNgayTK);
            this.tabPageThongKe.Controls.Add(this.dtpDenNgayTK);
            this.tabPageThongKe.Controls.Add(this.btnThongKe);
            this.tabPageThongKe.Controls.Add(this.lblTongSoHoaDon);
            this.tabPageThongKe.Controls.Add(this.lblTongDoanhThu);
            this.tabPageThongKe.Controls.Add(this.lblTongLoiNhuan);
            this.tabPageThongKe.Controls.Add(this.dgvThongKeTheoNgay);
            this.tabPageThongKe.Location = new Point(4, 29);
            this.tabPageThongKe.Name = "tabPageThongKe";
            this.tabPageThongKe.Size = new Size(1028, 622);
            this.tabPageThongKe.TabIndex = 1;
            this.tabPageThongKe.Text = "Thống kê doanh thu";
            this.tabPageThongKe.UseVisualStyleBackColor = true;
            // 
            // lblTuNgayTK
            // 
            this.lblTuNgayTK.AutoSize = true;
            this.lblTuNgayTK.Location = new Point(15, 20);
            this.lblTuNgayTK.Name = "lblTuNgayTK";
            this.lblTuNgayTK.TabIndex = 0;
            this.lblTuNgayTK.Text = "Từ ngày:";
            // 
            // dtpTuNgayTK
            // 
            this.dtpTuNgayTK.Format = DateTimePickerFormat.Short;
            this.dtpTuNgayTK.Location = new Point(110, 17);
            this.dtpTuNgayTK.Name = "dtpTuNgayTK";
            this.dtpTuNgayTK.Size = new Size(130, 27);
            this.dtpTuNgayTK.TabIndex = 1;
            // 
            // lblDenNgayTK
            // 
            this.lblDenNgayTK.AutoSize = true;
            this.lblDenNgayTK.Location = new Point(255, 20);
            this.lblDenNgayTK.Name = "lblDenNgayTK";
            this.lblDenNgayTK.TabIndex = 2;
            this.lblDenNgayTK.Text = "Đến ngày:";
            // 
            // dtpDenNgayTK
            // 
            this.dtpDenNgayTK.Format = DateTimePickerFormat.Short;
            this.dtpDenNgayTK.Location = new Point(330, 17);
            this.dtpDenNgayTK.Name = "dtpDenNgayTK";
            this.dtpDenNgayTK.Size = new Size(130, 27);
            this.dtpDenNgayTK.TabIndex = 3;
            // 
            // btnThongKe
            // 
            this.btnThongKe.Location = new Point(480, 12);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new Size(110, 35);
            this.btnThongKe.TabIndex = 4;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // lblTongSoHoaDon
            // 
            this.lblTongSoHoaDon.AutoSize = true;
            this.lblTongSoHoaDon.Location = new Point(20, 75);
            this.lblTongSoHoaDon.Name = "lblTongSoHoaDon";
            this.lblTongSoHoaDon.TabIndex = 5;
            this.lblTongSoHoaDon.Text = "Tổng số hóa đơn: 0";
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.AutoSize = true;
            this.lblTongDoanhThu.Location = new Point(340, 75);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.TabIndex = 6;
            this.lblTongDoanhThu.Text = "Tổng doanh thu: 0 đ";
            // 
            // lblTongLoiNhuan
            // 
            this.lblTongLoiNhuan.AutoSize = true;
            this.lblTongLoiNhuan.Location = new Point(700, 75);
            this.lblTongLoiNhuan.Name = "lblTongLoiNhuan";
            this.lblTongLoiNhuan.TabIndex = 7;
            this.lblTongLoiNhuan.Text = "Tổng lợi nhuận ước tính: 0 đ";
            // 
            // dgvThongKeTheoNgay
            // 
            this.dgvThongKeTheoNgay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvThongKeTheoNgay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvThongKeTheoNgay.Location = new Point(15, 120);
            this.dgvThongKeTheoNgay.Name = "dgvThongKeTheoNgay";
            this.dgvThongKeTheoNgay.Size = new Size(998, 475);
            this.dgvThongKeTheoNgay.TabIndex = 8;
            this.dgvThongKeTheoNgay.DataBindingComplete += new DataGridViewBindingCompleteEventHandler(this.dgvThongKeTheoNgay_DataBindingComplete);
            // 
            // frmThongKe
            // 
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1060, 720);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmThongKe";
            this.Text = "Thống kê & lịch sử hóa đơn";
            this.Load += new System.EventHandler(this.frmThongKe_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPageLichSu.ResumeLayout(false);
            this.tabPageLichSu.PerformLayout();
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            this.splitContainer2.EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietHoaDon)).EndInit();
            this.tabPageThongKe.ResumeLayout(false);
            this.tabPageThongKe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKeTheoNgay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private TabControl tabControl1;
        private TabPage tabPageLichSu;
        private Label lblTuNgay;
        private DateTimePicker dtpTuNgay;
        private Label lblDenNgay;
        private DateTimePicker dtpDenNgay;
        private Button btnLoc;
        private SplitContainer splitContainer2;
        private DataGridView dgvHoaDon;
        private DataGridView dgvChiTietHoaDon;
        private TabPage tabPageThongKe;
        private Label lblTuNgayTK;
        private DateTimePicker dtpTuNgayTK;
        private Label lblDenNgayTK;
        private DateTimePicker dtpDenNgayTK;
        private Button btnThongKe;
        private Label lblTongSoHoaDon;
        private Label lblTongDoanhThu;
        private Label lblTongLoiNhuan;
        private DataGridView dgvThongKeTheoNgay;
    }
}
