using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    partial class frmLoThuoc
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
            this.grpBoLoc = new GroupBox();
            this.lblTimKiem = new Label();
            this.txtTimKiem = new TextBox();
            this.btnTatCaLo = new Button();
            this.btnSapHetHan = new Button();
            this.btnDaHetHan = new Button();
            this.btnXuatHuy = new Button();
            this.dgvLoThuoc = new DataGridView();
            this.grpBoLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoThuoc)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Location = new Point(15, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ LÔ & HẠN SỬ DỤNG";
            // 
            // grpBoLoc
            // 
            this.grpBoLoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpBoLoc.Controls.Add(this.lblTimKiem);
            this.grpBoLoc.Controls.Add(this.txtTimKiem);
            this.grpBoLoc.Controls.Add(this.btnTatCaLo);
            this.grpBoLoc.Controls.Add(this.btnSapHetHan);
            this.grpBoLoc.Controls.Add(this.btnDaHetHan);
            this.grpBoLoc.Controls.Add(this.btnXuatHuy);
            this.grpBoLoc.Location = new Point(12, 55);
            this.grpBoLoc.Name = "grpBoLoc";
            this.grpBoLoc.Size = new Size(1000, 105);
            this.grpBoLoc.TabIndex = 1;
            this.grpBoLoc.TabStop = false;
            this.grpBoLoc.Text = "Bộ lọc & thao tác";
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new Point(20, 42);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm theo tên thuốc:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new Point(140, 39);
            this.txtTimKiem.MaxLength = 100;
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new Size(220, 27);
            this.txtTimKiem.TabIndex = 1;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // btnTatCaLo
            // 
            this.btnTatCaLo.Location = new Point(375, 36);
            this.btnTatCaLo.Name = "btnTatCaLo";
            this.btnTatCaLo.Size = new Size(110, 35);
            this.btnTatCaLo.TabIndex = 2;
            this.btnTatCaLo.Text = "Tất cả lô";
            this.btnTatCaLo.UseVisualStyleBackColor = true;
            this.btnTatCaLo.Click += new System.EventHandler(this.btnTatCaLo_Click);
            // 
            // btnSapHetHan
            // 
            this.btnSapHetHan.Location = new Point(495, 36);
            this.btnSapHetHan.Name = "btnSapHetHan";
            this.btnSapHetHan.Size = new Size(170, 35);
            this.btnSapHetHan.TabIndex = 3;
            this.btnSapHetHan.Text = "Sắp hết hạn <= 30 ngày";
            this.btnSapHetHan.UseVisualStyleBackColor = true;
            this.btnSapHetHan.Click += new System.EventHandler(this.btnSapHetHan_Click);
            // 
            // btnDaHetHan
            // 
            this.btnDaHetHan.Location = new Point(675, 36);
            this.btnDaHetHan.Name = "btnDaHetHan";
            this.btnDaHetHan.Size = new Size(120, 35);
            this.btnDaHetHan.TabIndex = 4;
            this.btnDaHetHan.Text = "Đã hết hạn";
            this.btnDaHetHan.UseVisualStyleBackColor = true;
            this.btnDaHetHan.Click += new System.EventHandler(this.btnDaHetHan_Click);
            // 
            // btnXuatHuy
            // 
            this.btnXuatHuy.Location = new Point(805, 36);
            this.btnXuatHuy.Name = "btnXuatHuy";
            this.btnXuatHuy.Size = new Size(170, 35);
            this.btnXuatHuy.TabIndex = 5;
            this.btnXuatHuy.Text = "Xuất hủy lô hết hạn";
            this.btnXuatHuy.UseVisualStyleBackColor = true;
            this.btnXuatHuy.Click += new System.EventHandler(this.btnXuatHuy_Click);
            // 
            // dgvLoThuoc
            // 
            this.dgvLoThuoc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvLoThuoc.Location = new Point(12, 175);
            this.dgvLoThuoc.Name = "dgvLoThuoc";
            this.dgvLoThuoc.Size = new Size(1000, 530);
            this.dgvLoThuoc.TabIndex = 2;
            this.dgvLoThuoc.DataBindingComplete += new DataGridViewBindingCompleteEventHandler(this.dgvLoThuoc_DataBindingComplete);
            // 
            // frmLoThuoc
            // 
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1040, 740);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.grpBoLoc);
            this.Controls.Add(this.dgvLoThuoc);
            this.Name = "frmLoThuoc";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản lý lô & hạn sử dụng";
            this.Load += new System.EventHandler(this.frmLoThuoc_Load);
            this.grpBoLoc.ResumeLayout(false);
            this.grpBoLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoThuoc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpBoLoc;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTatCaLo;
        private Button btnSapHetHan;
        private Button btnDaHetHan;
        private Button btnXuatHuy;
        private DataGridView dgvLoThuoc;
    }
}
