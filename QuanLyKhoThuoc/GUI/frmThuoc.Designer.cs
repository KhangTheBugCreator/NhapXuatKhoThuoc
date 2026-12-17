using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    partial class frmThuoc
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
            this.lblMaThuoc = new Label();
            this.txtMaThuoc = new TextBox();
            this.lblTenThuoc = new Label();
            this.txtTenThuoc = new TextBox();
            this.lblHoatChat = new Label();
            this.txtHoatChat = new TextBox();
            this.lblLoaiThuoc = new Label();
            this.cb_LoaiThuoc = new ComboBox();
            this.lblDonViTinh = new Label();
            this.cb_DonViTinh = new ComboBox();
            this.lblGiaBan = new Label();
            this.txtGiaBan = new TextBox();
            this.lblCheDo = new Label();
            this.cb_CheDo = new ComboBox();
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();
            this.btnLamMoi = new Button();
            this.grpDanhSach = new GroupBox();
            this.lblTimKiem = new Label();
            this.txtTimKiem = new TextBox();
            this.lblLocLoaiThuoc = new Label();
            this.cb_LocLoaiThuoc = new ComboBox();
            this.lblLocCheDo = new Label();
            this.cb_LocCheDo = new ComboBox();
            this.dgvThuoc = new DataGridView();
            this.grpThongTin.SuspendLayout();
            this.grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThuoc)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Location = new Point(15, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ THUỐC";
            // 
            // grpThongTin
            // 
            this.grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.grpThongTin.Controls.Add(this.lblMaThuoc);
            this.grpThongTin.Controls.Add(this.txtMaThuoc);
            this.grpThongTin.Controls.Add(this.lblTenThuoc);
            this.grpThongTin.Controls.Add(this.txtTenThuoc);
            this.grpThongTin.Controls.Add(this.lblHoatChat);
            this.grpThongTin.Controls.Add(this.txtHoatChat);
            this.grpThongTin.Controls.Add(this.lblLoaiThuoc);
            this.grpThongTin.Controls.Add(this.cb_LoaiThuoc);
            this.grpThongTin.Controls.Add(this.lblDonViTinh);
            this.grpThongTin.Controls.Add(this.cb_DonViTinh);
            this.grpThongTin.Controls.Add(this.lblGiaBan);
            this.grpThongTin.Controls.Add(this.txtGiaBan);
            this.grpThongTin.Controls.Add(this.lblCheDo);
            this.grpThongTin.Controls.Add(this.cb_CheDo);
            this.grpThongTin.Controls.Add(this.btnThem);
            this.grpThongTin.Controls.Add(this.btnSua);
            this.grpThongTin.Controls.Add(this.btnXoa);
            this.grpThongTin.Controls.Add(this.btnLamMoi);
            this.grpThongTin.Location = new Point(12, 55);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new Size(1000, 230);
            this.grpThongTin.TabIndex = 1;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin thuốc";
            // 
            // lblMaThuoc
            // 
            this.lblMaThuoc.AutoSize = true;
            this.lblMaThuoc.Location = new Point(20, 38);
            this.lblMaThuoc.Name = "lblMaThuoc";
            this.lblMaThuoc.TabIndex = 0;
            this.lblMaThuoc.Text = "Mã thuốc:";
            // 
            // txtMaThuoc
            // 
            this.txtMaThuoc.Location = new Point(130, 35);
            this.txtMaThuoc.MaxLength = 10;
            this.txtMaThuoc.Name = "txtMaThuoc";
            this.txtMaThuoc.Size = new Size(280, 27);
            this.txtMaThuoc.TabIndex = 1;
            // 
            // lblTenThuoc
            // 
            this.lblTenThuoc.AutoSize = true;
            this.lblTenThuoc.Location = new Point(20, 76);
            this.lblTenThuoc.Name = "lblTenThuoc";
            this.lblTenThuoc.TabIndex = 2;
            this.lblTenThuoc.Text = "Tên thuốc:";
            // 
            // txtTenThuoc
            // 
            this.txtTenThuoc.Location = new Point(130, 73);
            this.txtTenThuoc.MaxLength = 100;
            this.txtTenThuoc.Name = "txtTenThuoc";
            this.txtTenThuoc.Size = new Size(280, 27);
            this.txtTenThuoc.TabIndex = 3;
            // 
            // lblHoatChat
            // 
            this.lblHoatChat.AutoSize = true;
            this.lblHoatChat.Location = new Point(20, 114);
            this.lblHoatChat.Name = "lblHoatChat";
            this.lblHoatChat.TabIndex = 4;
            this.lblHoatChat.Text = "Hoạt chất chính:";
            // 
            // txtHoatChat
            // 
            this.txtHoatChat.Location = new Point(130, 111);
            this.txtHoatChat.MaxLength = 150;
            this.txtHoatChat.Name = "txtHoatChat";
            this.txtHoatChat.Size = new Size(280, 27);
            this.txtHoatChat.TabIndex = 5;
            // 
            // lblLoaiThuoc
            // 
            this.lblLoaiThuoc.AutoSize = true;
            this.lblLoaiThuoc.Location = new Point(20, 152);
            this.lblLoaiThuoc.Name = "lblLoaiThuoc";
            this.lblLoaiThuoc.TabIndex = 6;
            this.lblLoaiThuoc.Text = "Nhóm thuốc:";
            // 
            // cb_LoaiThuoc
            // 
            this.cb_LoaiThuoc.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cb_LoaiThuoc.FormattingEnabled = true;
            this.cb_LoaiThuoc.Location = new Point(130, 149);
            this.cb_LoaiThuoc.Name = "cb_LoaiThuoc";
            this.cb_LoaiThuoc.Size = new Size(280, 27);
            this.cb_LoaiThuoc.TabIndex = 7;
            // 
            // lblDonViTinh
            // 
            this.lblDonViTinh.AutoSize = true;
            this.lblDonViTinh.Location = new Point(450, 38);
            this.lblDonViTinh.Name = "lblDonViTinh";
            this.lblDonViTinh.TabIndex = 8;
            this.lblDonViTinh.Text = "Đơn vị tính:";
            // 
            // cb_DonViTinh
            // 
            this.cb_DonViTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cb_DonViTinh.FormattingEnabled = true;
            this.cb_DonViTinh.Location = new Point(560, 35);
            this.cb_DonViTinh.Name = "cb_DonViTinh";
            this.cb_DonViTinh.Size = new Size(280, 27);
            this.cb_DonViTinh.TabIndex = 9;
            // 
            // lblGiaBan
            // 
            this.lblGiaBan.AutoSize = true;
            this.lblGiaBan.Location = new Point(450, 76);
            this.lblGiaBan.Name = "lblGiaBan";
            this.lblGiaBan.TabIndex = 10;
            this.lblGiaBan.Text = "Giá bán niêm yết:";
            // 
            // txtGiaBan
            // 
            this.txtGiaBan.Location = new Point(560, 73);
            this.txtGiaBan.MaxLength = 18;
            this.txtGiaBan.Name = "txtGiaBan";
            this.txtGiaBan.Size = new Size(280, 27);
            this.txtGiaBan.TabIndex = 11;
            // 
            // lblCheDo
            // 
            this.lblCheDo.AutoSize = true;
            this.lblCheDo.Location = new Point(450, 114);
            this.lblCheDo.Name = "lblCheDo";
            this.lblCheDo.TabIndex = 12;
            this.lblCheDo.Text = "Chế độ áp dụng:";
            // 
            // cb_CheDo
            // 
            this.cb_CheDo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cb_CheDo.FormattingEnabled = true;
            this.cb_CheDo.Location = new Point(560, 111);
            this.cb_CheDo.Name = "cb_CheDo";
            this.cb_CheDo.Size = new Size(280, 27);
            this.cb_CheDo.TabIndex = 13;
            // 
            // btnThem
            // 
            this.btnThem.Location = new Point(20, 185);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new Size(110, 35);
            this.btnThem.TabIndex = 14;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new Point(145, 185);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new Size(110, 35);
            this.btnSua.TabIndex = 15;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new Point(270, 185);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new Size(110, 35);
            this.btnXoa.TabIndex = 16;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new Point(395, 185);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new Size(110, 35);
            this.btnLamMoi.TabIndex = 17;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // grpDanhSach
            // 
            this.grpDanhSach.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.grpDanhSach.Controls.Add(this.lblTimKiem);
            this.grpDanhSach.Controls.Add(this.txtTimKiem);
            this.grpDanhSach.Controls.Add(this.lblLocLoaiThuoc);
            this.grpDanhSach.Controls.Add(this.cb_LocLoaiThuoc);
            this.grpDanhSach.Controls.Add(this.lblLocCheDo);
            this.grpDanhSach.Controls.Add(this.cb_LocCheDo);
            this.grpDanhSach.Controls.Add(this.dgvThuoc);
            this.grpDanhSach.Location = new Point(12, 295);
            this.grpDanhSach.Name = "grpDanhSach";
            this.grpDanhSach.Size = new Size(1000, 425);
            this.grpDanhSach.TabIndex = 2;
            this.grpDanhSach.TabStop = false;
            this.grpDanhSach.Text = "Danh sách thuốc";
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new Point(20, 38);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new Point(110, 35);
            this.txtTimKiem.MaxLength = 150;
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new Size(240, 27);
            this.txtTimKiem.TabIndex = 1;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // lblLocLoaiThuoc
            // 
            this.lblLocLoaiThuoc.AutoSize = true;
            this.lblLocLoaiThuoc.Location = new Point(380, 38);
            this.lblLocLoaiThuoc.Name = "lblLocLoaiThuoc";
            this.lblLocLoaiThuoc.TabIndex = 2;
            this.lblLocLoaiThuoc.Text = "Nhóm thuốc:";
            // 
            // cb_LocLoaiThuoc
            // 
            this.cb_LocLoaiThuoc.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cb_LocLoaiThuoc.FormattingEnabled = true;
            this.cb_LocLoaiThuoc.Location = new Point(475, 35);
            this.cb_LocLoaiThuoc.Name = "cb_LocLoaiThuoc";
            this.cb_LocLoaiThuoc.Size = new Size(190, 27);
            this.cb_LocLoaiThuoc.TabIndex = 3;
            this.cb_LocLoaiThuoc.SelectedIndexChanged += new System.EventHandler(this.cb_LocLoaiThuoc_SelectedIndexChanged);
            // 
            // lblLocCheDo
            // 
            this.lblLocCheDo.AutoSize = true;
            this.lblLocCheDo.Location = new Point(695, 38);
            this.lblLocCheDo.Name = "lblLocCheDo";
            this.lblLocCheDo.TabIndex = 4;
            this.lblLocCheDo.Text = "Chế độ:";
            // 
            // cb_LocCheDo
            // 
            this.cb_LocCheDo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cb_LocCheDo.FormattingEnabled = true;
            this.cb_LocCheDo.Location = new Point(770, 35);
            this.cb_LocCheDo.Name = "cb_LocCheDo";
            this.cb_LocCheDo.Size = new Size(160, 27);
            this.cb_LocCheDo.TabIndex = 5;
            this.cb_LocCheDo.SelectedIndexChanged += new System.EventHandler(this.cb_LocCheDo_SelectedIndexChanged);
            // 
            // dgvThuoc
            // 
            this.dgvThuoc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvThuoc.Location = new Point(15, 72);
            this.dgvThuoc.Name = "dgvThuoc";
            this.dgvThuoc.Size = new Size(970, 330);
            this.dgvThuoc.TabIndex = 6;
            this.dgvThuoc.CellClick += new DataGridViewCellEventHandler(this.dgvThuoc_CellClick);
            this.dgvThuoc.DataBindingComplete += new DataGridViewBindingCompleteEventHandler(this.dgvThuoc_DataBindingComplete);
            // 
            // frmThuoc
            // 
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(1040, 740);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.grpDanhSach);
            this.Name = "frmThuoc";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Quản lý thuốc";
            this.Load += new System.EventHandler(this.frmThuoc_Load);
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.grpDanhSach.ResumeLayout(false);
            this.grpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThuoc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label lblMaThuoc;
        private TextBox txtMaThuoc;
        private Label lblTenThuoc;
        private TextBox txtTenThuoc;
        private Label lblHoatChat;
        private TextBox txtHoatChat;
        private Label lblLoaiThuoc;
        private ComboBox cb_LoaiThuoc;
        private Label lblDonViTinh;
        private ComboBox cb_DonViTinh;
        private Label lblGiaBan;
        private TextBox txtGiaBan;
        private Label lblCheDo;
        private ComboBox cb_CheDo;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private GroupBox grpDanhSach;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Label lblLocLoaiThuoc;
        private ComboBox cb_LocLoaiThuoc;
        private Label lblLocCheDo;
        private ComboBox cb_LocCheDo;
        private DataGridView dgvThuoc;
    }
}
