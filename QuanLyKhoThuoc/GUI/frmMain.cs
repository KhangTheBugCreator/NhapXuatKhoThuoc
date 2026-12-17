using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    public partial class frmMain : Form
    {
        // Phiên đăng nhập (frmDangNhap gán sau khi đăng nhập thành công)
        public static string MaNV = "";
        public static string TenNV = "";
        public static string VaiTro = "";

        NhanVien nhanVien = new NhanVien();

        public frmMain()
        {
            InitializeComponent();
            CaiDatGiaoDienChuan();
        }

        private void CaiDatGiaoDienChuan()
        {
            Font f10 = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.Font = f10;
            lblMenuTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblNguoiDung.Font = f10;
            btnThuoc.Font = f10;
            btnLoThuoc.Font = f10;
            btnNhaCungCap.Font = f10;
            btnNhapThuoc.Font = f10;
            btnLichSuNhap.Font = f10;
            btnBanThuoc.Font = f10;
            btnThongKe.Font = f10;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblNguoiDung.Text = "Nhân viên: " + TenNV + "\r\nVai trò: " + VaiTro;
            ApDungPhanQuyenMenu();
        }

        // Kiểm tra tài khoản đang đăng nhập: menu nào được phép thì Enabled = true
        private void ApDungPhanQuyenMenu()
        {
            btnThuoc.Enabled = nhanVien.coQuyen(VaiTro, "Thuoc");
            btnLoThuoc.Enabled = nhanVien.coQuyen(VaiTro, "LoThuoc");
            btnNhaCungCap.Enabled = nhanVien.coQuyen(VaiTro, "NhaCungCap");
            btnNhapThuoc.Enabled = nhanVien.coQuyen(VaiTro, "NhapThuoc");
            btnLichSuNhap.Enabled = nhanVien.coQuyen(VaiTro, "LichSuNhap");
            btnBanThuoc.Enabled = nhanVien.coQuyen(VaiTro, "BanThuoc");
            btnThongKe.Enabled = nhanVien.coQuyen(VaiTro, "ThongKe");
        }

        private bool KiemTraQuyen(string maChucNang)
        {
            if (!nhanVien.coQuyen(VaiTro, maChucNang))
            {
                MessageBox.Show("Tài khoản của bạn không có quyền truy cập chức năng này.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void MoFormCon(Form form)
        {
            // Gỡ và giải phóng form con đang hiển thị (nếu có)
            for (int i = pnlContent.Controls.Count - 1; i >= 0; i--)
            {
                Control c = pnlContent.Controls[i];
                pnlContent.Controls.RemoveAt(i);
                c.Dispose();
            }

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(form);
            form.Show();
            form.BringToFront();
        }

        private void btnThuoc_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen("Thuoc")) return;
            MoFormCon(new frmThuoc());
        }

        private void btnLoThuoc_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen("LoThuoc")) return;
            MoFormCon(new frmLoThuoc());
        }

        private void btnNhaCungCap_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen("NhaCungCap")) return;
            MoFormCon(new frmNhaCungCap());
        }

        private void btnNhapThuoc_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen("NhapThuoc")) return;
            MoFormCon(new frmNhapThuoc());
        }

        private void btnLichSuNhap_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen("LichSuNhap")) return;
            MoFormCon(new frmLichSuNhap());
        }

        private void btnBanThuoc_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen("BanThuoc")) return;
            MoFormCon(new frmBanThuoc());
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen("ThongKe")) return;
            MoFormCon(new frmThongKe());
        }
    }
}
