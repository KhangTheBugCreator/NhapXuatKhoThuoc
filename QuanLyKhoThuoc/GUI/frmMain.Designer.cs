using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    partial class frmMain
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
            this.pnlMenu = new Panel();
            this.lblMenuTitle = new Label();
            this.btnThuoc = new Button();
            this.btnLoThuoc = new Button();
            this.btnNhaCungCap = new Button();
            this.btnNhapThuoc = new Button();
            this.btnLichSuNhap = new Button();
            this.btnBanThuoc = new Button();
            this.btnThongKe = new Button();
            this.lblNguoiDung = new Label();
            this.pnlContent = new Panel();
            this.pnlMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.Dock = DockStyle.Left;
            this.pnlMenu.Location = new Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new Size(220, 760);
            this.pnlMenu.TabIndex = 0;
            // 
            // lblMenuTitle
            // 
            this.lblMenuTitle.Dock = DockStyle.Top;
            this.lblMenuTitle.Height = 60;
            this.lblMenuTitle.Name = "lblMenuTitle";
            this.lblMenuTitle.TabIndex = 0;
            this.lblMenuTitle.Text = "QUẢN LÝ KHO THUỐC";
            this.lblMenuTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnThuoc
            // 
            this.btnThuoc.Dock = DockStyle.Top;
            this.btnThuoc.Enabled = false;
            this.btnThuoc.Height = 45;
            this.btnThuoc.Name = "btnThuoc";
            this.btnThuoc.TabIndex = 1;
            this.btnThuoc.Text = "Thuốc";
            this.btnThuoc.UseVisualStyleBackColor = true;
            this.btnThuoc.Click += new System.EventHandler(this.btnThuoc_Click);
            // 
            // btnLoThuoc
            // 
            this.btnLoThuoc.Dock = DockStyle.Top;
            this.btnLoThuoc.Enabled = false;
            this.btnLoThuoc.Height = 45;
            this.btnLoThuoc.Name = "btnLoThuoc";
            this.btnLoThuoc.TabIndex = 2;
            this.btnLoThuoc.Text = "Lô thuốc";
            this.btnLoThuoc.UseVisualStyleBackColor = true;
            this.btnLoThuoc.Click += new System.EventHandler(this.btnLoThuoc_Click);
            // 
            // btnNhaCungCap
            // 
            this.btnNhaCungCap.Dock = DockStyle.Top;
            this.btnNhaCungCap.Enabled = false;
            this.btnNhaCungCap.Height = 45;
            this.btnNhaCungCap.Name = "btnNhaCungCap";
            this.btnNhaCungCap.TabIndex = 3;
            this.btnNhaCungCap.Text = "Nhà cung cấp";
            this.btnNhaCungCap.UseVisualStyleBackColor = true;
            this.btnNhaCungCap.Click += new System.EventHandler(this.btnNhaCungCap_Click);
            // 
            // btnNhapThuoc
            // 
            this.btnNhapThuoc.Dock = DockStyle.Top;
            this.btnNhapThuoc.Enabled = false;
            this.btnNhapThuoc.Height = 45;
            this.btnNhapThuoc.Name = "btnNhapThuoc";
            this.btnNhapThuoc.TabIndex = 4;
            this.btnNhapThuoc.Text = "Nhập thuốc";
            this.btnNhapThuoc.UseVisualStyleBackColor = true;
            this.btnNhapThuoc.Click += new System.EventHandler(this.btnNhapThuoc_Click);
            // 
            // btnLichSuNhap
            // 
            this.btnLichSuNhap.Dock = DockStyle.Top;
            this.btnLichSuNhap.Enabled = false;
            this.btnLichSuNhap.Height = 45;
            this.btnLichSuNhap.Name = "btnLichSuNhap";
            this.btnLichSuNhap.TabIndex = 5;
            this.btnLichSuNhap.Text = "Lịch sử nhập";
            this.btnLichSuNhap.UseVisualStyleBackColor = true;
            this.btnLichSuNhap.Click += new System.EventHandler(this.btnLichSuNhap_Click);
            // 
            // btnBanThuoc
            // 
            this.btnBanThuoc.Dock = DockStyle.Top;
            this.btnBanThuoc.Enabled = false;
            this.btnBanThuoc.Height = 45;
            this.btnBanThuoc.Name = "btnBanThuoc";
            this.btnBanThuoc.TabIndex = 6;
            this.btnBanThuoc.Text = "Bán thuốc";
            this.btnBanThuoc.UseVisualStyleBackColor = true;
            this.btnBanThuoc.Click += new System.EventHandler(this.btnBanThuoc_Click);
            // 
            // btnThongKe
            // 
            this.btnThongKe.Dock = DockStyle.Top;
            this.btnThongKe.Enabled = false;
            this.btnThongKe.Height = 45;
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.TabIndex = 7;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // lblNguoiDung
            // 
            this.lblNguoiDung.Dock = DockStyle.Bottom;
            this.lblNguoiDung.Height = 80;
            this.lblNguoiDung.Name = "lblNguoiDung";
            this.lblNguoiDung.Padding = new Padding(10, 8, 10, 8);
            this.lblNguoiDung.TabIndex = 8;
            this.lblNguoiDung.Text = "Nhân viên:\r\nVai trò:";
            this.lblNguoiDung.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlContent
            // 
            this.pnlContent.Dock = DockStyle.Fill;
            this.pnlContent.Location = new Point(220, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new Size(1060, 760);
            this.pnlContent.TabIndex = 1;
            // 
            // frmMain
            // 
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1280, 760);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlMenu);
            this.MinimumSize = new Size(1100, 650);
            this.Name = "frmMain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản lý kho thuốc phòng khám";
            this.Load += new System.EventHandler(this.frmMain_Load);
            // Thêm theo thứ tự đảo để các nút Dock = Top hiển thị đúng từ trên xuống
            this.pnlMenu.Controls.Add(this.btnThongKe);
            this.pnlMenu.Controls.Add(this.btnBanThuoc);
            this.pnlMenu.Controls.Add(this.btnLichSuNhap);
            this.pnlMenu.Controls.Add(this.btnNhapThuoc);
            this.pnlMenu.Controls.Add(this.btnNhaCungCap);
            this.pnlMenu.Controls.Add(this.btnLoThuoc);
            this.pnlMenu.Controls.Add(this.btnThuoc);
            this.pnlMenu.Controls.Add(this.lblMenuTitle);
            this.pnlMenu.Controls.Add(this.lblNguoiDung);
            this.pnlMenu.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Label lblMenuTitle;
        private Button btnThuoc;
        private Button btnLoThuoc;
        private Button btnNhaCungCap;
        private Button btnNhapThuoc;
        private Button btnLichSuNhap;
        private Button btnBanThuoc;
        private Button btnThongKe;
        private Label lblNguoiDung;
        private Panel pnlContent;
    }
}
