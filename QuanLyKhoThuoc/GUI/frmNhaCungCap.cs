using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKhoThuoc
{
    public partial class frmNhaCungCap : Form
    {
        NhaCungCap nhaCungCap = new NhaCungCap();

        bool dangKhoiTao = false;

        public frmNhaCungCap()
        {
            InitializeComponent();
            CaiDatGiaoDienChuan();
        }

        private void CaiDatGiaoDienChuan()
        {
            Font f10 = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.Font = f10;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

            grpThongTin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            foreach (Control c in grpThongTin.Controls) c.Font = f10;
            grpDanhSach.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            foreach (Control c in grpDanhSach.Controls)
            {
                if (c != dgvNhaCungCap) c.Font = f10;
            }

            dgvNhaCungCap.Font = f10;
            dgvNhaCungCap.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvNhaCungCap.ColumnHeadersHeight = 34;
            dgvNhaCungCap.RowTemplate.Height = 30;
            dgvNhaCungCap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhaCungCap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhaCungCap.MultiSelect = false;
            dgvNhaCungCap.ReadOnly = true;
            dgvNhaCungCap.AllowUserToAddRows = false;
            dgvNhaCungCap.RowHeadersVisible = false;
            dgvNhaCungCap.AllowUserToResizeRows = false;
        }

        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            txtTimKiem.Clear();
            dangKhoiTao = false;
            ResetForm();
            LoadDanhSach();
        }

        private void LoadDanhSach()
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();
                if (tuKhoa == "")
                    dgvNhaCungCap.DataSource = nhaCungCap.getDSNhaCungCap();
                else
                    dgvNhaCungCap.DataSource = nhaCungCap.timKiemNhaCungCap(tuKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách nhà cung cấp: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangCot()
        {
            if (dgvNhaCungCap.Columns["MaNCC"] != null) dgvNhaCungCap.Columns["MaNCC"].HeaderText = "Mã NCC";
            if (dgvNhaCungCap.Columns["TenNCC"] != null) dgvNhaCungCap.Columns["TenNCC"].HeaderText = "Tên nhà cung cấp";
            if (dgvNhaCungCap.Columns["DienThoai"] != null) dgvNhaCungCap.Columns["DienThoai"].HeaderText = "Điện thoại";
            if (dgvNhaCungCap.Columns["DiaChi"] != null) dgvNhaCungCap.Columns["DiaChi"].HeaderText = "Địa chỉ";
        }

        private void dgvNhaCungCap_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            DinhDangCot();
            dgvNhaCungCap.ClearSelection();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (!dangKhoiTao) LoadDanhSach();
        }

        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvNhaCungCap.Rows[e.RowIndex];
            txtMaNCC.Text = Convert.ToString(row.Cells["MaNCC"].Value);
            txtTenNCC.Text = Convert.ToString(row.Cells["TenNCC"].Value);
            txtDienThoai.Text = Convert.ToString(row.Cells["DienThoai"].Value);
            txtDiaChi.Text = Convert.ToString(row.Cells["DiaChi"].Value);
            txtMaNCC.ReadOnly = true;
        }

        private void ResetForm()
        {
            txtMaNCC.Text = "";
            txtTenNCC.Text = "";
            txtDienThoai.Text = "";
            txtDiaChi.Text = "";
            txtMaNCC.ReadOnly = false;
            dgvNhaCungCap.ClearSelection();
        }

        private bool KiemTraDuLieu(out string ma, out string ten, out string dienThoai, out string diaChi)
        {
            ma = txtMaNCC.Text.Trim();
            ten = txtTenNCC.Text.Trim();
            dienThoai = txtDienThoai.Text.Trim();
            diaChi = txtDiaChi.Text.Trim();

            if (ma == "")
            {
                MessageBox.Show("Vui lòng nhập mã nhà cung cấp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaNCC.Focus();
                return false;
            }
            if (ten == "")
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNCC.Focus();
                return false;
            }
            return true;
        }

        private void BaoLoiSql(SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
                MessageBox.Show("Mã nhà cung cấp đã tồn tại trong cơ sở dữ liệu.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else
                MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ma, ten, dienThoai, diaChi;
            if (!KiemTraDuLieu(out ma, out ten, out dienThoai, out diaChi)) return;

            try
            {
                nhaCungCap.addNhaCungCap(ma, ten, dienThoai, diaChi);
                ResetForm();
                LoadDanhSach();
                MessageBox.Show("Thêm nhà cung cấp thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Không thể thêm nhà cung cấp: " + ex.Message + "\r\n" +
                    "Nếu đây là mã nhà cung cấp đã bị xóa trước đây, hãy dùng đúng mã đó để khôi phục.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex) { BaoLoiSql(ex); }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string ma, ten, dienThoai, diaChi;
            if (!KiemTraDuLieu(out ma, out ten, out dienThoai, out diaChi)) return;

            if (!txtMaNCC.ReadOnly)
            {
                MessageBox.Show("Hãy chọn một nhà cung cấp trong danh sách để sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                nhaCungCap.updateNhaCungCap(ma, ten, dienThoai, diaChi);
                ResetForm();
                LoadDanhSach();
                MessageBox.Show("Cập nhật nhà cung cấp thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Không thể cập nhật nhà cung cấp: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex) { BaoLoiSql(ex); }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaNCC.Text.Trim();
            if (ma == "" || !txtMaNCC.ReadOnly)
            {
                MessageBox.Show("Hãy chọn một nhà cung cấp trong danh sách để xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int soPhieu = nhaCungCap.getSoPhieuNhapTheoNCC(ma);
                string noiDung;
                if (soPhieu > 0)
                {
                    noiDung = "Nhà cung cấp " + ma + " đang có " + soPhieu + " phiếu nhập.\r\n" +
                        "Xóa sẽ ẩn nhà cung cấp khỏi danh sách nhưng vẫn giữ lịch sử phiếu nhập.\r\n" +
                        "Bạn có chắc muốn xóa không?";
                }
                else
                {
                    noiDung = "Bạn có chắc muốn xóa nhà cung cấp " + ma + " không?";
                }

                DialogResult kq = MessageBox.Show(noiDung, "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (kq != DialogResult.Yes) return;

                nhaCungCap.deleteNhaCungCap(ma);
                ResetForm();
                LoadDanhSach();
                MessageBox.Show("Xóa nhà cung cấp thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Không thể xóa nhà cung cấp: " + ex.Message, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex) { BaoLoiSql(ex); }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa nhà cung cấp: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dangKhoiTao = true;
            txtTimKiem.Clear();
            dangKhoiTao = false;
            ResetForm();
            LoadDanhSach();
        }
    }
}
