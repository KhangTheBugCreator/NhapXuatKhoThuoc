using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    public partial class frmLichSuNhap : Form
    {
        PhieuNhap phieuNhap = new PhieuNhap();

        public frmLichSuNhap()
        {
            InitializeComponent();
            CaiDatGiaoDienChuan();
        }

        private void CaiDatGiaoDienChuan()
        {
            Font f10 = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.Font = f10;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

            grpBoLoc.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            foreach (Control c in grpBoLoc.Controls) c.Font = f10;

            CaiDatLuoi(dgvPhieuNhap);
            CaiDatLuoi(dgvChiTietPhieuNhap);
        }

        private void CaiDatLuoi(DataGridView dgv)
        {
            Font f10 = new Font("Segoe UI", 10F, FontStyle.Regular);
            dgv.Font = f10;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 34;
            dgv.RowTemplate.Height = 30;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToResizeRows = false;
        }

        private void frmLichSuNhap_Load(object sender, EventArgs e)
        {
            DateTime homNay = DateTime.Today;
            dtpTuNgay.Value = new DateTime(homNay.Year, homNay.Month, 1).AddMonths(-1);
            dtpDenNgay.Value = homNay;
            LoadDanhSach();
        }

        private bool KiemTraNgay()
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Từ ngày phải nhỏ hơn hoặc bằng đến ngày.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void LoadDanhSach()
        {
            if (!KiemTraNgay()) return;

            try
            {
                dgvPhieuNhap.DataSource = phieuNhap.getDSPhieuNhap(dtpTuNgay.Value.Date, dtpDenNgay.Value.Date);
                dgvChiTietPhieuNhap.DataSource = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được lịch sử phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangCotPhieuNhap()
        {
            if (dgvPhieuNhap.Columns["MaPN"] != null) dgvPhieuNhap.Columns["MaPN"].HeaderText = "Mã phiếu";
            if (dgvPhieuNhap.Columns["NgayNhap"] != null)
            {
                dgvPhieuNhap.Columns["NgayNhap"].HeaderText = "Ngày nhập";
                dgvPhieuNhap.Columns["NgayNhap"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvPhieuNhap.Columns["MaNV"] != null) dgvPhieuNhap.Columns["MaNV"].HeaderText = "Mã NV";
            if (dgvPhieuNhap.Columns["TenNV"] != null) dgvPhieuNhap.Columns["TenNV"].HeaderText = "Nhân viên lập";
            if (dgvPhieuNhap.Columns["MaNCC"] != null) dgvPhieuNhap.Columns["MaNCC"].HeaderText = "Mã NCC";
            if (dgvPhieuNhap.Columns["TenNCC"] != null) dgvPhieuNhap.Columns["TenNCC"].HeaderText = "Nhà cung cấp";
            if (dgvPhieuNhap.Columns["TongTien"] != null)
            {
                dgvPhieuNhap.Columns["TongTien"].HeaderText = "Tổng tiền (đ)";
                dgvPhieuNhap.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                dgvPhieuNhap.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvPhieuNhap.Columns["GhiChu"] != null) dgvPhieuNhap.Columns["GhiChu"].HeaderText = "Ghi chú";
        }

        private void DinhDangCotChiTiet()
        {
            if (dgvChiTietPhieuNhap.Columns["MaPN"] != null) dgvChiTietPhieuNhap.Columns["MaPN"].HeaderText = "Mã phiếu";
            if (dgvChiTietPhieuNhap.Columns["MaThuoc"] != null) dgvChiTietPhieuNhap.Columns["MaThuoc"].HeaderText = "Mã thuốc";
            if (dgvChiTietPhieuNhap.Columns["TenThuoc"] != null) dgvChiTietPhieuNhap.Columns["TenThuoc"].HeaderText = "Tên thuốc";
            if (dgvChiTietPhieuNhap.Columns["SoLo"] != null) dgvChiTietPhieuNhap.Columns["SoLo"].HeaderText = "Số lô NSX";
            if (dgvChiTietPhieuNhap.Columns["HanSuDung"] != null)
            {
                dgvChiTietPhieuNhap.Columns["HanSuDung"].HeaderText = "Hạn sử dụng";
                dgvChiTietPhieuNhap.Columns["HanSuDung"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            if (dgvChiTietPhieuNhap.Columns["SoLuongNhap"] != null)
            {
                dgvChiTietPhieuNhap.Columns["SoLuongNhap"].HeaderText = "Số lượng nhập";
                dgvChiTietPhieuNhap.Columns["SoLuongNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTietPhieuNhap.Columns["GiaNhap"] != null)
            {
                dgvChiTietPhieuNhap.Columns["GiaNhap"].HeaderText = "Giá nhập (đ)";
                dgvChiTietPhieuNhap.Columns["GiaNhap"].DefaultCellStyle.Format = "N0";
                dgvChiTietPhieuNhap.Columns["GiaNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dgvChiTietPhieuNhap.Columns["ThanhTien"] != null)
            {
                dgvChiTietPhieuNhap.Columns["ThanhTien"].HeaderText = "Thành tiền (đ)";
                dgvChiTietPhieuNhap.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dgvChiTietPhieuNhap.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void dgvPhieuNhap_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DinhDangCotPhieuNhap();
            dgvPhieuNhap.ClearSelection();
        }

        private void dgvChiTietPhieuNhap_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DinhDangCotChiTiet();
            dgvChiTietPhieuNhap.ClearSelection();
        }

        private void dgvPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string maPN = Convert.ToString(dgvPhieuNhap.Rows[e.RowIndex].Cells["MaPN"].Value);
            try
            {
                dgvChiTietPhieuNhap.DataSource = phieuNhap.getChiTietPhieuNhap(maPN);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được chi tiết phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            DateTime homNay = DateTime.Today;
            dtpTuNgay.Value = new DateTime(homNay.Year, homNay.Month, 1).AddMonths(-1);
            dtpDenNgay.Value = homNay;
            LoadDanhSach();
        }
    }
}
