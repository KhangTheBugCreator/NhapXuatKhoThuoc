using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    public partial class frmDangNhap : Form
    {
        NhanVien nhanVien = new NhanVien();

        public frmDangNhap()
        {
            InitializeComponent();
            CaiDatGiaoDienChuan();
        }

        private void CaiDatGiaoDienChuan()
        {
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnDangNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            txtTenDangNhap.Focus();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            if (tenDangNhap == "")
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }
            if (matKhau == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            try
            {
                DataTable dt = nhanVien.dangNhap(tenDangNhap, matKhau);
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                // Lưu phiên đăng nhập để frmMain kiểm tra tài khoản và phân quyền menu
                frmMain.MaNV = Convert.ToString(dt.Rows[0]["MaNV"]);
                frmMain.TenNV = Convert.ToString(dt.Rows[0]["TenNV"]);
                frmMain.VaiTro = Convert.ToString(dt.Rows[0]["VaiTro"]);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(LayThongBaoLoiSQL(ex), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đăng nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MoFormChinh();
        }

        // Tách khỏi phần đăng nhập để lỗi của frmMain không bị báo nhầm là "Lỗi đăng nhập",
        // đồng thời luôn đóng form đăng nhập đang ẩn để chương trình thoát hẳn.
        private void MoFormChinh()
        {
            this.Hide();
            try
            {
                using (frmMain main = new frmMain())
                {
                    main.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi màn hình chính: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Close();
            }
        }

        // Đổi mã lỗi SQL Server thành hướng dẫn dễ hiểu
        private string LayThongBaoLoiSQL(SqlException ex)
        {
            switch (ex.Number)
            {
                case 4060:
                    return "Không mở được CSDL QL_KhoThuocPhongKham.\n"
                        + "Hãy kiểm tra đã chạy file database.sql trên .\\SQLEXPRESS chưa.\n\nChi tiết: " + ex.Message;
                case 18456:
                    return "Tài khoản Windows hiện tại không có quyền đăng nhập SQL Server.\n\nChi tiết: " + ex.Message;
                case -1:
                case 2:
                case 53:
                    return "Không kết nối được SQL Server (.\\SQLEXPRESS).\n"
                        + "1. Kiểm tra dịch vụ SQL Server (SQLEXPRESS) đang chạy.\n"
                        + "2. Nếu SSMS vẫn kết nối được, hãy chạy file SuaLoiKetNoi.cmd trong thư mục dự án.\n\nChi tiết: " + ex.Message;
                default:
                    return "Lỗi đăng nhập: " + ex.Message;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
